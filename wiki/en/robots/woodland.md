---
title: "Woodland Sentinel – automatic logging and replanting"
description: "Choose eight tree types, check soil under palms and boreal trees, distinguish Dirt from Mud and troubleshoot replanting in multiplayer."
---
# Woodland Sentinel

The Woodland Sentinel cuts trees, collects wood and acorns, and replants suitable ground.

> Upgrading from v0.3.0 or earlier? Enable the extra tree types on each existing sentinel in **Manage → Trees**. See the [v0.4.0 release notes](./updates.md#v0-4-0).

Idle sentinels descend with the terrain after crossing hills. Stop within 12 tiles of an idle sentinel inside its work area. It will try to hover two or three tiles beside you for interaction. New jobs take priority.

The Woodland Sentinel flies over slopes, routes around obstacles and skips targets inside sealed rooms.

<div class="recipe-card">

![Folded Woodland Sentinel sprite](/WoodlandSentinelRemote.png) **[Folded Woodland Sentinel recipe and total cost](./craft.md#woodlandsentinelremote)** — 1 Blank Robot, 1 Copper/Tin Axe, 10 Acorns

</div>

## Deployment {#deploy}

The default Woodland Sentinel area shrinks from 121 × 61 to 41 × 21 tiles. Saved areas stay unchanged.

1. Craft a [Folded Woodland Sentinel](./craft.md#woodlandsentinelremote) at an Iron or Lead Anvil.
2. Stand at the center of your grove and use the folded item to deploy.
3. Talk to the sentinel and open **Manage → Work area**. Click an arrow to shift the center by one tile. The up arrow sits above the row of left, down and right arrows. Use − and + on the right to resize the area.

## Trees and ground types {#trees}

Open **Manage → Trees** to choose which trees this sentinel cuts and replants. Switches use wood names. Recall, redeployment and world reload preserve each sentinel’s choices. Turning a type off still allows pickup of loose wood and acorns.

**Newly crafted sentinels start with all eight types on.** Existing deployed or folded sentinels start with only Wood and Pearlwood on. Enable Boreal Wood for snow or turn off Palm Wood to protect a beach.

| Switch | Block under the trunk | Tree |
| --- | --- | --- |
| Wood | Grass or Dirt | Forest |
| Pearlwood | Hallowed Grass | Hallow |
| Boreal Wood | Snow Block | Snow |
| Palm Wood | Sand, Pearlsand, Ebonsand or Crimsand | Palm |
| Rich Mahogany | Jungle Grass | Jungle |
| Ebonwood | Corrupt Grass or Corrupt Jungle Grass | Corruption |
| Shadewood | Crimson Grass or Crimson Jungle Grass | Crimson |
| Ash Wood | Ash Grass | Ash |

Palm Wood controls all four palm variants. In the order listed above, the sands yield Palm Wood, Pearlwood, Ebonwood and Shadewood.

**Dirt and Mud behave differently.** Before planting forest trees, the sentinel tries to grow grass on Dirt inside its work area. Bare Mud needs Jungle Grass first. Bare Ash Blocks, ice, stone, gem trees and giant glowing mushrooms are outside its scope.

## Daily use {#daily-use}

1. Open **Manage → Warehouse**, hold `Shift` and click acorns into storage, leaving free cargo slots.
2. The sentinel fells trees, gathers wood and acorns, and replants valid ground automatically.
3. Work resumes once everyone closes Manage. Only a successfully planted sapling costs an acorn.

![Woodland Sentinel management UI: Warehouse tab and cargo slots highlighted](/ui/warehouse.png)

![Woodland Sentinel logging and replanting diagram (animated illustration)](/woodland.gif)

[Work speed, statistics and diagnostics](./garden.md#work) are available under **Manage → Work**.

## Upgrades {#upgrades}

Open **Manage → Upgrades** to upgrade speed and storage separately. Maxing both tracks costs **16** Iron/Lead Bars and **16** Gold/Platinum Bars in total.

<!-- specs:woodland-upgrades -->
| Tier | Cost per track | Storage | Speed |
| --- | --- | --- | --- |
| I | Base | 20 slots | 100% |
| II | 8 Iron or Lead Bars | 40 slots | 150% |
| III | 8 Gold or Platinum Bars | 60 slots | 200% |
<!-- /specs -->

- Upgrades consume only [unfavorited](./index.md#terms) bars in your inventory.

![Woodland Sentinel management UI: Upgrades tab, health repair bar and storage/speed upgrade buttons highlighted](/ui/service.png)

## Repair and downtime {#repair}

- Base health is **300** HP; work pauses below **60** HP (**20%**).
- After **10 seconds** without damage, it recovers **3** HP (**1%**) per second.
- Click the health bar under **Manage → Upgrades** to spend **1** unfavorited Iron or Lead Bar for **75** HP (**25%**).
- Lethal damage starts a **60-second** rebuild in place while keeping inventory and area (**15 seconds** saved per bar). Recall pauses the timer and redeployment resets the work center.

## Troubleshooting {#troubleshooting}

### Why did the sentinel skip a tree? {#no-chop}

Check [tree switches and ground types](#trees), the root’s position inside the work area and the flight path. Leave a free slot or space in a stack of the expected wood. In multiplayer, check whether another player still has this sentinel’s Manage window open.

### Why does the sentinel chop but never replant? {#no-replant}

1. Check acorn stock and verify the ground is inside the work area with a clear flight path.
2. Use **5 level blocks** of the same ground type at the surface, with **9 tiles** of clearance and a dry planting column. Dirt, Grass and Hallowed Grass can mix. Ash Grass also supports replanting underground.
3. Only weeds on the exact planting tile are cleared; other obstacles must be cleared manually.

## Multiplayer {#multiplayer}

Nearby players can right-click **Manage** the same way as in single player, or run `/robot status` and use commands. See [Multiplayer](./online.md).

## Related pages {#related}

[Crafting](./craft.md) · [Robot Assistant](./index.md) · [Multiplayer](./online.md)

---

[Source and documentation · Veeja](https://github.com/VeejaLiu/VeejaTerrariaMods/tree/main/ModSources/VeejaRobotAssistant)
