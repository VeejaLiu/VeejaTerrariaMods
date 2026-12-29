<script setup>
import { useData, withBase } from 'vitepress'
import { computed } from 'vue'
import { Search, ArrowUpRight, Boxes, ChartLine } from 'lucide-vue-next'
import { modCatalog, releaseLabel } from '../catalog.mjs'
import { metrics, seriesColors, snapshots, totals } from '../workshop.mjs'
import WorkshopChart from './WorkshopChart.vue'
import './workshop.css'

const latest = snapshots.at(-1)
const sums = snapshots.map(totals)
const dates = snapshots.map(s => s.date)
const spark = i => [{ key: metrics[i].key, name: metrics[i].label[l.value], color: seriesColors[i % seriesColors.length], values: sums.map(s => s[i]) }]

const { lang } = useData()
const en = computed(() => lang.value === 'en-US')
const l = computed(() => Number(en.value))
const t = (zh, english) => (en.value ? english : zh)
const link = slug => withBase((en.value ? '/en/' : '/') + slug + '/')

function search() {
  document.querySelector('.VPNavBarSearch .DocSearch-Button')?.click()
}
</script>

<template>
  <main class="wiki">
    <header class="valley">
      <h1>Veeja Mods <span>Wiki</span></h1>
      <p>{{ t('泰拉瑞亚 · 选择模组进入独立百科','Terraria · Select a mod to open its dedicated guide') }}</p>
      <button class="find" @click="search">
        <Search :size="21"/>{{ t('搜索全部模组（结果标明所属模组）…','Search across mods (results tagged by mod)…') }}<kbd>Ctrl K</kbd>
      </button>
      <a href="https://discord.gg/hwrgHYgrNh" target="_blank" rel="noreferrer" style="display:inline-block;margin-top:12px"><img :src="withBase('/s/d.png')" width="172" height="36" alt="Join our Discord"></a>
    </header>
    <div class="shelf">
      <h2><Boxes/>{{ t('独立模组入口','Independent Mods') }}</h2>
      <div class="tiles">
        <a class="mod" v-for="mod in modCatalog" :key="mod.slug" :href="link(mod.slug)">
          <div class="item">
            <img :src="withBase('/' + mod.slug + '.png')" alt="" width="72" height="72">
            <small>{{ releaseLabel(mod.slug, l) }}</small>
          </div>
          <h3>{{ t(mod.zh, mod.en) }}<ArrowUpRight :size="19"/></h3>
          <p>{{ mod.summary[l] }}</p>
        </a>
      </div>
      <h2><ChartLine/>{{ t('创意工坊报表','Workshop Report') }}</h2>
      <a class="report-link" :href="withBase((en ? '/en/' : '/') + 'workshop.html')">
        <div v-for="(m, i) in metrics" :key="m.key" class="spark">
          <b>{{ sums.at(-1)[i] }}</b>{{ m.label[l] }}
          <WorkshopChart compact :dates="dates" :series="spark(i)" :label="m.label[l] + ' ' + sums.map(s => s[i]).join(' → ')"/>
        </div>
        <strong>{{ latest.date }}<ArrowUpRight :size="18"/></strong>
      </a>
      <footer>
        Veeja Mods Wiki · {{ t('每个模组独立安装、独立发布，包含各自的使用指南、安装说明、常见问题与更新日志','Each mod is independent and includes its own guide, installation, FAQ and changelog') }}
        <a href="https://github.com/VeejaLiu/VeejaTerrariaMods/issues">{{ t('反馈问题','Report an issue') }} ↗</a>
      </footer>
    </div>
  </main>
</template>
