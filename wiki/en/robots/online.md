---
title: "Robot Assistant multiplayer windows and /robot commands"
description: "Check Robot Assistant server requirements, manage shared robots from the same windows as single player, and keep /robot commands when needed."
---
# Multiplayer and shared management

Install matching Robot Assistant versions on the server and all clients.

## Management windows {#windows}

Clear your cursor and open **Manage** near a robot or the mining computer. Left-click to move a stack, right-click to split it, or Shift-click for a quick transfer. Wait for confirmation before rearranging your inventory.

Fishing Sentinels keep bait in its original slots in multiplayer. If two players start or stop the mine at the same time, the command runs once.

The server handles transfers. Closing the window or walking away returns held items to your main inventory. Overflow drops at your feet. On disconnect, held items drop where you left the world.

`/robot` and `/vjra mine` remain available when you need to act by ID.

Players share [tree settings](./woodland.md#trees) for each Woodland Sentinel. It pauses while anyone has its Manage window open and resumes when the last viewer closes it.

## Shared commands {#shared-robots}

Nearby players can withdraw supplies and recall robots. Play with trusted friends. Use `/robot status` within 20 tiles of a worker or combat robot. Replace 5 with its current ID and check again after reconnecting.

| Command | Action |
|---|---|
| `/robot 5 area` | Toggle local overlay |
| `/robot 5 put` | Deposit selected item |
| `/robot 5 take 1` | Withdraw stack 1 into a free slot |
| `/robot 5 repair` | Spend materials to repair |
| `/robot 5 cargo` | Expand garden, woodland or fishing storage |
| `/robot 5 recall` | Recall |

[Mining and combat commands](https://github.com/VeejaLiu/VeejaTerrariaMods/blob/main/ModSources/VeejaRobotAssistant/docs/multiplayer.md)

You can also hold an unfavorited pickaxe near the Mining Control Computer and run `/vjra mine pick` to swap it, `/vjra mine unpick` to remove it, and `/vjra mine status` to check fleet stats.

---

[Source and documentation · Veeja](https://github.com/VeejaLiu/VeejaTerrariaMods/tree/main/ModSources/VeejaRobotAssistant)
