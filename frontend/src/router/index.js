import { createRouter, createWebHistory } from 'vue-router'
import LoginView from '../views/LoginView.vue'
import RegisterView from '../views/RegisterView.vue'
import HomeView from '../views/HomeView.vue'
import ProductsView from '../views/ProductsView.vue'
import StockProductsListView from '../views/StockProductsListView.vue'
import StockMovementsListView from '../views/StockMovementsListView.vue'
import StockMovementsCreateView from '../views/StockMovementsCreateView.vue'
import { useAuthStore } from '../stores/auth'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', redirect: '/inicio' },
    { path: '/login', component: LoginView, meta: { public: true } },
    { path: '/register', component: RegisterView, meta: { public: true } },
    { path: '/inicio', component: HomeView },
    { path: '/cadastro-produtos', component: ProductsView },
    { path: '/gestao-estoque/produtos', component: StockProductsListView },
    { path: '/gestao-estoque/movimentacoes', component: StockMovementsListView },
    { path: '/gestao-estoque/movimentacoes/nova', component: StockMovementsCreateView },
  ],
})

router.beforeEach((to) => {
  const auth = useAuthStore()

  if (!to.meta.public && !auth.isAuthenticated) {
    return '/login'
  }

  if (to.meta.public && auth.isAuthenticated) {
    return '/inicio'
  }

  return true
})

export default router
