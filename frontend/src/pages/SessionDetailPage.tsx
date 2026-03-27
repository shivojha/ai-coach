import { useParams, Link } from 'react-router-dom'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { getSession } from '../api/sessions'
import { requestCoaching, getFeedback } from '../api/coaching'

const SCORE_COLOR = (n: number) =>
  n >= 8 ? 'text-green-600' : n >= 5 ? 'text-yellow-600' : 'text-red-600'

export default function SessionDetailPage() {
  const { id } = useParams<{ id: string }>()
  const qc = useQueryClient()

  const { data: session, isLoading } = useQuery({
    queryKey: ['session', id],
    queryFn: () => getSession(id!),
    refetchInterval: (q) => (q.state.data?.status === 'Ready' ? false : 8_000),
  })

  const { data: feedback } = useQuery({
    queryKey: ['feedback', id],
    queryFn: () => getFeedback(id!),
    enabled: session?.coachingStatus === 'Ready',
  })

  const coachMut = useMutation({
    mutationFn: () => requestCoaching(id!),
    onSuccess: () => qc.invalidateQueries({ queryKey: ['session', id] }),
  })

  if (isLoading) return <div className="p-8 text-gray-400 text-sm">Loading…</div>
  if (!session) return <div className="p-8 text-red-500 text-sm">Session not found</div>

  return (
    <div className="min-h-screen bg-gray-50">
      <header className="bg-white border-b px-6 py-4 flex items-center gap-3">
        <Link to="/sessions" className="text-gray-500 hover:text-gray-800 text-sm">← Sessions</Link>
        <h1 className="text-lg font-semibold text-gray-900 truncate">{session.title || 'Untitled session'}</h1>
      </header>

      <main className="max-w-3xl mx-auto px-6 py-8 space-y-6">
        {/* Status card */}
        <div className="bg-white rounded-xl border px-5 py-4 flex items-center justify-between">
          <div className="space-y-1">
            <p className="text-sm text-gray-500">Ingestion: <span className="font-medium text-gray-800">{session.status}</span></p>
            <p className="text-sm text-gray-500">Coaching: <span className="font-medium text-gray-800">{session.coachingStatus}</span></p>
            {session.role && <p className="text-sm text-gray-500">Role: <span className="font-medium">{session.role}</span></p>}
            {session.company && <p className="text-sm text-gray-500">Company: <span className="font-medium">{session.company}</span></p>}
          </div>
          {session.status === 'Ready' && session.coachingStatus === 'NotStarted' && (
            <button
              onClick={() => coachMut.mutate()}
              disabled={coachMut.isPending}
              className="bg-indigo-600 text-white text-sm font-medium px-4 py-2 rounded-lg hover:bg-indigo-700 disabled:opacity-50"
            >
              {coachMut.isPending ? 'Requesting…' : 'Get coaching'}
            </button>
          )}
          {session.coachingStatus === 'Processing' && (
            <p className="text-sm text-indigo-600 animate-pulse">Coaching in progress…</p>
          )}
        </div>

        {/* Feedback */}
        {feedback && (
          <>
            {/* Scores */}
            <div className="bg-white rounded-xl border px-5 py-4">
              <h2 className="font-semibold text-gray-900 mb-4">Scores</h2>
              <div className="grid grid-cols-3 gap-4 text-center">
                {[
                  ['Communication', feedback.communicationScore],
                  ['Confidence', feedback.confidenceScore],
                  ['Content', feedback.contentScore],
                ].map(([label, score]) => (
                  <div key={label as string}>
                    <p className={`text-3xl font-bold ${SCORE_COLOR(score as number)}`}>{score}/10</p>
                    <p className="text-xs text-gray-500 mt-1">{label}</p>
                  </div>
                ))}
              </div>
            </div>

            {/* STAR assessment */}
            <div className="bg-white rounded-xl border px-5 py-4">
              <h2 className="font-semibold text-gray-900 mb-2">STAR Assessment</h2>
              <p className="text-sm text-gray-700 leading-relaxed">{feedback.starAssessment}</p>
            </div>

            {/* Suggestions */}
            <div className="bg-white rounded-xl border px-5 py-4">
              <h2 className="font-semibold text-gray-900 mb-3">Suggestions</h2>
              <ul className="space-y-2">
                {feedback.suggestions.map((s, i) => (
                  <li key={i} className="flex gap-2 text-sm text-gray-700">
                    <span className="text-indigo-500 font-bold shrink-0">{i + 1}.</span>
                    {s}
                  </li>
                ))}
              </ul>
            </div>

            {/* Filler words */}
            {Object.keys(feedback.fillerWords).length > 0 && (
              <div className="bg-white rounded-xl border px-5 py-4">
                <h2 className="font-semibold text-gray-900 mb-3">Filler Words</h2>
                <div className="flex flex-wrap gap-2">
                  {Object.entries(feedback.fillerWords).map(([word, count]) => (
                    <span key={word} className="bg-yellow-50 border border-yellow-200 text-yellow-800 text-xs px-2 py-1 rounded-full">
                      "{word}" × {count}
                    </span>
                  ))}
                </div>
              </div>
            )}

            {/* Comparison */}
            {feedback.comparisonToPrevious && (
              <div className="bg-white rounded-xl border px-5 py-4">
                <h2 className="font-semibold text-gray-900 mb-2">Compared to Previous Sessions</h2>
                <p className="text-sm text-gray-700 leading-relaxed">{feedback.comparisonToPrevious}</p>
              </div>
            )}
          </>
        )}
      </main>
    </div>
  )
}
