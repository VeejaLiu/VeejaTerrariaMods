---
title: "Terraria NPC Happiness Display and shop discount guide"
description: "Use NPC Happiness Display to check housing distances, neighbor preferences and how to lower Goblin Tinkerer buy prices to 75%."
---
# NPC Happiness Display

Shows live buy/sell multipliers, nearby neighbors and housing tips whenever you talk to a housed NPC. **Client-side only**—servers and friends do not need it, and you can hide the panel anytime.

<ReleaseBadge mod="town" />

## Reading discounts {#discounts}

1. Talk to any housed town NPC to view the price and happiness breakdown beneath the dialogue buttons.
2. Green checks show active bonuses, orange crosses show unmet preferences, and red indicates price penalties.
3. Buy **79%** means an item priced at 100 Copper costs 79 Copper before other discounts; Sell is the multiplier NPCs pay you.

![NPC Happiness Display in-game UI: crowding warning and price multipliers](/live/crowding.png)

## Neighbor distance {#neighbors}

- Neighbor checks use **housing coordinates** and require a distance of **less than 25 tiles**.
- Keeping the Mechanic **15 tiles** from the Goblin Tinkerer and moving the Dye Trader from **34** to **16 tiles** lowers Buy from **79%** to the **75%** floor.
- Reopen dialogue after moving housing flags to refresh the readout.

![NPC housing distance diagram (animated illustration)](/neighbors.gif)

## Mod configuration {#settings}

<!-- specs:town-settings -->
| Option | Default | Effect | When to change |
| --- | --- | --- | --- |
| **Show happiness panel** | On | Shows prices, neighbors and housing tips below NPC dialogue (client-side, live toggle) | Turn off to keep vanilla dialogue only |
<!-- /specs -->

---

[Installation](./install.md) · [FAQ](./faq.md) · [Updates](./updates.md) · [Source and documentation · Veeja](https://github.com/VeejaLiu/VeejaTerrariaMods/tree/main/ModSources/NPCHappinessDisplay)
