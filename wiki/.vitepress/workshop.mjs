import { modCatalog, releases } from './catalog.mjs'

// Public Steam Workshop snapshots. Append a new entry after each check.
// Values per mod: [subscribers, favorites, unique visitors, comments, discussions].
export const workshopList = 'https://steamcommunity.com/profiles/76561198323732286/myworkshopfiles?appid=1281930'

export const metrics = [
  { key: 'subscribers', label: ['订阅', 'Subscribers'] },
  { key: 'favorites', label: ['收藏', 'Favorites'] },
  { key: 'visitors', label: ['不重复访客', 'Unique visitors'] },
  { key: 'comments', label: ['留言', 'Comments'] },
  { key: 'discussions', label: ['讨论', 'Discussions'] }
]

export const seriesColors = ['#ffd477', '#7fd1ff', '#8ee6a8', '#f59ac0', '#c3a6ff']

export const snapshots = [
  {
    date: '2026-12-23',
    mods: {
      robots: [80, 13, 267, 8, 2],
      fishing: [30, 0, 66, 1, 2],
      running: [14, 1, 28, 1, 2],
      town: [7, 1, 25, 6, 2],
      angler: [4, 0, 13, 0, 2]
    }
  },
  {
    date: '2026-12-26',
    mods: {
      robots: [87, 13, 272, 9, 2],
      fishing: [35, 1, 80, 1, 2],
      running: [16, 1, 38, 1, 2],
      town: [9, 1, 29, 6, 2],
      angler: [6, 0, 21, 0, 2]
    }
  },
  {
    date: '2026-12-27',
    mods: {
      robots: [89, 13, 274, 10, 2],
      fishing: [41, 1, 90, 1, 2],
      running: [18, 1, 40, 1, 2],
      town: [9, 1, 32, 6, 2],
      angler: [8, 0, 26, 0, 2]
    }
  },
  {
    date: '2026-12-29',
    mods: {
      robots: [94, 13, 278, 13, 2],
      fishing: [46, 1, 102, 1, 2],
      running: [20, 1, 40, 1, 2],
      town: [9, 1, 33, 6, 2],
      angler: [9, 0, 29, 0, 2]
    }
  },
  {
    date: '2026-12-30',
    mods: {
      robots: [98, 13, 284, 16, 2],
      fishing: [49, 1, 108, 1, 2],
      running: [21, 1, 41, 1, 2],
      town: [10, 1, 34, 6, 2],
      angler: [9, 0, 30, 0, 2]
    }
  },
  {
    date: '2027-01-01',
    mods: {
      robots: [105, 13, 292, 20, 2],
      fishing: [52, 1, 115, 1, 2],
      running: [22, 1, 41, 1, 2],
      town: [12, 1, 38, 6, 2],
      angler: [9, 0, 31, 0, 2]
    }
  }
]

export const rating = ['评价数不足', 'Not enough ratings']

export const workshopId = slug => new URL(releases[slug].workshopUrl).searchParams.get('id')
export const commentsUrl = slug => `https://steamcommunity.com/sharedfiles/filedetails/comments/${workshopId(slug)}`
export const discussionsUrl = slug => `https://steamcommunity.com/sharedfiles/filedetails/discussions/${workshopId(slug)}`
export const threadUrl = (slug, id) => `https://steamcommunity.com/workshop/filedetails/discussion/${workshopId(slug)}/${id}/`

// Pinned bilingual threads opened on 2026-12-23.
export const threads = {
  robots: { bug: '581691347362240378', suggestion: '581691347362240416', replies: 0 },
  fishing: { bug: '581691347362240424', suggestion: '581691347362240430', replies: 0 },
  running: { bug: '581691347362240596', suggestion: '581691347362240619', replies: 0 },
  town: { bug: '581691347362240551', suggestion: '581691347362240571', replies: 0 },
  angler: { bug: '581691347362240642', suggestion: '581691347362240666', replies: 0 }
}

export const highlights = [
  {
    mod: 'robots',
    status: 'fixed',
    title: ['林地巡卫只砍草地上的树', 'Woodland Sentinel only cut trees on grass'],
    body: [
      'P*** 反馈林地巡卫不砍沙子、雪地等地面上的树。v0.4.0 新增「管理 → 树种」，可开启雪地树、棕榈树、丛林树等。作者已回复，玩家尚未确认。',
      'P*** reported that the Woodland Sentinel skipped trees on sand, snow and other ground. v0.4.0 adds Manage → Trees for boreal, palm, jungle and more. The author has replied; the player has not confirmed yet.'
    ]
  },
  {
    mod: 'robots',
    status: 'fixed',
    title: ['联机仓库与部署问题', 'Multiplayer storage and deployment'],
    body: [
      'H*** 反馈联机无法打开仓库，以及部署后消失或闲置。作者先后回复了修复版本，v0.4.0 起联机可使用与单人相同的管理窗口。玩家此后没有再留言确认。',
      'H*** reported that storage would not open in multiplayer and that deployed robots disappeared or sat idle. The author replied with fixes, and since v0.4.0 multiplayer uses the same Manage windows as single player. The player has not confirmed since.'
    ]
  },
  {
    mod: 'town',
    status: 'closed',
    title: ['关于 AI 图标的意见', 'Feedback on AI-generated icons'],
    body: [
      'Z*** 在四个模组下提出对 AI 图标的批评。作者说明了 AI 的使用方式，补充了 AI 使用声明，并保留当前图标。',
      'Z*** criticized the AI-generated icons on four mods. The author explained how AI is used, added an AI disclosure and kept the current icons.'
    ]
  },
  {
    mod: 'robots',
    status: 'fixed',
    title: ['花圃巡卫提前收割新种草药', 'Garden Sentinel harvested newly planted herbs'],
    body: [
      'P*** 反馈花圃巡卫会收割刚种下的原版草药。作者复现后确认，Quality of Terraria 的「草药总是盛开」会让幼苗被当成可收割。v0.4.1 会保留幼苗。玩家随后表示感谢，但没有说明是否已更新复测。',
      'P*** reported that the Garden Sentinel harvested newly planted vanilla herbs. The author reproduced it and found that Quality of Terraria\'s “Herbs Can Bloom in Any Condition” made seedlings look harvestable. v0.4.1 leaves seedlings alone. The player later said thanks, but did not say whether they had updated and retested.'
    ]
  },
  {
    mod: 'robots',
    status: 'fixed',
    title: ['战斗哨兵巡逻后回到中心', 'Combat Sentinel returned to the patrol center'],
    body: [
      'P*** 反馈战斗哨兵巡逻范围较大时会回到指定的巡逻点，并继续朝原来的方向走。作者复现后，在 v0.4.2 改为拾取后回到路线上最近的位置。玩家尚未确认。',
      'P*** reported that a Combat Sentinel with a wide patrol range returned to the assigned patrol point and kept going the same way. After reproducing it, the author changed v0.4.2 so the sentinel rejoins the nearest point on its route after looting. The player has not confirmed yet.'
    ]
  }
]

// Public comments in UTC+8, newest first within each mod.
// Player names are masked as the first letter plus ***. Links, emails and account IDs are removed.
const c = (time, author, text) => ({ time, author, text })
export const comments = {
  robots: [
    c("2026-12-31 03:10", "Veeja", [
      "@P*** 谢谢提醒。战斗哨兵离开巡逻路线去拾取掉落物后，会飞回中心，这个问题我已复现，并在创意工坊的 v0.4.2 中修复。现在它会回到路线上最近的位置，继续走到尽头再折返。另外也修复了它可能卡在世界边缘的问题。\n\n如果关掉自动拾取后仍会回到中心，请告诉我。不需要录像。",
      "@P*** Thanks for the heads-up! I reproduced the return-to-center behavior after the Combat Sentinel went off its patrol route to collect a drop. I've fixed that in v0.4.2, which is now live on the Workshop. It now rejoins the nearest point on its route and continues to the end before turning around. I also fixed a separate issue where it could get stuck at the edge of the world.\n\nIf it still returns to the center with Auto Loot turned off, please let me know. No video needed!"
    ]),
    c("2026-12-31 02:44", "P***", [
      "另外，巡逻模式下，如果战斗哨兵离指定巡逻点太远，巡逻范围大约设到 25 以上时（我测得不多），它会回到被指定巡逻的位置，并继续朝原来的方向走。",
      "Also, during patrol mode, if the combat sentinel gets too far from where it was told to patrol at, if you set the patrol range about 25+ (I didn't test it much) it goes back to the spot it was told to patrol at, and going in the same direction it was going in."
    ]),
    c("2026-12-30 23:44", "P***", [
      "好的，太好了。谢谢你帮我处理这个问题，不像有些人那样。抱歉没能录视频，当时太累了没打开 OBS，而且我的电脑也比较旧。祝你今天愉快！",
      "Alright sweet. Thanks for helping with my problem unlike some people. Sorry that I couldn't get a video, I was too tired at the time to get OBS, besides the fact that my computer is old. Have a good day!"
    ]),
    c("2026-12-30 19:20", "Veeja", [
      "@P***\n\n谢谢你提供的信息！我已经在安装 Quality of Terraria 的情况下成功复现了这个问题。\n\n原因是「草药在任何条件下都会开花」这个设置。即使关闭了草药加速生长，这个问题仍会出现。\n\n我用七种原版草药，把这两项设置的四种组合都测过。v0.4.0 可以复现，v0.4.1 在每一项测试里都阻止了提前收割。\n\n请确认机器人助手已更新到 v0.4.1。Quality of Terraria 的这两项设置都可以继续开着。\n\n如果 v0.4.1 上仍然出现，请告诉我。再次感谢你帮忙追查这个问题！",
      "@P***\n\nThanks for the information! I've successfully reproduced this issue with Quality of Terraria installed.\n\nIt turns out that the \"Herbs Can Bloom in Any Condition\" setting causes the issue, even when faster herb growth is disabled.\n\nI've tested all seven vanilla herbs with all four combinations of these two settings. The issue was reproducible in v0.4.0, and v0.4.1 successfully prevented premature harvesting in every test.\n\nPlease make sure your Robot Assistant is updated to v0.4.1. You should be able to keep both Quality of Terraria settings enabled.\n\nIf it still happens on v0.4.1, please let me know. Thanks again for helping me track this down!"
    ]),
    c("2026-12-30 16:35", "P***", [
      "加快生长的模组是 Quality of Terraria。里面有一个可以开关草药加速生长的选项。我是在世界里通过模组设置把它关掉的。",
      "The mod that accelerates the mod growth is Quality of Terraria, in it there is a option to enable and disable accelerated herb growth. I disabled it through the mod setting while in the world"
    ]),
    c("2026-12-29 20:48", "Veeja", [
      "@P***\n\n谢谢你帮忙测试！加快植物生长的模组是一条很有用的线索。\n\n能告诉我那个模组的名字吗？另外，你关掉它的时候，是停用了整个模组，还是只关闭了生长加速这项设置？\n\n复现问题后，方便把 tModLoader 的 client.log 发给我吗？这有助于我核对你的模组版本，并排查兼容问题。\n\n你可以通过我们的 Discord 发送。分享前可以去掉任何个人信息。\n\n如果方便，一段问题的短视频也会很有帮助。\n\n再次感谢你协助调查！",
      "@P***\n\nThanks for testing this! The plant growth acceleration mod is a particularly interesting clue.\n\nCould you tell me the name of that mod? Also, when you turned it off, did you disable the entire mod or just turn off its growth acceleration setting?\n\nWould you mind sharing your tModLoader client.log after reproducing the issue? It would help me check your mod versions and investigate potential compatibility issues.\n\nYou can send it through our Discord. Feel free to remove any personal information before sharing.\n\nA short video of the issue would also be really helpful if possible.\n\nThanks again for helping me investigate this!"
    ]),
    c("2026-12-29 17:26", "P***", [
      "是的，这些是原版草药。我所有的植株都会这样。可惜我只能玩单人。是的，我装了一个会加快植物生长的模组。我刚测试过，关掉它之后巡卫仍然会割掉没长成的草药。",
      "Yes, these are vanilla herbs. It happened to all of my plant. Sadly I can only play singleplayer. And yes, I had a mod that accelerates how much plants grow. I just tested it and the sentinel still cuts ungrown herbs even with it off."
    ]),
    c("2026-12-29 14:28", "Veeja", [
      "@P*** 还有一个问题：你有没有安装会改变植物生长速度或种植机制的模组？",
      "@P*** One more question: do you have any mods installed that change how fast plants grow or how planting works?"
    ]),
    c("2026-12-29 14:25", "Veeja", [
      "@P*** 谢谢反馈！为了方便排查，能补充几项信息吗？这些是原版草药吗？具体是哪一种草药会出现这种情况？当时是联机还是单人？",
      "@P*** Thanks for reporting this! To help me look into it, could you share a few details? Are these vanilla herbs? Which kind of herb does this happen with? And were you playing in multiplayer or single player?"
    ]),
    c("2026-12-28 00:32", "P***", [
      "我发现一个可能的新问题：花圃巡卫会收割刚种下的草药，再重新种回去，过几秒又把新种的草药收割一次。",
      "A new possible bug that I have found is that the garden sentinel harvests newly planted herbs and plants them back down, then reharvests the newly planted herb after a few seconds."
    ]),
    c("2026-12-26 13:07", "Veeja", [
      "@P*** 谢谢反馈！这个问题已在 v0.4.0 修复，工坊更新即将发布。更新到达后，请在现有林地巡卫上打开「管理 → 树种」，为沙地上的棕榈树开启棕榈木，为雪地树开启针叶木，为丛林树开启红木。泥土也可以。泥块需要先长出丛林草。裸泥块、石块和冰块仍然不适用。新制作的巡卫默认开启全部八种树。",
      "@P*** Thanks for reporting this! I’ve fixed it in v0.4.0, and the Workshop update is on its way. Once it arrives, open Manage → Trees on your existing Woodland Sentinel and enable Palm Wood for palms on sand, Boreal Wood for snow, and Rich Mahogany for jungle trees. Dirt works too. Mud needs Jungle Grass on it. Bare mud, stone and ice are still excluded. New sentinels have all eight tree types enabled by default."
    ]),
    c("2026-12-25 21:16", "P***", [
      "我不确定这是漏洞还是有意设计，但林地巡卫除了草地上的树以外都不砍（我猜各种生物群系的草地都算）。例外是沙子、泥、雪和石头。（我还没核实冰块和泥块上的树能不能砍，但我猜不能。）",
      "I am not quite sure if this is a bug or a intended feature, but the Woodland Sentinel refuses to harvest any tree except for the ones on grass (I am guessing on all biome grass), the exceptions are sand, mud, snow, and stone. (I have not fact checked if they work on ice and mud, but I assume they don't.)"
    ]),
    c("2026-12-18 09:04", "Z***", [
      "AI 图标，同上。",
      "ai icon, ditto"
    ]),
    c("2026-12-12 17:08", "Veeja", [
      "H*** 你好，谢谢反馈！机器人在联机中部署后消失或闲置的问题，已在 Veeja Robot Assistant v0.1.3 中修复。请更新到 tModLoader 2026.10，确认主机和玩家都在使用该模组的 v0.1.3，然后再部署一次机器人。如果仍然出现，请告诉我！",
      "Hi H***, thanks for reporting this! The issue where robots could disappear or sit idle after being deployed in multiplayer is fixed in Veeja Robot Assistant v0.1.3. Please update to tModLoader 2026.10, make sure the host and players are running v0.1.3 of the mod, and try deploying a robot again. Let me know if it still happens!"
    ]),
    c("2026-12-09 03:08", "H***", [
      "我发现如果在联机中部署机器人，它要么消失，要么部署后什么也不做。",
      "I found out that if I deploy a bot in multiplayer that it either disappears or deploys and does nothing."
    ]),
    c("2026-12-08 23:13", "Veeja", [
      "谢谢反馈，H***！我查到原因是联机时管理窗口被禁用了。我已经修好，并测试了两个客户端同时取出同一组物品。这个修复计划放在 v0.1.2。创意工坊目前仍是 v0.1.1，该版本的机器人仓库只能在单人中使用。",
      "Thanks for reporting this, H***! I traced it to the Manage window being disabled in multiplayer. I’ve fixed it and tested two clients trying to withdraw the same stack. The fix is planned for v0.1.2. The Workshop is still serving v0.1.1, where robot storage is available in single-player."
    ]),
    c("2026-11-30 05:14", "H***", [
      "对联机不友好。打不开机器人的物品栏。我们联机结束后，我只能切回单人。这个模组对种植非常省时间。",
      "Not multiplayer friendly. Can't access bots inventory. I just switch over to Single player after our session ends.\nThis is a huge time saver for farming."
    ]),
    c("2026-11-24 01:29", "H***", [
      "谢谢，我做出了一个，但之后想不起来自己是怎么做的。这个帮助很大。也谢谢你做了这个模组。",
      "Thanks, I crafted 1 but then I couldn't figure out how I did it. This helps a lot.\nAnd thanks for the mod."
    ]),
    c("2026-11-23 23:24", "Veeja", [
      "H*** 你好！两个都可以在铁砧或铅砧上制作。\n\n• 折叠花圃巡卫：12 个铁锭或铅锭、20 个任意木材，以及 3 颗太阳花种子。\n• 折叠林地巡卫：12 个铁锭或铅锭、20 个任意木材，以及 10 颗橡实。",
      "Hi H***! You can craft both at an Iron Anvil or a Lead Anvil.\n\n• Folded Garden Sentinel: 12 Iron or Lead Bars, 20 Wood (any type), and 3 Daybloom Seeds.\n• Folded Woodland Sentinel: 12 Iron or Lead Bars, 20 Wood (any type), and 10 Acorns."
    ]),
    c("2026-11-23 16:07", "H***", [
      "在哪个制作站做？需要哪些材料？",
      "What station to craft it? What do you need to craft it?"
    ])
  ],
  fishing: [
    c("2026-12-18 09:03", "Z***", [
      "AI 图标，同上。",
      "ai icon, ditto"
    ])
  ],
  town: [
    c("2026-12-19 08:38", "Z***", [
      "大失败。",
      "big fat l"
    ]),
    c("2026-12-18 14:57", "Veeja", [
      "@Z*** 谢谢你说明自己的看法并给出建议！我很感激。\n\n我理解低质量 AI 图标带来的反感，但我不同意随手手绘的图标就一定比 AI 生成的更好。\n\n我的模组和图标都由我自己的创作方向决定。虽然图标是 AI 生成的，但我花了很多心思去引导和修改。它们最终反映的是我作为创作者的审美和价值取向。\n\n对我来说，AI 只是帮助我把想法做出来的工具。我从来没有把它当作偷懒的借口。我对每个模组的开发、测试和改进都投入了很多精力，也为做出的成果感到高兴。\n\n我尊重你更喜欢人工绘制的作品，但我满意自己的创作选择，会继续使用现在的图标。\n\n再次感谢你分享想法！",
      "@Z*** Thanks for explaining your perspective and for the suggestions! I really appreciate it.\n\nI understand the frustration with low-effort AI-generated icons, but I respectfully disagree that a roughly hand-drawn icon is inherently better than an AI-generated one.\n\nBoth my mods and their icons are shaped by my own creative direction. While the icons are AI-generated, I've put a lot of thought and effort into guiding and refining them. They ultimately reflect my own aesthetic preferences and values as a creator.\n\nTo me, AI is simply a tool that helps me bring my ideas to life. I've never used it as an excuse to cut corners. I've put a lot of care into developing, testing, and improving each of my mods, and I'm proud of what I've created.\n\nI respect your preference for human-made artwork, but I'm happy with my creative choices and will be keeping the current icons.\n\nThanks again for sharing your thoughts!"
    ]),
    c("2026-12-18 12:07", "Z***", [
      "说实话，你可以在 tModLoader 的 Discord 或其他地方找到愿意帮你做素材的人，甚至可能免费，比 AI 订阅更便宜。",
      "tbh you could find someone willing to make assets fro you on the tmodloader discord or other places for free even (less than ai subscriptions)"
    ]),
    c("2026-12-18 12:06", "Z***", [
      "社区没有硬性规定，但我看了很难受。我想 99% 的人会更希望图标来自截图，或者哪怕用画图软件画。看到 AI 劣质图标淹没创意工坊让我很难受，尤其是新人做 tModLoader 模组时那一波波出现的情况。",
      "theres no community rule, but it pains me to see; id think 99% of people would prefer an icon made of a screenshot or done in like, literally mspaint, it hurts alot to see ai sludge icons flood the workshop (particularly in the waves that new people do when they make mods for tml)"
    ]),
    c("2026-12-18 11:01", "Veeja", [
      "@Z*** 很抱歉这些图标让你不舒服。谢谢你提到后台运行介绍里的动画。我是职业程序员，但刚开始做泰拉瑞亚模组，没有美术训练。更复杂的美术，包括图标，我依靠 AI 协助。编程上我也会用它帮忙。每个模组怎么运作我都想了很多，并花了很多小时在游戏里测试和打磨。\n\n我看到了你在四个模组下的留言，想了解是什么促使你这样说。是我漏看了某条社区规定或不成文的规矩吗？我很想听听你的看法。\n\n我会在每个创意工坊描述的顶部，用支持的九种语言说明我如何把 AI 用于美术和编程。谢谢你花时间反馈。",
      "@Z*** I'm sorry the icons bothered you. I appreciate what you said about the animations on Keep Running. I'm a professional programmer, but I'm new to Terraria modding and have no art training. I rely on AI to help me create more complex artwork, including the icons. I also use it to help with coding. I've put a lot of thought into how each mod works and spent many hours testing and refining them in game.\n\nI saw your comments on all four mods, and I'd like to understand what prompted them. Is there a community guideline or an unwritten rule about AI art that I missed? I'd appreciate your perspective.\n\nI'll add a note at the top of each Workshop description in all nine supported languages explaining how I use AI for art and programming. Thanks for taking the time to share your feedback."
    ]),
    c("2026-12-18 09:03", "Z***", [
      "AI 图标，和我之前说的一样。",
      "ai icon, ditto what i said"
    ])
  ],
  running: [
    c("2026-12-18 09:02", "Z***", [
      "AI 图标。最糟的是，从介绍里的动画看你明明会像素画，却不用。",
      "ai icon, the worst part is that you clearly have pixel art skills given the animations in the description, put them to use!"
    ])
  ],
  angler: [
  ]
}

export function totals(snapshot) {
  return metrics.map((_, i) => modCatalog.reduce((sum, mod) => sum + snapshot.mods[mod.slug][i], 0))
}

export function signed(n) {
  return n > 0 ? '+' + n : String(n)
}

export function workshopText(lang) {
  const latest = snapshots.at(-1)
  const name = mod => (lang ? mod.en : mod.zh)
  const row = cells => '| ' + cells.join(' | ') + ' |'
  return [
    lang ? '# Steam Workshop Report' : '# 创意工坊数据报表',
    '',
    lang ? `Snapshot from ${latest.date}.` : `数据核对于 ${latest.date}。`,
    '',
    row([lang ? 'Mod' : '模组', ...metrics.map(m => m.label[lang])]),
    row(['---', ...metrics.map(() => '---:')]),
    ...modCatalog.map(mod => row([name(mod), ...latest.mods[mod.slug]])),
    row([lang ? 'Total' : '合计', ...totals(latest)])
  ].join('\n')
}
