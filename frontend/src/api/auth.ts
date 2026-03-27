import { api } from './client'

export const login = (email: string, password: string) =>
  api.post<{ token: string; email: string; name: string }>('/auth/login', { email, password }).then((r) => r.data)

export const register = (name: string, email: string, password: string) =>
  api.post<{ id: string; email: string; name: string }>('/auth/register', { name, email, password }).then((r) => r.data)
