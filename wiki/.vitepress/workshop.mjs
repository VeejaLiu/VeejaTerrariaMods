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
  }
]

// Author replies only, in UTC+8. Player names are masked before they are stored.
const c = (time, text) => ({ time, author: 'Veeja', text })
export const comments = {
  robots: [
    c('2026-12-29 20:48', [
      '回复 P***，询问加快草药生长的模组名称、关掉的是整个模组还是该项设置，并请他提供日志和问题录像。',
      'Asked P*** for the growth mod name, whether the whole mod or only its growth setting was turned off, and for a log and a video of the issue.'
    ]),
    c('2026-12-29 14:28', [
      '补充询问 P*** 是否安装了会改变植物生长速度或种植机制的模组。',
      'Also asked P*** whether any installed mods change plant growth speed or planting mechanics.'
    ]),
    c('2026-12-29 14:25', [
      '回复 P*** 关于花圃巡卫反复收割新种草药的反馈，询问是否为原版草药、具体种类，以及是否联机游玩。',
      'Asked P*** about the Garden Sentinel reharvesting newly planted herbs: whether they are vanilla, which kind, and whether it happened in multiplayer.'
    ]),
    c('2026-12-26 13:07', [
      '回复 P***：已在 v0.4.0 修复。旧巡卫需在「管理 → 树种」开启对应树种，新巡卫默认全开。裸泥块、石块和冰块仍不适用。',
      'Replied to P***: fixed in v0.4.0. Existing sentinels need the new types enabled under Manage → Trees; new ones have all enabled. Bare mud, stone and ice remain excluded.'
    ]),
    c('2026-12-12 17:08', [
      '回复 H***，称联机部署后消失或闲置的问题已在 v0.1.3 修复。',
      'Replied to H*** that robots disappearing or sitting idle after multiplayer deployment was fixed in v0.1.3.'
    ]),
    c('2026-12-08 23:13', [
      '回复 H***，称联机无法打开管理窗口的问题已定位，计划在 v0.1.2 修复。',
      'Replied to H*** that the multiplayer Manage window issue was found and a fix was planned for v0.1.2.'
    ]),
    c('2026-11-23 23:24', [
      '回复 H*** 的合成站与材料问题。当时配方为铁砧或铅砧，折叠花圃巡卫 12 铁锭或铅锭、20 木材、3 太阳花种子；折叠林地巡卫另需 10 橡实。',
      'Explained the station and materials to H***. At the time both used an Iron or Lead Anvil with 12 Iron or Lead Bars and 20 wood, plus 3 Daybloom Seeds for the Garden Sentinel or 10 Acorns for the Woodland Sentinel.'
    ])
  ],
  fishing: [],
  running: [],
  town: [
    c('2026-12-18 14:57', ['回复 Z***，说明会保留当前图标。', 'Replied to Z*** that the current icons would stay.']),
    c('2026-12-18 11:01', ['回复 Z***，说明自己用 AI 辅助美术和编程，并准备在工坊描述中补充 AI 使用声明。', 'Replied to Z*** that AI helps with art and code, and that an AI disclosure would be added to the Workshop descriptions.'])
  ],
  angler: []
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
