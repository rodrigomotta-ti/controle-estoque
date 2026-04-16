import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import http from '../api/http'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem('stockmanager.token') || '')
  const user = ref(JSON.parse(localStorage.getItem('stockmanager.user') || 'null'))

  const isAuthenticated = computed(() => Boolean(token.value))

  function persistSession(payload) {
    token.value = payload.token
    user.value = payload.user
    localStorage.setItem('stockmanager.token', payload.token)
    localStorage.setItem('stockmanager.user', JSON.stringify(payload.user))
  }

  async function login(credentials) {
    const { data } = await http.post('/auth/login', credentials)
    persistSession(data)
    return data
  }

  async function register(payload) {
    const { data } = await http.post('/auth/register', payload)
    persistSession(data)
    return data
  }

  function logout() {
    token.value = ''
    user.value = null
    localStorage.removeItem('stockmanager.token')
    localStorage.removeItem('stockmanager.user')
  }

  return {
    token,
    user,
    isAuthenticated,
    login,
    register,
    logout,
  }
})
