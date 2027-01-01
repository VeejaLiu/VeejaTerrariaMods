---
title: "Garden Sentinel – automatic herb farms"
description: "Deploy a Garden Sentinel, compare Balanced with Replant in place, upgrade speed and storage, and manage repairs."
---
# Garden Sentinel

The Garden Sentinel harvests mature potion herbs inside its work area and uses stored seeds to replant.

After working on the upper row, an idle sentinel prefers the lower planters. Stop within 12 tiles of an idle sentinel inside its work area. It will try to hover two or three tiles beside you for interaction. New jobs take priority.

<div class="recipe-card">

![Folded Garden Sentinel sprite](/GardenSentinelRemote.png) **[Folded Garden Sentinel recipe and total cost](./craft.md#gardensentinelremote)** — 1 Blank Robot, 3 Daybloom Seeds, 3 Clay Pots

</div>

## Deployment {#deploy}

1. Craft a [Folded Garden Sentinel](./craft.md#gardensentinelremote) at an Iron or Lead Anvil.
2. Place clay pots or planter boxes inside your herb farm.
3. Stand at the center of the farm and use the folded item to deploy.

## Daily use {#daily-use}

1. Talk to the Garden Sentinel and open **Manage → Warehouse**.
2. Hold `Shift` and click herb seeds in your inventory to deposit them.
3. Mature herbs are harvested into the warehouse and replanted automatically.

Before harvesting, the sentinel checks that the herb is mature and can drop seeds. If it swings at a new seedling, check whether the plant disappears and whether herb and seed counts change in storage. When reporting this, include the herb, planter type, single-player or multiplayer mode and any mods that affect growth.

![Garden Sentinel management UI: Warehouse tab and herb seed slots highlighted](/ui/warehouse.png)

![Garden Sentinel harvesting and replanting diagram (animated illustration)](/garden.gif)

## Settings {#settings}

Open **Manage → Work area**. Click an arrow to shift the center by one tile. The up arrow sits above the row of left, down and right arrows. Use − and + on the right to resize the area.

Use the planting button to switch strategies:

| Strategy | Seed choice |
| --- | --- |
| **Balanced (default)** | Picks the least planted available herb. Counts seedlings and mature plants, breaking ties randomly |
| **Replant in place** | Reserves harvested pots for the same herb and waits for missing seeds. Other pots use Balanced |

- The sentinel collects harvest drops first and gives reserved pots priority. If storage cannot hold one herb and up to three seeds, the plant stays intact. Existing stack space counts.
- **Balanced** reserves the pot when the last potted plant of a species in the work area is harvested. It waits for a matching seed if necessary. Other empty pots use only spare seeds.
- **Replant in place** sets aside one matching seed per harvested pot. If two pots need Blinkroot and only two seeds remain, ordinary pots cannot use them. Reservations govern only this sentinel’s planting. Players can still withdraw seeds.
- Switching strategies or recalling clears existing pot reservations.
- The folded item remembers your selected strategy.

## Work efficiency {#work}

Open **Manage → Work** on a Garden or Woodland Sentinel. Harvesting, sowing or chopping takes **0.8, 0.6, 0.4 or 0.3 seconds** at levels 1–4. Harvesting and replanting are separate actions. Level 2 costs 8 Iron or Lead Bars. Levels 3 and 4 cost 8 and 16 Gold or Platinum Bars respectively. Only unfavorited inventory bars count. Existing sentinels start at level 1 and retain upgrades through recall and reload.

Both sentinels scan while working. After felling a tree the sentinel scans again within half a second. It prioritizes queued trees over distant drops and still attracts nearby loot in flight.

The panel shows successful harvests or trees felled, plantings and idle seconds over the last 60 seconds, plus the last state before opening the window. Management, disabled automation and repairs do not count as idle. Optional diagnostics log job results and a summary every 10 seconds. Search for `[Work ` in single-player `client.log` or multiplayer `server.log`. Recall and reload reset the counters and turn logging off.

## Upgrades {#upgrades}

Open **Manage → Upgrades** to upgrade speed and storage separately. Maxing both tracks costs **16** Iron/Lead Bars and **16** Gold/Platinum Bars in total.

<!-- specs:garden-upgrades -->
| Tier | Cost per track | Storage | Speed |
| --- | --- | --- | --- |
| I | Base | 20 slots | 100% |
| II | 8 Iron or Lead Bars | 40 slots | 150% |
| III | 8 Gold or Platinum Bars | 60 slots | 200% |
<!-- /specs -->

- Upgrades consume only [unfavorited](./index.md#terms) bars in your inventory.
- Speed upgrades only increase movement speed; harvesting and planting animation timing stays the same.

![Garden Sentinel management UI: Upgrades tab, health repair bar and storage/speed upgrade buttons highlighted](/ui/service.png)

## Repair and downtime {#repair}

- Base health is **250** HP; work pauses below **20%** health.
- After **10 seconds** without damage, it recovers **1%** per second.
- Click the health bar under **Manage → Upgrades** to spend **1** unfavorited Iron or Lead Bar for **25%** HP.
- Lethal damage starts a **60-second** rebuild in place while keeping inventory and area (**15 seconds** saved per bar). Recall pauses the timer and redeployment resets the work center.

## Troubleshooting {#troubleshooting}

### Why is a harvested pot empty? {#empty-pots}

- Check whether matching seeds remain in the Warehouse.
- Under **Replant in place**, harvested pots wait for the same herb.
- Under **Balanced**, larger seed stacks do not raise priority for that herb.

## Multiplayer {#multiplayer}

Nearby players can right-click **Manage** the same way as in single player, or run `/robot status` and use commands. See [Multiplayer](./online.md).

## Related pages {#related}

[Crafting](./craft.md) · [Robot Assistant](./index.md) · [Multiplayer](./online.md)

---

[Source and documentation · Veeja](https://github.com/VeejaLiu/VeejaTerrariaMods/tree/main/ModSources/VeejaRobotAssistant)
