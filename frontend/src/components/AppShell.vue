<script setup>
import { computed, ref, watch } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { useUiStore } from '../stores/ui'

const router = useRouter()
const route = useRoute()
const auth = useAuthStore()
const ui = useUiStore()
const navOpen = ref(false)

const menu = computed(() => [
  {
    label: 'Painel',
    items: [{ label: 'Início', to: '/inicio' }],
  },
  {
    label: 'Produtos',
    items: [
      { label: 'Cadastrar', to: '/cadastro-produtos', description: 'Criar e editar produtos' },
      { label: 'Listar Produtos', to: '/gestao-estoque/produtos', description: 'Listagem dos produtos cadastrados' }
    ],
    
  },
  {
    label: 'Gestão de Estoque',
    items: [
      
      { label: 'Listar Movimentações', to: '/gestao-estoque/movimentacoes', description: 'Histórico e detalhes' },
      { label: 'Cadastrar Movimentações', to: '/gestao-estoque/movimentacoes/nova', description: 'Entrada e saída de produtos' },
    ],
  },
])

watch(
  () => route.path,
  () => {
    navOpen.value = false
  }
)

function logout() {
  auth.logout()
  router.push('/login')
}
</script>

<template>
  <div class="app-frame">
    <div class="shell">
      <div v-if="navOpen" class="shell__overlay" @click="navOpen = false" />

      <aside class="shell__sidebar" :class="{ 'shell__sidebar--open': navOpen }">
        <div class="shell__brand">
          <p class="eyebrow principal-title">Gestão de estoque</p>
          <button class="icon-button shell__close" type="button" aria-label="Fechar menu" @click="navOpen = false">
            <span aria-hidden="true">×</span>
          </button>
        </div>

        <nav class="nav-list">
          <section v-for="section in menu" :key="section.label" class="nav-section">
            <p class="nav-section__label">{{ section.label }}</p>
            <RouterLink
              v-for="item in section.items"
              :key="item.to"
              :to="item.to"
              class="nav-item"
              :class="{ 'nav-item--active': route.path === item.to }"
            >
              <strong>{{ item.label }}</strong>
              <span>{{ item.description }}</span>
            </RouterLink>
          </section>
        </nav>

        <div class="profile-card">
          <div class="profile-card__header">
            <p class="profile-card__name">{{ auth.user?.fullName }}</p>
            <small class="profile-card__email">{{ auth.user?.email }}</small>
          </div>

          <div class="profile-card__actions">
            <button class="button button--ghost profile-card__action" type="button" @click="ui.toggleTheme">
              <span>Tema</span>
              <small>{{ ui.theme === 'dark' ? 'Escuro' : 'Claro' }}</small>
            </button>
            <button class="button button--ghost profile-card__action" type="button" @click="logout">
              <small>Logout</small>
            </button>
          </div>
        </div>
      </aside>

      <main class="shell__content">
        <header class="shell__topbar">
          <button class="icon-button shell__hamburger" type="button" aria-label="Abrir menu" @click="navOpen = true">
            <svg viewBox="0 0 24 24" width="18" height="18" aria-hidden="true">
              <path
                fill="currentColor"
                d="M3 6h18v2H3V6Zm0 5h18v2H3v-2Zm0 5h18v2H3v-2Z"
              />
            </svg>
          </button>
        </header>

        <slot />
      </main>
    </div>
  </div>
</template>

<style scoped>
.app-frame {
  max-width: 1300px;
  margin: 0 auto;
}

.shell__brand {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 0.75rem;
}

.shell__topbar {
  display: none;
  align-items: center;
  justify-content: flex-start;
  gap: 0.75rem;
  margin-bottom: 1rem;
}

.shell__hamburger {
  display: none;
}

.shell__close {
  display: none;
}

.shell__overlay {
  display: none;
}

.nav-section {
  display: grid;
  gap: 0.6rem;
}

.nav-section__label {
  margin: 0.6rem 0 0;
  font-size: 0.78rem;
  letter-spacing: 0.08rem;
  text-transform: uppercase;
  opacity: 0.72;
}

@media (max-width: 980px) {
  .shell__topbar {
    display: flex;
  }

  .shell__hamburger {
    display: grid;
  }

  .shell__close {
    display: grid;
  }

  .shell__overlay {
    display: block;
    position: fixed;
    inset: 0;
    background: rgba(0, 0, 0, 0.38);
    z-index: 40;
  }
}
</style>
