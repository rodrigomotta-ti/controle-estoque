<script setup>
import { computed, onMounted, ref } from 'vue'
import http from '../api/http'
import AppShell from '../components/AppShell.vue'
import ModalDialog from '../components/ModalDialog.vue'

const movements = ref([])
const products = ref([])
const loading = ref(false)
const selected = ref(null)
const detailsLoading = ref(false)
const detailsError = ref('')

const stockByProductId = computed(() => {
  return new Map(products.value.map((p) => [p.id, p.quantityInStock]))
})

async function loadMovements() {
  loading.value = true
  try {
    const [movementsResponse, productsResponse] = await Promise.all([http.get('/stockmovements'), http.get('/products')])
    movements.value = movementsResponse.data
    products.value = productsResponse.data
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
        <p class="eyebrow"><strong>Gestão de estoque</strong></p>
      </div>
      <span class="badge"><strong>{{ movements.length }}</strong> registros</span>
    </section>

    <article class="card">
      <div class="section-heading">
        <span class="badge">Histórico</span>
        <h3 class="font-size-l">MOVIMENTAÇÕES DE ENTRADAS E SAÍDAS</h3>
      </div>

      <div v-if="loading" class="empty-state">Carregando movimentações...</div>
      <div v-else-if="!movements.length" class="empty-state">Nenhuma movimentação registrada ainda.</div>

      <div v-else class="stack-list movements-list">
        <button
          v-for="movement in movements"
          :key="movement.id"
          class="list-card movement-item"
          type="button"
          @click="openDetails(movement)"
        >
          <div class="movement-item__top">
            <span class="movement-item__type" :class="movement.type === 'Exit' ? 'pill pill--exit' : 'pill pill--entry'">
              {{ movement.type === 'Exit' ? 'Saída' : 'Entrada' }}
            </span>
          </div>

          <div class="movement-item__row">
            <span class="movement-item__label">SKU</span>
            <span class="movement-item__value">{{ movement.productSku }}</span>
          </div>

          <div class="movement-item__row">
            <span class="movement-item__label">Produto</span>
            <span class="movement-item__value"><strong>{{ movement.productName }}</strong></span>
          </div>

          <div class="movement-item__row movement-item__row--last">
            <span class="movement-item__label">Quantidade</span>
            <span class="movement-item__value">{{ movement.quantity}} unidades</span>
          </div>
        </button>
      </div>
    </article>

    <ModalDialog
      compact
      :open="detailsLoading || !!selected || !!detailsError"
      title="DETALHES"
      @close="closeDetails"
    >
      <p v-if="detailsLoading" class="feedback">Carregando informações...</p>
      <p v-else-if="detailsError" class="feedback feedback--error">{{ detailsError }}</p>

      <div v-else class="details-compact">

        <div class="details-row">
          <span class="details-k">Movimentação</span>
          <span :class="selected.type === 'Exit' ? 'pill pill--exit movement-type' : 'pill pill--entry movement-type'">
            {{ selected.type === 'Exit' ? 'Saída' : 'Entrada' }}
          </span>
        </div>
        
        <div class="details-row">
          <span class="details-k">SKU</span>
          <span class="details-v">{{ selected.productSku }}</span>
        </div>
        
        <div class="details-row">
          <span class="details-k">Produto</span>
          <span class="details-v"><strong>{{ selected.productName }}</strong></span>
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
.movements-list {
  gap: 0.65rem;
}

.movement-item {
  cursor: pointer;
  padding: 0.75rem 0.9rem;
  gap: 0.5rem;
  transition:
    transform 140ms ease,
    box-shadow 140ms ease,
    border-color 140ms ease,
    background 140ms ease;
}

.movement-item:hover {
  transform: translateY(-1px);
  box-shadow: 0 10px 26px rgba(0, 0, 0, 0.12);
  border-color: rgba(233, 122, 53, 0.38);
}

.movement-item__top {
  display: flex;
  justify-content: flex-end;
}

.movement-item__top span {
  padding: 0.16rem 0.8rem;
  font-size: 0.7rem;
}

.movement-item__row {
  display: grid;
  grid-template-columns: 6.5rem 1fr;
  gap: 0.75rem;
  align-items: baseline;
}

.movement-item__row--last {
  padding-top: 0.1rem;
}

.movement-item__label {
  font-size: 0.7rem;
  letter-spacing: 0.06rem;
  text-transform: uppercase;
  opacity: 0.72;
}

.movement-item__value {
  line-height: 1.2;
  word-break: break-word;
}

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

.details-row span.movement-type {
  padding: 0.16rem 0.8rem;
  font-size: 0.7rem;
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

