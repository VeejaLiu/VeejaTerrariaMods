using Terraria;
using Terraria.ID;
using Terraria.ModLoader;
using System.IO;
using VeejaRobotAssistant.Content.Robots.Combat;
using VeejaRobotAssistant.Content.Robots.Garden;
using VeejaRobotAssistant.Content.Robots.Shared;

namespace VeejaRobotAssistant;

public sealed class VeejaRobotAssistant : Mod
{
	internal enum PacketType : byte
	{
		RecallRobot,
		RenameRobot,
		MoveWorkArea,
		AdjustWorkAreaSize,
		RepairRobot,
		DeployRobot,
		SetPlantingStrategy,
		UpgradeMovement,
		Slot,
		Control,
		Console,
		UpgradeCargo,
		CombatBanners,
		Ui,
		UpgradeWork,
		WorkLogging
	}

	// Recall/rename are dialogue interactions; anything beyond normal NPC chat range is rejected.
	private const float InteractionRange = 400f;

	public override void HandlePacket(BinaryReader reader, int whoAmI)
	{
		PacketType type = (PacketType)reader.ReadByte();
		if (Main.netMode == NetmodeID.MultiplayerClient)
		{
			if (type == PacketType.Slot)
				Network.ReceiveSlot(reader);
			else if (type == PacketType.Ui)
				RobotUi.ReceiveClient(reader);
			return;
		}
		if (Main.netMode != NetmodeID.Server || whoAmI < 0 || whoAmI >= Main.maxPlayers)
			return;
		if (type == PacketType.Ui)
		{
			RobotUi.ReceiveServer(Main.player[whoAmI], reader);
			return;
		}

		Player sender = Main.player[whoAmI];
		if (type == PacketType.CombatBanners)
		{
			sender.GetModPlayer<CombatBannerPlayer>().Receive(reader);
			return;
		}
		if (type is PacketType.Control or PacketType.Console)
		{
			Network.Control(sender, reader, type);
			return;
		}
		if (type == PacketType.DeployRobot)
		{
			int slot = reader.ReadByte();
			int expected = reader.ReadInt32();
			if (sender.active && !sender.dead && slot < 58 && sender.selectedItem == slot && sender.inventory[slot].type == expected)
				Network.Deploy(sender, slot);
			return;
		}

		int npcIndex = reader.ReadInt32();
		// A delayed action must be consumed even after death, recall or NPC slot reuse.
		int x = 0, y = 0;
		byte value = 0;
		string name = string.Empty;
		string deploymentId = string.Empty;
		switch (type)
		{
			case PacketType.UpgradeWork:
			case PacketType.WorkLogging:
				deploymentId = reader.ReadString();
				value = reader.ReadByte();
				break;
			case PacketType.MoveWorkArea:
			case PacketType.AdjustWorkAreaSize:
				x = reader.ReadInt32();
				y = reader.ReadInt32();
				break;
			case PacketType.UpgradeCargo:
			case PacketType.UpgradeMovement:
			case PacketType.SetPlantingStrategy:
				value = reader.ReadByte();
				break;
			case PacketType.RecallRobot:
			case PacketType.RenameRobot:
				deploymentId = reader.ReadString();
				if (type == PacketType.RenameRobot) name = reader.ReadString();
				break;
		}
		if (!sender.active || sender.dead || (uint)npcIndex >= Main.maxNPCs) return;
		NPC npc = Main.npc[npcIndex];
		if (!npc.active || npc.ModNPC is not IStorageRobot worker) return;
		// Direct chat recall and /vjra name work without opening the management window.
		if (type is PacketType.RecallRobot or PacketType.RenameRobot)
		{
			if (worker.DeploymentId != deploymentId || !sender.WithinRange(npc.Center, InteractionRange)) return;
			if (type == PacketType.RecallRobot) worker.PackUp(sender.GetSource_GiftOrReward());
			else worker.Rename(name);
			return;
		}
		if (!RobotUi.ManagesWorker(sender, npcIndex)) return;
		switch (type)
		{
			case PacketType.UpgradeWork when worker.DeploymentId == deploymentId:
				worker.UpgradeWork(sender, value);
				break;
			case PacketType.WorkLogging when worker.DeploymentId == deploymentId && value <= 1:
				worker.SetWorkLogging(value == 1);
				break;
			case PacketType.UpgradeCargo: worker.UpgradeCargo(sender, value); break;
			case PacketType.UpgradeMovement: worker.UpgradeMovement(sender, value); break;
			case PacketType.SetPlantingStrategy when value <= 1 && worker is GardenSentinelRobot gardener:
				gardener.SetReplantInPlace(value == 1);
				break;
			case PacketType.RepairRobot: worker.Repair(sender); break;
			case PacketType.MoveWorkArea: worker.MoveWorkArea(x, y); break;
			case PacketType.AdjustWorkAreaSize: worker.AdjustWorkAreaSize(x, y); break;
		}
	}
}
