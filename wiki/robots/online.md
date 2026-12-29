---
title: "机器人助手多人游戏管理窗口与 /robot 联机命令"
description: "了解机器人助手的服务端安装要求，通过管理窗口存取共享机器人的物品，并在需要时使用 /robot 命令。"
---
# 多人游戏与共享管理

机器人助手需要服务器和所有玩家安装同一版本。

## 管理窗口 {#windows}

先放下鼠标上的物品，靠近机器人或采矿电脑打开「管理」。左键拿放整组，右键拆分，Shift 点击快速转移。等待服务器确认后再整理背包。

联机时，钓鱼哨兵会保留鱼饵的格位。两人同时启动或停止采矿站，只执行一次。

服务器负责物品转移。关闭窗口或走远时，手上物品会放回主背包，放不下的部分掉在脚边。断线时，手上物品会掉在角色离线的位置。

`/robot` 和 `/vjra mine` 命令仍可使用，适合需要按编号操作时。

林地巡卫的[树种设置](./woodland.md#trees)由队友共享。有人打开管理窗口时，巡卫会暂停，最后一人关闭窗口后恢复工作。

## 共享命令 {#shared-robots}

附近玩家可以取物、召回机器人，请在可信好友间使用。先输入 `/robot status` 查看 20 格内最近的巡卫或哨兵。将下表中的 5 换成实际编号，重新进服后要再确认。

| 命令 | 作用 |
|---|---|
| `/robot 5 area` | 切换本机工作区显示 |
| `/robot 5 put` | 存入手持物品 |
| `/robot 5 take 1` | 整组取出第 1 格，预留空位 |
| `/robot 5 repair` | 消耗材料维修 |
| `/robot 5 cargo` | 花圃巡卫、林地巡卫或钓鱼哨兵扩容 |
| `/robot 5 recall` | 召回 |

[矿站与战斗命令表](https://github.com/VeejaLiu/VeejaTerrariaMods/blob/main/ModSources/VeejaRobotAssistant/docs/multiplayer.md)

手持未收藏的镐，也可在采矿电脑附近用 `/vjra mine pick` 装入或更换，用 `/vjra mine unpick` 卸下，用 `/vjra mine status` 查看镐力和速度。

---

[源码与说明 · Veeja](https://github.com/VeejaLiu/VeejaTerrariaMods/tree/main/ModSources/VeejaRobotAssistant)
