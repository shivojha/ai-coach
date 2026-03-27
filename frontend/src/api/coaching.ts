import { api } from './client'

export interface CoachingFeedback {
  communicationScore: number
  confidenceScore: number
  contentScore: number
  fillerWords: Record<string, number>
  starAssessment: string
  suggestions: string[]
  comparisonToPrevious?: string
}

export const requestCoaching = (sessionId: string) =>
  api.post<{ statusUrl: string }>(`/coaching/${sessionId}`).then((r) => r.data)

export const getFeedback = (sessionId: string) =>
  api.get<CoachingFeedback | null>(`/coaching/${sessionId}`).then((r) => r.data)
