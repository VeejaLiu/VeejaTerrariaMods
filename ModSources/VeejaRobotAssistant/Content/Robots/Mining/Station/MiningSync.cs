using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader.IO;
using Terraria.Localization;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant.Content.Robots.Mining;

public sealed partial class MiningStation
{
    // Only a nearby viewer gets the management data. Do not embed fleet inventories
    // and route tables into the world packet sent to every joining player.
    private readonly List<Route> clientRecords = new();
    internal IEnumerable<Route> UiRecords => RobotUi.Remote ? clientRecords : WorkRecords;
    private int clientBranch;
    private bool clientComplete;
    internal int UiBranch => RobotUi.Remote ? clientBranch : DeepestBranch;
    internal bool UiComplete => RobotUi.Remote ? clientComplete : PlanComplete();

    internal void WriteUi(BinaryWriter writer, Miner? selected)
    {
        writer.Write(Desk.X);
        writer.Write(Desk.Y);
        writer.Write(Mouth.X);
        writer.Write(Mouth.Y);
        writer.Write(Depth);
        writer.Write(Reach);
        writer.Write(Running);
        writer.Write(AwaitingMiner);
        Layout selectedSite = Selected;
        writer.Write(selectedSite.Site.X);
        writer.Write(selectedSite.Site.Y);
        writer.Write(selectedSite.Depth);
        writer.Write(selectedSite.Reach);
        writer.Write((byte)movement);
        writer.Write((byte)cargoLevel);
        StockMessage().Serialize(writer);
        StorageMessage().Serialize(writer);
        writer.Write(StoredBars(1));
        writer.Write(StoredBars(2));
        writer.Write(repairAt);
        writer.Write(RestState ?? "");
        writer.Write(ReclaimingOre);
        ItemIO.Send(pickaxe, writer, true, true);
        foreach (Item[] row in Supplies)
        foreach (Item item in row)
            ItemIO.Send(item, writer, true, true);
        writer.Write(Fleet.Count);
        foreach (Miner miner in Fleet)
        {
            writer.Write(miner.UiId);
            writer.Write(miner.Status);
            writer.Write(miner.Returning);
            writer.Write(miner.Job?.Completed ?? 0);
            writer.Write(miner.Cargo.Length);
            writer.Write(RobotCargo.Used(miner.Cargo));
            writer.Write(miner == selected);
            if (miner == selected)
                foreach (Item item in miner.Cargo)
                    ItemIO.Send(item, writer, true, true);
        }
        writer.Write(DeepestBranch);
        writer.Write(Routes.Count > 0 && PlanComplete());
        Route shaft = Routes.Count > 0 ? Routes[0] : new Route(0, 0);
        WriteRoute(writer, shaft);
        writer.Write(shaft.Detour != null);
        if (shaft.Detour is LakeBypass path)
        {
            writer.Write(path.Start);
            writer.Write(path.Top);
            writer.Write(path.Bottom);
            writer.Write(path.Offset);
            writer.Write(path.Step);
            writer.Write(path.OrePower);
        }
        // Send only what the preview, warnings and blocked-route list display.
        var records = WorkRecords.Where(r => r.Obstacle != null || WaitingForStock(r) ||
            r.ShortShaft && r.Level < Interval * 3).ToArray();
        writer.Write(records.Length);
        foreach (var record in records) WriteRoute(writer, record);
    }

    private static void WriteRoute(BinaryWriter writer, Route route)
    {
        writer.Write(route.Level);
        writer.Write(route.Side);
        writer.Write(route.Offset);
        writer.Write(route.Done);
        writer.Write(route.LinkEnd);
        writer.Write((byte)route.Waiting);
        writer.Write(route.Obstacle != null);
        if (route.Obstacle is Point p)
        {
            writer.Write(p.X);
            writer.Write(p.Y);
            writer.Write(route.ProblemKey ?? "");
            writer.Write(route.ProblemLocation.X);
            writer.Write(route.ProblemLocation.Y);
            writer.Write(route.WaterBehind);
            writer.Write(route.FloodRisk);
        }
    }

    private static Route ReadRoute(BinaryReader reader)
    {
        var route = new Route(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32())
        {
            Done = reader.ReadInt32(),
            LinkEnd = reader.ReadInt32(),
            Waiting = (SupplyNeed)reader.ReadByte()
        };
        if (reader.ReadBoolean())
        {
            route.Obstacle = new Point(reader.ReadInt32(), reader.ReadInt32());
            string key = reader.ReadString();
            route.ProblemKey = key.Length == 0 ? null : key;
            route.ProblemLocation = new Point(reader.ReadInt32(), reader.ReadInt32());
            route.WaterBehind = reader.ReadBoolean();
            route.FloodRisk = reader.ReadBoolean();
        }
        return route;
    }

    internal void ReadUi(BinaryReader reader)
    {
        Desk = new Point(reader.ReadInt32(), reader.ReadInt32());
        Mouth = new Point(reader.ReadInt32(), reader.ReadInt32());
        Depth = reader.ReadInt32();
        Reach = reader.ReadInt32();
        Running = reader.ReadBoolean();
        AwaitingMiner = reader.ReadBoolean();
        var selected = new Layout(new Point(reader.ReadInt32(), reader.ReadInt32()), reader.ReadInt32(), reader.ReadInt32());
        pendingLayout = selected == new Layout(Mouth, Depth, Reach) ? null : selected;
        movement = reader.ReadByte();
        cargoLevel = reader.ReadByte();
        clientStock = NetworkText.Deserialize(reader);
        clientStorage = NetworkText.Deserialize(reader);
        clientIron = reader.ReadInt32();
        clientGold = reader.ReadInt32();
        repairAt = reader.ReadInt32();
        string rest = reader.ReadString();
        RestState = rest.Length == 0 ? null : rest;
        clientReclaim = reader.ReadBoolean();
        pickaxe = ItemIO.Receive(reader, true, true);
        foreach (Item[] row in Supplies)
            for (int col = 0; col < row.Length; col++)
                row[col] = ItemIO.Receive(reader, true, true);
        int fleet = reader.ReadInt32();
        var previous = Fleet.ToDictionary(m => m.UiId);
        Fleet.Clear();
        for (int i = 0; i < fleet; i++)
        {
            int id = reader.ReadInt32();
            if (!previous.TryGetValue(id, out Miner? miner))
                miner = new Miner { UiId = id, Cargo = [] };
            miner.Status = reader.ReadString();
            miner.Returning = reader.ReadBoolean();
            int completed = reader.ReadInt32();
            miner.Job = completed > 0 ? new Route(0, 0) { Done = completed } : null;
            int cargo = reader.ReadInt32();
            if (miner.Cargo.Length != cargo) miner.Cargo = Empty(cargo);
            miner.UiUsed = reader.ReadInt32();
            if (reader.ReadBoolean())
                for (int slot = 0; slot < cargo; slot++)
                    miner.Cargo[slot] = ItemIO.Receive(reader, true, true);
            Fleet.Add(miner);
        }
        clientBranch = reader.ReadInt32();
        clientComplete = reader.ReadBoolean();
        Routes.Clear();
        Routes.Add(ReadRoute(reader));
        if (reader.ReadBoolean())
            Routes[0].Detour = new LakeBypass(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32())
            {
                Step = reader.ReadInt32(),
                OrePower = reader.ReadInt32()
            };
        clientRecords.Clear();
        int count = reader.ReadInt32();
        for (int i = 0; i < count; i++)
        {
            Route route = ReadRoute(reader);
            clientRecords.Add(route);
            if (route.ShortShaft) Routes.Add(route);
        }
    }
}
