<script setup>
const props = defineProps({
  open: { type: Boolean, required: true },
  title: { type: String, default: '' },
  /** Layout mais compacto e painel mais claro (ex.: detalhes em lista) */
  compact: { type: Boolean, default: false },
})

const emit = defineEmits(['close'])

function onBackdropClick(event) {
  if (event.target === event.currentTarget) emit('close')
}
</script>

<template>
  <div v-if="open" class="modal" role="dialog" aria-modal="true" @click="onBackdropClick">
    <div class="modal__panel" :class="{ 'modal__panel--compact': props.compact }">
      <header class="modal__header" :class="{ 'modal__header--compact': props.compact }">
        <h3>{{ title }}</h3>
        <button class="button button--ghost button-close" type="button" @click="emit('close')"><strong>X</strong></button>
      </header>
      <div class="modal__content" :class="{ 'modal__content--compact': props.compact }">
        <slot />
      </div>
    </div>
  </div>
</template>

<style scoped>
.modal {
  position: fixed;
  inset: 0;
  background: rgba(0, 0, 0, 0.45);
  display: grid;
  place-items: center;
  padding: 1.5rem;
  z-index: 50;
}

.modal__panel {
  width: min(720px, 100%);
  border-radius: 24px;
  border: 1px solid rgba(255, 255, 255, 0.14);
  background: var(--card);
  backdrop-filter: blur(18px);
  color: var(--fg);
  overflow: hidden;
}

.modal__panel--compact {
  width: min(470px, 100%);
  border-radius: 14px;
  border: 1px solid var(--stroke);
  background: var(--card-strong);
  box-shadow: 0 12px 28px rgba(0, 0, 0, 0.12);
}

.modal__header {
  display: flex;
  justify-content: space-between;
  gap: 1rem;
  align-items: center;
  padding: 1.25rem 1.25rem 0.75rem;
}

.modal__header--compact {
  padding: 0.85rem 1rem 0.65rem;
}

.modal__header--compact h3 {
  font-size: 1rem;
  font-weight: 700;
}

.modal__content {
  padding: 0 1.25rem 1.25rem;
}

.modal__content--compact {
  padding: 0 1rem 1rem;
}
</style>

