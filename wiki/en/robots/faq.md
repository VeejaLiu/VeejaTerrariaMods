---
title: "Robot Assistant FAQ and troubleshooting"
description: "Troubleshoot herb harvesting, sentinel rebuilds, the shared mining pickaxe, Combat Sentinel gem upgrades, unfavorited materials and multiplayer commands."
---
# Robot Assistant · FAQ

## Why does a Garden Sentinel return to a freshly planted pot? {#seedlings}

A return trip can be a pickup or a planting job. In v0.4.1 the sentinel cancels an old harvest or weeding job if it finds a seedling. If a seedling disappears, note the herb, whether the game is multiplayer, and any mods that change plant growth. See [Garden Sentinel](./garden.md).

## Does the Woodland Sentinel only cut trees on grass? {#tree-types}

As of v0.4.0, the sentinel can also harvest palms on sand and boreal trees on snow. On an existing sentinel, enable **Palm Wood** or **Boreal Wood** in **Manage → Trees**. Jungle trees need Jungle Grass on mud. Bare mud, stone and ice are excluded. See [trees and ground types](./woodland.md#trees).

## Do destroyed sentinels keep their inventory? {#destroyed-inventory}

[Garden](./garden.md), [Woodland](./woodland.md) and [Fishing](./angler.md) Sentinels rebuild in place for **60 seconds** after lethal damage while keeping all cargo, equipped gear and work area bounds. Spending one unfavorited Iron or Lead Bar on the health bar shortens rebuild time by **15 seconds**.

## Why is my Mining Sentinel fleet idle after updating? {#mining-pickaxe}

Open **Upgrades** on the [Mining Control Computer](./mining.md), insert one unfavorited pickaxe into the shared slot, and press **Start**. The entire fleet shares that tool's power and swing speed, removing it pauses excavation, and player Mining Potions do not increase robot speed.

## Can I mix gems when upgrading a Combat Sentinel chip to level II? {#combat-gems}

Yes. Combine a level I chip, **5** Gold or Platinum Bars and **3** matching gems at an Iron or Lead Anvil. Diamonds can replace any number of those three gems, or all three. Check each chip family under [Combat Sentinel chips](./combat.md#chips) and [Crafting & Calculator](./craft.md).

## Why are my bars or pickaxe ignored during upgrades and repairs? {#favorited-items}

Upgrades, manual repairs and the shared pickaxe slot only accept [unfavorited](./index.md#terms) inventory items so starred gear is never consumed by accident. `Alt + Left-click` the spare bars or pickaxe to clear the favorite star first.

## Do friends need to install Robot Assistant in multiplayer? {#multiplayer-share}

Yes. The server and every connected client must run matching builds. Nearby teammates can open **Manage** the same way as in single player, or run `/robot status` and use commands; see [Multiplayer](./online.md).

---

[Guide](./index.md) · [Installation](./install.md) · [Updates](./updates.md) · [Source and documentation · Veeja](https://github.com/VeejaLiu/VeejaTerrariaMods/tree/main/ModSources/VeejaRobotAssistant)
