import axios from 'axios'

// Every API call goes through this one axios instance.
// "/api" is proxied to the .NET API by vite.config.ts.
export const api = axios.create({
  baseURL: '/api',
  headers: { 'Content-Type': 'application/json' },
})
