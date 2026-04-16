<script setup>
import { onMounted, reactive, ref } from 'vue'
import http from '../api/http'
import AppShell from '../components/AppShell.vue'

const products = ref([])
const loading = ref(false)
const saving = ref(false)
const feedback = ref('')

const form = reactive({
  productId: '',
  type: '',
  quantity: '1',
  reason: '',
})

function resetForm() {
  form.productId = ''
  form.type = ''
  form.quantity = '1'
  form.reason = ''
}

async function loadProducts() {
  loading.value = true
  try {
    const { data } = await http.get('/products')
    products.value = data
  } finally {
    loading.value = false
  }
}

async function submit() {
  try {
    saving.value = true
    feedback.value = ''

    await http.post('/stockmovements', {
      ...form,
      quantity: Number(form.quantity),
    })

    form.quantity = 1
    form.reason = ''
    feedback.value = 'Movimentação registrada com sucesso.'
  } catch (error) {
    feedback.value = error.response?.data?.message || 'Não foi possível registrar a movimentação.'
  } finally {
    saving.value = false
  }
}

onMounted(loadProducts)
</script>

<template>
  <AppShell>
    <section class="page-header">
      <div>
        <p class="eyebrow"><strong>Gestão de estoque</strong></p>
      </div>
    </section>

    <article class="card">
      <div class="section-heading">
        <span class="badge">Cadastro</span>
        <h3 class="font-size-l">REGISTRAR MOVIMENTAÇÕES DE ENTRADA OU SAÍDA</h3>
      </div>

      <form class="form-grid" @submit.prevent="submit">
        <label>
          <span>Produto</span>
          <select v-model="form.productId" required :disabled="loading">
            <option disabled value="">
              {{ loading ? 'Carregando produtos...' : 'Selecione um produto' }}
            </option>
            <option v-for="product in products" :key="product.id" :value="product.id" :disabled="!product.isActive">
              {{ product.sku }} • {{ product.name }} {{ product.isActive ? '' : '(inativo)' }}
            </option>
          </select>
        </label>

        <label>
          <span>Tipo</span>
          <select v-model="form.type" required :disabled="loading">
            <option disabled value="">
              {{ loading ? 'Carregando tipos de movimentação...' : 'Selecione um tipo' }}
            </option>
            <option value="Entry">Entrada</option>
            <option value="Exit">Saída</option>
          </select>
        </label>

        <label>
          <span>Quantidade</span>
          <input v-model="form.quantity" type="number" min="1" required />
        </label>

        <label class="form-grid__full">
          <span>Motivo</span>
          <textarea v-model="form.reason" rows="4" placeholder="Ex: Compra, Venda, Ajuste, Devolução" />
        </label>

        <p v-if="feedback" class="feedback">{{ feedback }}</p>

        <div class="action-row">
          <button class="button" type="submit" :disabled="saving || loading">
            {{ saving ? 'Registrando Movimentação...' : 'Salvar' }}
          </button>
          <button class="button button--ghost" type="button" :disabled="loading" @click="resetForm">Limpar</button>
        </div>
      </form>
    </article>
  </AppShell>
</template>

