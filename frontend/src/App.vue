<script setup>
import { onMounted } from 'vue'
import { useUiStore } from './stores/ui'

const ui = useUiStore()

onMounted(() => {
  ui.init()
})
</script>

<template>
  <RouterView />
</template>
