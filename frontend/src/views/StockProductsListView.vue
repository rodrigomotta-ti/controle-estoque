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
        <p class="eyebrow"><strong>Produtos</strong></p>
      </div>
      <span class="badge"><strong>{{ products.length }}</strong> itens</span>
    </section>

    <article class="card">
      <div class="section-heading">
        <h3 class="font-size-l">LISTA DE PRODUTOS</h3>
      </div>

      <div v-if="loading" class="empty-state">Carregando produtos...</div>
      <div v-else-if="!products.length" class="empty-state">Nenhum produto cadastrado ainda.</div>

      <div v-else class="stack-list products-list">
        <article v-for="product in products" :key="product.id" class="list-card list-card--static product-item">
          <div class="product-item__main">
            
            <div class="product-item__top">
              <span
                class="product-item__status"
                :class="product.isActive ? 'pill pill--entry' : 'pill pill--exit'"
              >
                {{ product.isActive ? 'Ativo' : 'Inativo' }}
              </span>
              
            </div>

            <div class="product-item__row">
              <span class="product-item__label">SKU</span>
              <span class="product-item__value">{{ product.sku }}</span>
            </div>

            <div class="product-item__row">
              <span class="product-item__label">Produto</span>
              <span class="product-item__value"><strong>{{ product.name }}</strong></span>
            </div>

            <div class="product-item__row product-item__row--last">
              <span class="product-item__label">Em estoque</span>
              <span class="product-item__value">{{ product.quantityInStock }} unidades</span>
            </div>

            <div class="product-item__row product-item__row--last">
              <span class="product-item__label">Descrição</span>
              <span class="product-item__value">{{ product.description }}</span>
            </div>

            <div class="button-edit">
              <button class="product-item__edit" type="button" aria-label="Editar produto" @click="goToEdit(product.id)">
                <svg viewBox="0 0 24 24" width="16" height="16" aria-hidden="true">
                  <path
                    fill="currentColor"
                    d="M3 17.25V21h3.75L17.81 9.94l-3.75-3.75L3 17.25Zm2.92 2.83H5v-.92l8.06-8.06.92.92L5.92 20.08ZM20.71 7.04a1 1 0 0 0 0-1.41l-2.34-2.34a1 1 0 0 0-1.41 0l-1.83 1.83 3.75 3.75 1.83-1.83Z"
                  />
                </svg>
                Editar
              </button>
            </div>

          </div>
        </article>
      </div>
    </article>
  </AppShell>
</template>

<style scoped>
.products-list {
  gap: 0.65rem;
}

.product-item {
  padding: 0.75rem 0.9rem;
}

.product-item__main {
  min-width: 0;
  display: grid;
  gap: 0.5rem;
}

.product-item__top {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  width: 100%;
  margin: -1.4rem -1.8rem -0.5rem;
  padding: 0.65rem 0.9rem 0;
  box-sizing: border-box;
}

.product-item__status {
  flex-shrink: 0;
  align-self: flex-start;
  border-radius: 6px 0px 6px 0px;
}

.product-item__edit {
  display: inline-flex;
  align-items: center;
  gap: 0.45rem;
  margin: 0;
  padding: 0.4rem 0.75rem;
  border: 1px solid var(--stroke);
  border-radius: 12px;
  background: var(--card-strong);
  color: var(--fg);
  font: inherit;
  font-size: 0.85rem;
  font-weight: 600;
  cursor: pointer;
  flex-shrink: 0;
  align-self: flex-start;
}


.product-item__row {
  display: grid;
  grid-template-columns: 7.5rem 1fr;
  gap: 0.75rem;
  align-items: baseline;
}

.product-item__row--last {
  padding-top: 0.1rem;
}

.product-item__label {
  font-size: 0.7rem;
  letter-spacing: 0.06rem;
  text-transform: uppercase;
  opacity: 0.72;
}

.product-item__value {
  line-height: 1.2;
  word-break: break-word;
}

.product-item__desc {
  margin: 0.15rem 0 0;
  display: grid;
  gap: 0.25rem;
}

@media (max-width: 480px) {
  .product-item__row {
    grid-template-columns: 1fr;
  }
}
</style>