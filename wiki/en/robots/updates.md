---
title: "Robot Assistant changelog and version history"
description: "Track Robot Assistant releases, Steam Workshop status, new sentinels and save migration notes."
---
# Robot Assistant · Updates

<ReleaseBadge mod="robots" />

## 0.5.0 · 2027-01-01 {#v0-5-0}

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3784389223) · [GitHub Release](https://github.com/VeejaLiu/VeejaTerrariaMods/releases/tag/VeejaRobotAssistant/v0.5.0)

### Faster Garden and Woodland Sentinels

Open **Manage → Work** to upgrade action speed independently of travel speed. Existing sentinels start at level 1 and keep upgrades when recalled or reloaded.

- Harvesting, sowing and chopping now take 0.8, 0.6, 0.4 or 0.3 seconds per action at levels 1–4. Harvesting and replanting are separate actions.
- Level 2 costs 8 Iron or Lead Bars. Levels 3 and 4 cost 8 and 16 Gold or Platinum Bars respectively. Favorited bars are safe.
- Both sentinels look for new jobs while working. Woodland Sentinels prioritize queued trees over distant drops and still collect nearby loot in flight.
- The Work tab shows harvests or trees felled, plantings and idle time over the last 60 seconds. Open it to check why work stopped or enable optional diagnostic logs. Recall or reload resets the counters and turns logging off.

In isolated tests with level 1 movement and a 3-second scan interval, upgrading from v0.4.2 to Work level 4 cut the time to harvest and replant 20 Dayblooms from 55.6 to 20.3 seconds. Felling five trees took 13.7 seconds instead of 18.2. These are six-run medians on open ground. Tree timing excludes cleanup and replanting.

In multiplayer, update the server and all clients to v0.5.0 together.

## 0.4.2 · 2026-12-31 {#v0-4-2}

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3784389223) · [GitHub Release](https://github.com/VeejaLiu/VeejaTerrariaMods/releases/tag/VeejaRobotAssistant/v0.4.2)

Combat Sentinel patrol fixes

- After collecting drops, the sentinel rejoins the nearest point on its patrol route. It no longer flies back to the center and repeats the same side. If you shorten the route during the return trip, it uses the new endpoints.
- If a patrol extends beyond the world, the sentinel turns at the reachable edge instead of waiting for an endpoint outside the map.

Thanks to Parasite for reporting the patrol issue. Existing robots keep their settings. In multiplayer, update the server and all clients together.

## 0.4.1 · 2026-12-29 {#v0-4-1}

[Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=3784389223) · [GitHub Release](https://github.com/VeejaLiu/VeejaTerrariaMods/releases/tag/VeejaRobotAssistant/v0.4.1)

Update the server and all clients to v0.4.1 together. Existing worlds and robots need no migration.

- Garden Sentinels check the plant again while approaching and swinging. If a player or another sentinel has replanted the pot, the old job is cancelled. Unrecognized herbs are left in place.
- Fishing Sentinels now show bait in the correct slots, even when earlier slots are empty or a stack runs out.
- Two players pressing Start together no longer stop the mine. Repeated Stop requests keep it stopped.
- Garden, Woodland and Fishing Sentinels ignore work area changes from closed windows. Delayed rename and recall requests no longer affect a replacement sentinel that reuses the same NPC slot.

## 0.4.0 · 2026-12-26 {#v0-4-0}

- Choose which trees each Woodland Sentinel cuts and replants under Manage → Trees. Alongside forest and Hallow trees, you can now harvest boreal trees on snow, palms on sand, jungle trees on Jungle Grass, and Corruption, Crimson and ash trees. Bare mud, stone and ice are excluded.
- Existing sentinels keep forest and Hallow enabled. Turn on the extra types you want, even for sentinels that were folded before the update. New sentinels start with all eight enabled. Recall preserves your choices. Stock acorns for replanting. The sentinel checks for room for the wood before cutting.
- Use the same Manage windows in multiplayer as in single player. The server handles transfers. Closing the window or walking away returns held items to your inventory and drops any overflow. If you disconnect, held items drop where you left.
- Fixed sentinels getting stuck on the ground after deployment and appearing to drift away after stopping in multiplayer. Restored robots now sync as soon as they deploy.

Update the server and all clients together. The `/robot` and `/vjra mine` commands still work.

## 0.3.0 · 2026-12-20 {#v0-3-0}

- All five robots now exchange every 100 coins deposited for one coin of the next denomination, up to platinum. They keep the original coins if there is no room for change.
- Drag the title bar to save a separate window position for each robot type.
- Robot thrusters now light nearby terrain during flight and dim while hovering.
- Garden and Woodland Sentinels now descend after working overhead and approach stationary players in their work area.
- Garden Sentinels now collect herbs and seeds first and pause harvesting when storage is full.
- Balanced mode now protects the last pot of each herb type. Replant in place reserves one matching seed per harvested pot.
- Woodland Sentinels now fly over slopes, steer around obstacles and skip unreachable targets in sealed rooms.
- Reduced the default Woodland Sentinel work area from 121 × 61 to 41 × 21 tiles. Saved areas are unchanged.
- Rearranged work area controls for Garden and Woodland Sentinels into an inverted T.
- Each Mining Sentinel now costs one standard pickaxe to craft. The shared pickaxe in the Mining Computer still determines mining power and speed.
- In single player, right-click a Mining Sentinel and select Pack to inspect its cargo.
- Added pages to the miner list and a server setting for deployed miners per world. The default is 8, adjustable from 1 to 32.
- Added −10, +10 and +100 buttons for mine depth and tunnel length on each side.
- Miners now reuse active shafts, avoid starting extra shafts when supplies run out and cancel redundant shafts once a tunnel opens.
- With ore tracking and flood prevention enabled, miners now replace each safe shoreline ore tile with one stone block as they mine it.
- Miners now check for water and lava above loose sand and seal freshly exposed lava with stone.
- New Combat Sentinels now follow the player in Escort mode by default.
- In Escort mode, Nearest now prioritizes enemies closest to the protected player.
- Combat Sentinels now inherit the deploying player’s active enemy banner bonuses to damage and defense.
- Combined equipment and inventory in one panel. Combat Sentinel packs can now be upgraded independently from 20 to 40 and then 60 slots.
- Combat Sentinels can now use the Falcon Blade, Fruitcake Chakram and boomerangs. They wait for returning weapons before throwing again.
- Throwing Knives, Poisoned Knives and Shuriken now go directly in the weapon slot. Each successful throw consumes one.
- Combat Sentinels can now collect multiple drops while flying or fighting. When idle, they retrieve enemy drops within 40 tiles.
- Improved collection of submerged drops and items stuck near obstacles.
- Single player and multiplayer now use /vjra mine. Robot Settings groups local preferences and mining automation.
- Standard builds retain automatic exploration and robot management. Fast mining, unlimited supplies, diagnostic logs and test commands require a developer build. Standard builds ignore old debug settings.
- Developer builds now log garden, woodland and mining activity in the background, with optional chat summaries. Developers can grant individual supplies and adjust fleet levels.

## 0.2.0 · 2026-12-16 {#v0-2-0}

Fishing, Mining and Combat Sentinels join the workers. Shared commands, escort formations, mine supplies and potion bonuses are included.

### Mining fleet save migration {#mining-migration}

Older worlds keep unlocked movement and cargo levels (including legacy level IV compatibility). Former drill levels no longer apply and have been replaced by a shared pickaxe slot; insert an unfavorited pickaxe under **Upgrades** on the Mining Control Computer before restarting an old mine.

### Combat chip save migration {#combat-chip-migration}

Old tier III Fire Control, Supply and Armor chips convert to tier II in the same family, and the old Nanorepair chip becomes Armor II. Sonar, Spell Specialist and the retired Melee Specialist become Blank Chip Templates; equipped templates move to the robot backpack when possible, or can be removed from their original slots if full.

---

[Guide](./index.md) · [Installation](./install.md) · [FAQ](./faq.md) · [Source and documentation · Veeja](https://github.com/VeejaLiu/VeejaTerrariaMods/tree/main/ModSources/VeejaRobotAssistant)
