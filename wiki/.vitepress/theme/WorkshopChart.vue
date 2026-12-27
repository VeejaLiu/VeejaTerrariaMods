<script setup>
import { computed, onMounted, onUnmounted, ref } from 'vue'

const props = defineProps({
  dates: { type: Array, required: true },
  series: { type: Array, required: true },
  label: { type: String, required: true },
  compact: Boolean,
  wide: Boolean
})

// Match the rendered width so axis labels keep a readable size.
const root = ref(null)
const width = ref(props.wide ? 1060 : 500)
let observer
onMounted(() => {
  observer = new ResizeObserver(([entry]) => {
    if (entry.contentRect.width) width.value = Math.round(entry.contentRect.width)
  })
  observer.observe(root.value)
})
onUnmounted(() => observer?.disconnect())

const box = computed(() => props.compact
  ? { w: width.value, h: 90, l: 8, r: 8, t: 10, b: 10 }
  : { w: width.value, h: props.wide && width.value > 700 ? 300 : 230, l: 40, r: 22, t: 14, b: 30 })

const scale = computed(() => {
  const { w, h, l, r, t, b } = box.value
  const times = props.dates.map(d => Date.parse(d))
  const span = times.at(-1) - times[0]
  const max = Math.max(1, ...props.series.flatMap(s => s.values))
  const raw = Math.max(1, max / 4)
  const unit = 10 ** Math.floor(Math.log10(raw))
  const step = [1, 2, 2.5, 5, 10].map(n => n * unit).find(n => n >= raw && Number.isInteger(n)) ?? Math.ceil(raw)
  const top = step * 4
  const x = i => l + (span ? (times[i] - times[0]) / span : 0.5) * (w - l - r)
  const y = v => t + (1 - v / top) * (h - t - b)
  return {
    xs: times.map((_, i) => x(i)),
    ticks: [0, 1, 2, 3, 4].map(i => ({ v: i * step, y: y(i * step) })),
    lines: props.series.map(s => {
      const points = s.values.map((v, i) => ({ x: x(i), y: y(v), v }))
      return { ...s, points, path: points.map(p => `${p.x},${p.y}`).join(' ') }
    })
  }
})

// Thin out date labels that would overlap.
const labels = computed(() => {
  const out = []
  scale.value.xs.forEach((x, i) => {
    const last = i === props.dates.length - 1
    if (out.length && x - out.at(-1).x < 52) {
      if (!last) return
      if (out.length > 1) out.pop()
    }
    out.push({ x, text: props.dates[i].slice(5) })
  })
  return out
})

const active = ref(null)
function track(event) {
  const rect = event.currentTarget.getBoundingClientRect()
  const px = (event.clientX - rect.left) / rect.width * box.value.w
  active.value = scale.value.xs.reduce((best, x, i, xs) => Math.abs(x - px) < Math.abs(xs[best] - px) ? i : best, 0)
}
const tipLeft = computed(() => active.value !== null && scale.value.xs[active.value] > box.value.w / 2)
</script>

<template>
  <div ref="root" class="line-chart" :class="{ compact }">
    <svg :viewBox="`0 0 ${box.w} ${box.h}`" role="img" :aria-label="label"
      @pointermove="compact || track($event)" @pointerdown="compact || track($event)" @pointerleave="$event.pointerType === 'mouse' && (active = null)">
      <template v-if="!compact">
        <g v-for="tick in scale.ticks" :key="tick.v">
          <line class="grid" :x1="box.l" :x2="box.w - box.r" :y1="tick.y" :y2="tick.y"/>
          <text :x="box.l - 8" :y="tick.y + 4" text-anchor="end">{{ tick.v }}</text>
        </g>
        <text v-for="d in labels" :key="d.text" :x="d.x" :y="box.h - 10" text-anchor="middle">{{ d.text }}</text>
        <line v-if="active !== null" class="cursor" :x1="scale.xs[active]" :x2="scale.xs[active]" :y1="box.t" :y2="box.h - box.b"/>
      </template>
      <g v-for="line in scale.lines" :key="line.key" class="series">
        <polyline :points="line.path" :stroke="line.color"/>
        <rect v-for="(p, i) in line.points" :key="i" :x="p.x - (i === active ? 6 : 4)" :y="p.y - (i === active ? 6 : 4)"
          :width="i === active ? 12 : 8" :height="i === active ? 12 : 8" :fill="line.color"/>
      </g>
    </svg>
    <div v-if="active !== null" class="tip" :class="{ left: tipLeft }">
      <b>{{ dates[active] }}</b>
      <span v-for="line in scale.lines" :key="line.key"><i :style="{ background: line.color }"></i>{{ line.name }}<em>{{ line.values[active] }}</em></span>
    </div>
  </div>
</template>
