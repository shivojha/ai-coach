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

export const createSession = (form: FormData) =>
  api.post<{ sessionId: string; statusUrl: string }>('/sessions', form).then((r) => r.data)

export const deleteSession = (id: string) =>
  api.delete(`/sessions/${id}`)

export const getSessionStatus = (id: string) =>
  api.get<{ status: string; coachingStatus: string }>(`/sessions/${id}/status`).then((r) => r.data)
