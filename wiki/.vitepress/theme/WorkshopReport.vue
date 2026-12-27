<script setup>
import { computed, onMounted, ref } from 'vue'
import { useData, withBase } from 'vitepress'
import { ArrowUpRight, ChartLine, Eye, MessageSquare, MessagesSquare, Pin, Star, Users } from 'lucide-vue-next'
import { modCatalog, releases } from '../catalog.mjs'
import {
  comments, commentsUrl, discussionsUrl, highlights, metrics, rating, seriesColors, signed,
  snapshots, threadUrl, threads, totals, workshopList
} from '../workshop.mjs'
import WorkshopChart from './WorkshopChart.vue'
import './workshop.css'

const { lang } = useData()
const l = computed(() => Number(lang.value === 'en-US'))
const t = (zh, en) => (l.value ? en : zh)
const name = mod => t(mod.zh, mod.en)
const modOf = slug => modCatalog.find(mod => mod.slug === slug)
const icon = slug => withBase('/' + slug + '.png')
const color = n => seriesColors[n % seriesColors.length]

const ready = ref(false)
onMounted(() => { ready.value = true })

const icons = [Users, Star, Eye, MessageSquare, MessagesSquare]
const dates = snapshots.map(s => s.date)
const sums = snapshots.map(totals)
const latest = snapshots.at(-1)
const previous = snapshots.at(-2)

const view = ref('all')
const filter = ref('all')

const charts = computed(() => metrics.map((m, i) => {
  const series = view.value === 'total'
    ? [{ key: 'total', name: t('合计', 'Total'), color: color(0), values: sums.map(s => s[i]) }]
    : modCatalog.map((mod, n) => ({
        key: mod.slug, name: name(mod), color: color(n), values: snapshots.map(s => s.mods[mod.slug][i])
      })).filter(s => view.value === 'all' || s.key === view.value)
  const title = m.label[l.value]
  const values = view.value === 'all' ? sums.map(s => s[i]) : series[0].values
  return {
    key: m.key, title, icon: icons[i], series,
    summary: `${title}: ` + series.map(s => `${s.name} ${s.values.join(' → ')}`).join('; '),
    total: values.at(-1),
    change: values.length > 1 ? values.at(-1) - values.at(-2) : null
  }
}))

const feed = computed(() => modCatalog
  .filter(mod => filter.value === 'all' || mod.slug === filter.value)
  .flatMap(mod => comments[mod.slug].map(item => ({ ...item, mod })))
  .sort((a, b) => b.time.localeCompare(a.time)))
const tone = n => (n > 0 ? 'up' : n < 0 ? 'down' : 'flat')
</script>

<template>
  <main class="wiki report">
    <header class="valley">
      <h1>{{ t('创意工坊', 'Workshop') }} <span>{{ t('报表', 'Report') }}</span></h1>
      <p>{{ t(`Steam 创意工坊公开数据 · 最近核对 ${latest.date}`, `Public Steam Workshop data · Last checked ${latest.date}`) }}</p>
      <a class="find" :href="workshopList" target="_blank" rel="noreferrer">
        {{ t('打开 Veeja 的创意工坊', "Open Veeja's Workshop") }}<ArrowUpRight :size="18"/>
      </a>
    </header>

    <div class="shelf">
      <h2 id="trend"><ChartLine/>{{ t('数据趋势', 'Trends') }}</h2>
      <fieldset class="controls legend" :disabled="!ready">
        <legend>{{ t('查看', 'Show') }}</legend>
        <button type="button" :aria-pressed="view === 'all'" @click="view = 'all'">{{ t('全部模组', 'All mods') }}</button>
        <button type="button" :aria-pressed="view === 'total'" @click="view = 'total'">{{ t('合计', 'Total') }}</button>
        <button v-for="(mod, n) in modCatalog" :key="mod.slug" type="button" :aria-pressed="view === mod.slug" @click="view = mod.slug">
          <i :style="{ background: color(n) }"></i>{{ name(mod) }}
        </button>
      </fieldset>

      <div class="charts">
        <section class="panel chart" v-for="c in charts" :key="c.key" :id="c.key">
          <div class="chart-head">
            <h3><component :is="c.icon" :size="18"/>{{ c.title }}</h3>
            <div class="chart-total">
              <strong>{{ c.total }}</strong>
              <small v-if="c.change !== null" :class="tone(c.change)">{{ signed(c.change) }} {{ t('较', 'since') }} {{ previous.date.slice(5) }}</small>
            </div>
          </div>
          <WorkshopChart :dates="dates" :series="c.series" :label="c.summary" :wide="c.key === 'subscribers'"/>
        </section>
      </div>
      <p class="note">{{ t(`每张图右上角为当前选择的最新数值。评价均为「${rating[0]}」。数据为人工核对的快照，不会实时刷新。`, `Each figure is the latest value for the current selection. Every mod shows “${rating[1]}”. Figures are manually checked snapshots and do not update live.`) }}</p>

      <h2 id="feedback"><MessageSquare/>{{ t('玩家反馈', 'Player Feedback') }}</h2>
      <div class="highlights">
        <article class="panel" v-for="h in highlights" :key="h.title[1]">
          <span class="tag" :class="h.status">{{ h.status === 'fixed' ? t('已修复', 'Fixed') : t('已回应', 'Answered') }}</span>
          <h3>{{ h.title[l] }}</h3>
          <p>{{ h.body[l] }}</p>
          <a :href="commentsUrl(h.mod)" target="_blank" rel="noreferrer">{{ name(modOf(h.mod)) }} · {{ t('查看留言', 'View comments') }} ↗</a>
        </article>
      </div>

      <fieldset class="controls" :disabled="!ready">
        <legend>{{ t('作者回复', 'Author replies') }}</legend>
        <button type="button" :aria-pressed="filter === 'all'" @click="filter = 'all'">{{ t('全部', 'All') }}</button>
        <button v-for="mod in modCatalog.filter(m => comments[m.slug].length)" :key="mod.slug" type="button" :aria-pressed="filter === mod.slug" @click="filter = mod.slug">
          {{ name(mod) }} {{ comments[mod.slug].length }}
        </button>
      </fieldset>
      <ol class="panel feed" v-if="feed.length">
        <li v-for="item in feed" :key="item.mod.slug + item.time + item.author">
          <img :src="icon(item.mod.slug)" alt="" width="32" height="32">
          <div>
            <div class="meta">
              <b>{{ item.author }}</b>
              <span class="tag">{{ t('作者', 'Author') }}</span>
              <span class="tag">{{ t('摘要', 'Summary') }}</span>
              <span>{{ name(item.mod) }} · {{ item.time }}</span>
            </div>
            <p>{{ item.text[l] }}</p>
          </div>
        </li>
      </ol>
      <p v-else class="panel empty">{{ t('暂无作者回复。', 'No author replies yet.') }}</p>

      <h2 id="discussions"><MessagesSquare/>{{ t('讨论区', 'Discussions') }}</h2>
      <div class="threads">
        <article class="panel" v-for="mod in modCatalog" :key="mod.slug">
          <h3><img :src="icon(mod.slug)" alt="" width="32" height="32">{{ name(mod) }}</h3>
          <a :href="threadUrl(mod.slug, threads[mod.slug].bug)" target="_blank" rel="noreferrer"><Pin :size="14"/>{{ t('问题反馈', 'Bug Reports') }}</a>
          <a :href="threadUrl(mod.slug, threads[mod.slug].suggestion)" target="_blank" rel="noreferrer"><Pin :size="14"/>{{ t('功能建议', 'Suggestions') }}</a>
          <a class="ext" :href="discussionsUrl(mod.slug)" target="_blank" rel="noreferrer">{{ t(`回复 ${threads[mod.slug].replies} 条`, `${threads[mod.slug].replies} replies`) }} ↗</a>
          <a class="ext" :href="releases[mod.slug].workshopUrl" target="_blank" rel="noreferrer">v{{ releases[mod.slug].workshopVersion }} · {{ t('工坊页面', 'Workshop page') }} ↗</a>
        </article>
      </div>

      <footer>
        Veeja Mods Wiki · {{ t('留言时间为 UTC+8', 'Comment times are UTC+8') }}
        <a :href="withBase(l ? '/en/' : '/')">{{ t('返回全部模组', 'Back to all mods') }}</a>
      </footer>
    </div>
  </main>
</template>
