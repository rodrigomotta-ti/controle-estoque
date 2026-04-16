import axios from 'axios'

const http = axios.create({
  baseURL: import.meta.env.VITE_API_URL || 'https://localhost:44363/api',
})

http.interceptors.request.use((config) => {
  const token = localStorage.getItem('stockmanager.token')

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }

  return config
})

export default http
