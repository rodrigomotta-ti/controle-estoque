<script setup>
import { onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import http from '../api/http'
import AppShell from '../components/AppShell.vue'

const route = useRoute()
const router = useRouter()
const products = ref([])
const loading = ref(false)
const saving = ref(false)
const feedback = ref('')
const editingId = ref('')

const form = reactive({
  name: '',
  sku: '',
  description: '',
  unitPrice: 0,
  isActive: true,
})

function handleClick() {
  if (editingId.value) {
    backForm()
  } else {
    resetForm()
  }
}

function resetForm() {
  editingId.value = ''
  form.name = ''
  form.sku = ''
  form.description = ''
  form.unitPrice = 0
  form.isActive = true
}

function backForm() {
  router.back();
}

async function loadProducts() {
  loading.value = true
  try {
    const { data } = await http.get('/products')
    products.value = data

    const editId = route.query.edit
    if (typeof editId === 'string' && editId) {
      const match = products.value.find((p) => p.id === editId)
      if (match) {
        editProduct(match)
      } else {
        feedback.value = 'Produto não encontrado para edição.'
        resetForm()
      }
    }
  } finally {
    loading.value = false
  }
}

function editProduct(product) {
  editingId.value = product.id
  form.name = product.name
  form.sku = product.sku
  form.description = product.description || ''
  form.unitPrice = product.unitPrice
  form.isActive = product.isActive
  feedback.value = ''
}

async function submit() {
  try {
    saving.value = true
    feedback.value = ''

    const payload = {
      ...form,
      unitPrice: Number(form.unitPrice),
    }

    if (editingId.value) {
      await http.put(`/products/${editingId.value}`, payload)
      feedback.value = 'Produto atualizado com sucesso.'
      resetForm()
      await router.push('/gestao-estoque/produtos')
      return
    } else {
      await http.post('/products', payload)
      feedback.value = 'Produto cadastrado com sucesso.'
    }

    resetForm()
    await loadProducts()
  } catch (error) {
    feedback.value = error.response?.data?.message || 'Não foi possível salvar o produto.'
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
        <p class="eyebrow"><strong>Produtos</strong></p>
      </div>
    </section>

    <article class="card">
      <div class="section-heading">
        <span class="badge">{{ editingId ? 'Edição' : 'Cadastro' }}</span>
        <h3 class="font-size-l">{{ editingId ? 'ATUALIZAR PRODUTO' : 'NOVO PRODUTO' }}</h3>
      </div>

      <form class="form-grid" @submit.prevent="submit">
        <label>
          <span>Nome</span>
          <input v-model="form.name" type="text" placeholder="Ex: Mouse Gamer" required :disabled="loading" />
        </label>

        <label>
          <span>SKU</span>
          <input v-model="form.sku" type="text" placeholder="PRD-001" required :disabled="loading" />
        </label>

        <label class="form-grid__full">
          <span>Descrição</span>
          <textarea v-model="form.description" rows="4" placeholder="Detalhes do produto" :disabled="loading" />
        </label>

        <label>
          <span>Preço unitário</span>
          <input v-model="form.unitPrice" type="number" min="0" step="0.01" required :disabled="loading" />
        </label>

        <label class="checkbox-field">
          <input v-model="form.isActive" type="checkbox" :disabled="loading" />
          <span>Produto ativo para movimentação</span>
        </label>

        <p v-if="feedback" class="feedback">{{ feedback }}</p>

        <div class="action-row">
          <button class="button" type="submit" :disabled="saving || loading">
            {{ saving ? 'Salvando...' : editingId ? 'Atualizar' : 'Cadastrar' }}
          </button>
          <button class="button button--ghost" type="button" :disabled="loading" @click="handleClick">{{editingId ? 'Cancelar' : 'Limpar'}}</button>
        </div>
      </form>
    </article>
  </AppShell>
</template>