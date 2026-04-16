<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import http from '../api/http'
import AppShell from '../components/AppShell.vue'

const router = useRouter()
const products = ref([])
const loading = ref(false)

async function loadProducts() {
  loading.value = true
  try {
    const { data } = await http.get('/products')
    products.value = data
  } finally {
    loading.value = false
  }
}

onMounted(loadProducts)

function goToEdit(productId) {
  router.push({ path: '/cadastro-produtos', query: { edit: productId } })
}
</script>

<template>
  <AppShell>
    <section class="page-header">
      <div>
        <p class="eyebrow">Produtos</p>
      </div>
      <span class="badge">{{ products.length }} itens</span>
    </section>

    <article class="card">
      <div class="section-heading">
        <h3 class="font-size-l">LISTA DE PRODUTOS</h3>
      </div>

      <div v-if="loading" class="empty-state">Carregando produtos...</div>
      <div v-else-if="!products.length" class="empty-state">Nenhum produto cadastrado ainda.</div>

      <div v-else class="stack-list">
        <article v-for="product in products" :key="product.id" class="list-card list-card--static list-card--compact list-item">
          <div class="list-item__body">
            
            <div class="list-card__meta list-item__meta">
              <span class="list-item__sku"><span class="list-item__label">SKU</span> {{ product.sku }}</span>
              <span><span class="list-item__label">Status</span> <strong class="item__label">{{ product.isActive ? 'Ativo' : 'Inativo' }}</strong></span>
            </div>
            
            <div class="list-item__title">
              <strong class="list-item__name">{{ product.name }}</strong>
            </div>

            <div class="list-card__meta list-item__meta">
            <span><span class="list-item__label">Quantidade</span> {{ product.quantityInStock }} Unidades</span>
            </div>

            <p v-if="product.description" class="list-item__desc">
              <span class="list-item__label">Descrição</span> {{ product.description }}
            </p>
          </div>

          <button class="icon-button" type="button" aria-label="Editar produto" @click="goToEdit(product.id)">
            <svg viewBox="0 0 24 24" width="18" height="18" aria-hidden="true">
              <path
                fill="currentColor"
                d="M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25Zm2.92 2.83H5v-.92l8.06-8.06.92.92L5.92 20.08ZM20.71 7.04a1 1 0 0 0 0-1.41l-2.34-2.34a1 1 0 0 0-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83Z"
              />
            </svg>
          </button>
        </article>
      </div>
    </article>
  </AppShell>
</template>