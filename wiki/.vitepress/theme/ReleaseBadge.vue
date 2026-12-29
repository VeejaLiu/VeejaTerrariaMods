<script setup>
import { computed } from 'vue'
import { useData, withBase } from 'vitepress'
import { releases } from '../catalog.mjs'

const props = defineProps({
  mod: { type: String, required: true }
})

const { lang } = useData()
const l = computed(() => Number(lang.value === 'en-US'))
const t = (zh, en) => (l.value ? en : zh)
const rel = computed(() => releases[props.mod])
</script>

<template>
  <p v-if="rel">
    <template v-if="rel.workshopUrl">
      <a :href="rel.workshopUrl" target="_blank" rel="noreferrer">{{ t('Steam 创意工坊', 'Steam Workshop') }}</a>
      · {{ rel.workshopVersion }} · {{ rel.statusText[l] }}
    </template>
    <template v-else>
      {{ rel.statusText[l] }}
    </template>
    <template v-if="rel.videoUrl">
      · <a :href="rel.videoUrl" target="_blank" rel="noreferrer">{{ t('五种机器人实机演示', 'Gameplay video') }}</a>
    </template>
    <br>
    <a href="https://discord.gg/hwrgHYgrNh" target="_blank" rel="noreferrer"><img :src="withBase('/s/d.png')" width="125" height="18" style="display:inline-block;margin-top:8px" alt="Join our Discord"></a>
  </p>
</template>
