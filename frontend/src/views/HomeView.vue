<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AppShell from '../components/AppShell.vue'
import { useAuthStore } from '../stores/auth'

const router = useRouter()
const auth = useAuthStore()

const phrases = [
  'Deus é o nosso refúgio e fortaleza.',
  'A fé sustenta, a esperança renova.',
  'Com Deus, cada dia é uma nova oportunidade.',
  'Onde há oração, há direção.',
  'A paz de Deus excede todo entendimento.',
  'Confie em Deus: um passo de cada vez.',
  'A gratidão transforma o coração.',
  'Que a luz de Deus guie suas decisões.',
]

const index = ref(0)
const phrase = computed(() => phrases[index.value % phrases.length])

function nextPhrase() {
  index.value = Math.floor(Math.random() * phrases.length)
}

function go(path) {
  router.push(path)
}

onMounted(() => {
  nextPhrase()
})
</script>

<template>
  <AppShell>
    <section class="page-header">
      <div>
        <p class="eyebrow">Início</p>
        <h2>Olá, {{ auth.user?.fullName }}</h2>
      </div>
    </section>

    <section class="home-grid">
      <article class="card home-quote">
        <div class="section-heading">
          <span class="badge">Mensagem do dia</span>
          <h3>Uma pausa para fortalecer a fé</h3>
        </div>

        <p class="quote">“{{ phrase }}”</p>

        <div class="action-row">
          <button class="button button--ghost" type="button" @click="nextPhrase">Nova frase</button>
        </div>
      </article>

      <div class="home-actions">
        <button class="card card-button" type="button" @click="go('/cadastro-produtos')">
          <div class="card-button__icon" aria-hidden="true">+</div>
          <div class="card-button__body">
            <strong>Cadastrar Produtos</strong>
          </div>
        </button>

        <button class="card card-button" type="button" @click="go('/gestao-estoque/movimentacoes')">
          <div class="card-button__icon" aria-hidden="true">≡</div>
          <div class="card-button__body">
            <strong>Acessar Estoque</strong>
          </div>
        </button>
      </div>
    </section>
  </AppShell>
</template>

<style scoped>
.home-grid {
  display: grid;
  grid-template-columns: 1.25fr 0.75fr;
  gap: 1.25rem;
}

.quote {
  font-size: 1.15rem;
  line-height: 1.65;
  margin: 0.75rem 0 1.25rem;
  color: var(--fg);
}

.home-actions {
  display: grid;
  gap: 1.25rem;
}

.card-button {
  text-align: left;
  cursor: pointer;
  display: grid;
  grid-template-columns: 46px 1fr;
  align-items: center;
  gap: 1rem;
  transition: transform 140ms ease, box-shadow 140ms ease, border-color 140ms ease;
}

.card-button:hover {
  transform: translateY(-1px);
  box-shadow: 0 10px 26px rgba(0, 0, 0, 0.12);
  border-color: rgba(233, 122, 53, 0.38);
}

.card-button__icon {
  width: 46px;
  height: 46px;
  display: grid;
  place-items: center;
  border-radius: 14px;
  background: rgba(233, 122, 53, 0.14);
  color: rgba(233, 122, 53, 0.95);
  font-weight: 800;
  font-size: 1.2rem;
}

.card-button__body {
  display: grid;
  gap: 0.25rem;
}

.card-button__body span {
  opacity: 0.8;
}

@media (max-width: 980px) {
  .home-grid {
    grid-template-columns: 1fr;
  }
}
</style>

