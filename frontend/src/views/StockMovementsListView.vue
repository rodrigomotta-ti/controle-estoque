<script setup>
import { onMounted, ref } from 'vue'
import http from '../api/http'
import AppShell from '../components/AppShell.vue'
import ModalDialog from '../components/ModalDialog.vue'

const movements = ref([])
const loading = ref(false)
const selected = ref(null)
const detailsLoading = ref(false)
const detailsError = ref('')

async function loadMovements() {
  loading.value = true
  try {
    const { data } = await http.get('/stockmovements')
    movements.value = data
  } finally {
    loading.value = false
  }
}

async function openDetails(movement) {
  selected.value = null
  detailsError.value = ''
  detailsLoading.value = true
  try {
    const { data } = await http.get(`/stockmovements/${movement.id}`)
    selected.value = data
  } catch (error) {
    detailsError.value = error.response?.data?.message || 'Não foi possível carregar os detalhes.'
  } finally {
    detailsLoading.value = false
  }
}

function closeDetails() {
  selected.value = null
  detailsError.value = ''
  detailsLoading.value = false
}

function formatDate(value) {
  try {
    const date = new Date(value)

    const time = new Intl.DateTimeFormat('pt-BR', { hour: '2-digit', minute: '2-digit' }).format(date)

    const day = new Intl.DateTimeFormat('pt-BR', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric'
    }).format(date)

    return `${day} · ${time}`
  } catch {
    return value
  }
}

onMounted(loadMovements)
</script>

<template>
  <AppShell>
    <section class="page-header">
      <div>
        <p class="eyebrow">Gestão de estoque</p>
      </div>
      <span class="badge">{{ movements.length }} registros</span>
    </section>

    <article class="card">
      <div class="section-heading">
        <span class="badge">Histórico</span>
        <h3 class="font-size-l">MOVIMENTAÇÕES DE ENTRADAS E SAÍDAS</h3>
      </div>

      <div v-if="loading" class="empty-state">Carregando movimentações...</div>
      <div v-else-if="!movements.length" class="empty-state">Nenhuma movimentação registrada ainda.</div>

      <div v-else class="stack-list">
        <button
          v-for="movement in movements"
          :key="movement.id"
          class="list-card"
          type="button"
          @click="openDetails(movement)"
        >
        
        <div class="list-card__meta-movements">
          <span :class="movement.type === 'Exit' ? 'pill pill--exit' : 'pill pill--entry'">
            {{ movement.type === 'Exit' ? 'Saída' : 'Entrada' }}
          </span>
        </div>
        
        <div>
            <strong>{{ movement.productName }}</strong>
            <span>{{ movement.productSku }} • {{ movement.performedBy }}</span>
          </div>
          <div class="list-card__meta">
            <span>{{ movement.quantity }} un. • {{ formatDate(movement.occurredAtUtc) }}</span>
          </div>
          <p>{{ movement.reason || 'Sem observação informada.' }}</p>
        </button>
      </div>
    </article>

    <ModalDialog
      compact
      :open="detailsLoading || !!selected || !!detailsError"
      title="DETALHES DA MOVIMENTAÇÃO"
      @close="closeDetails"
    >
      <p v-if="detailsLoading" class="feedback">Carregando...</p>
      <p v-else-if="detailsError" class="feedback feedback--error">{{ detailsError }}</p>

      <div v-else class="details-compact">
        <div class="details-row">
          <span class="details-k">SKU</span>
          <span class="details-v">{{ selected.productSku }}</span>
        </div>
        
        <div class="details-row">
          <span class="details-k">Produto</span>
          <span class="details-v"><strong>{{ selected.productName }}</strong></span>
        </div>
        <div class="details-row">
          <span class="details-k">Movimentação</span>
          <span :class="movement.type === 'Exit' ? 'pill pill--exit' : 'pill pill--entry'">
          <!-- <span class="details-v pill pill--entry"> -->
            {{ selected.type === 'Exit' ? 'Saída' : 'Entrada' }}
          </span>
        </div>
        <div class="details-row">
          <span class="details-k">Quantidade</span>
          <span class="details-v">{{ selected.quantity }} unidades</span>
        </div>
        <div class="details-row">
          <span class="details-k">Responsável</span>
          <span class="details-v">{{ selected.performedBy }}</span>
        </div>
        <div class="details-row">
          <span class="details-k">Data/hora</span>
          <span class="details-v">{{ formatDate(selected.occurredAtUtc) }}</span>
        </div>
        <div class="details-row">
          <span class="details-k">Motivo</span>
          <span class="details-v">{{ selected.reason || 'Sem observação informada.' }}</span>
        </div>
      </div>
    </ModalDialog>
  </AppShell>
</template>

<style scoped>
.details-compact {
  display: grid;
  gap: 0.9rem;
  font-size: 0.9rem;
}

.details-row {
  display: grid;
  grid-template-columns: 9.8rem 1fr;
  gap: 0.5rem 0.75rem;
  align-items: baseline;
}

.details-row--block {
  grid-template-columns: 1fr;
  gap: 0.25rem;
}

.details-row--block .details-k {
  margin-bottom: 0;
}

.details-k {
  font-size: 0.7rem;
  letter-spacing: 0.06rem;
  text-transform: uppercase;
  opacity: 0.72;
}

.details-v {
  line-height: 1.35;
  word-break: break-word;
}

@media (max-width: 480px) {
  .details-row {
    grid-template-columns: 2fr;
  }
}
</style>

