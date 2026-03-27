import { api } from './client'

export interface Session {
  id: string
  title: string
  status: string
  coachingStatus: string
  createdAt: string
  role?: string
  company?: string
}

export interface SessionDetail extends Session {
  transcriptSnippet?: string
}

export const getSessions = () =>
  api.get<Session[]>('/sessions').then((r) => r.data)

export const getSession = (id: string) =>
  api.get<SessionDetail>(`/sessions/${id}`).then((r) => r.data)

export const createSession = (file: File, role?: string, company?: string) => {
  const form = new FormData()
  form.append('audioFile', file)
  if (role) form.append('role', role)
  if (company) form.append('company', company)
  return api.post<{ sessionId: string; status: string }>('/sessions', form).then((r) => r.data)
}

export const deleteSession = (id: string) =>
  api.delete(`/sessions/${id}`)

export const getSessionStatus = (id: string) =>
  api.get<{ status: string; coachingStatus: string }>(`/sessions/${id}/status`).then((r) => r.data)
