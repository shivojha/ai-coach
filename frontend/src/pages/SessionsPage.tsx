import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { Link } from 'react-router-dom'
import { getSessions, createSession, deleteSession } from '../api/sessions'
import { useAuth } from '../context/AuthContext'

const STATUS_BADGE: Record<string, string> = {
  Pending: 'bg-yellow-100 text-yellow-700',
  Processing: 'bg-blue-100 text-blue-700',
  Ready: 'bg-green-100 text-green-700',
  Failed: 'bg-red-100 text-red-700',
}

export default function SessionsPage() {
  const { user, signOut } = useAuth()
  const qc = useQueryClient()
  const [uploading, setUploading] = useState(false)
  const [uploadError, setUploadError] = useState('')

  const { data: sessions = [], isLoading } = useQuery({
    queryKey: ['sessions'],
    queryFn: getSessions,
    refetchInterval: 10_000,
  })

  const deleteMut = useMutation({
    mutationFn: deleteSession,
    onSuccess: () => qc.invalidateQueries({ queryKey: ['sessions'] }),
  })

  const handleUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0]
    if (!file) return
    setUploadError('')
    setUploading(true)
    try {
      const form = new FormData()
      form.append('audio', file)
      await createSession(form)
      qc.invalidateQueries({ queryKey: ['sessions'] })
    } catch (err: any) {
      setUploadError(err.response?.data?.detail ?? 'Upload failed')
    } finally {
      setUploading(false)
      e.target.value = ''
    }
  }

  return (
    <div className="min-h-screen bg-gray-50">
      <header className="bg-white border-b px-6 py-4 flex items-center justify-between">
        <h1 className="text-lg font-semibold text-gray-900">AI Coach</h1>
        <div className="flex items-center gap-4">
          <span className="text-sm text-gray-600">{user?.name}</span>
          <button onClick={signOut} className="text-sm text-gray-500 hover:text-gray-800">Sign out</button>
        </div>
      </header>

      <main className="max-w-3xl mx-auto px-6 py-8">
        <div className="flex items-center justify-between mb-6">
          <h2 className="text-xl font-bold text-gray-900">Sessions</h2>
          <label className="cursor-pointer bg-indigo-600 text-white text-sm font-medium px-4 py-2 rounded-lg hover:bg-indigo-700">
            {uploading ? 'Uploading…' : '+ Upload recording'}
            <input type="file" accept="audio/*,video/mp4,video/webm" className="hidden" onChange={handleUpload} disabled={uploading} />
          </label>
        </div>

        {uploadError && <p className="text-red-500 text-sm mb-4">{uploadError}</p>}

        {isLoading ? (
          <p className="text-gray-500 text-sm">Loading…</p>
        ) : sessions.length === 0 ? (
          <div className="text-center py-20 text-gray-400">
            <p className="text-4xl mb-3">🎙️</p>
            <p className="text-sm">Upload your first interview recording to get started.</p>
          </div>
        ) : (
          <ul className="space-y-3">
            {sessions.map((s) => (
              <li key={s.id} className="bg-white rounded-xl border px-5 py-4 flex items-center justify-between hover:shadow-sm transition">
                <Link to={`/sessions/${s.id}`} className="flex-1 min-w-0">
                  <p className="font-medium text-gray-900 truncate">{s.title || 'Untitled session'}</p>
                  <p className="text-xs text-gray-500 mt-0.5">{new Date(s.createdAt).toLocaleString()}</p>
                </Link>
                <div className="flex items-center gap-3 ml-4">
                  <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${STATUS_BADGE[s.status] ?? 'bg-gray-100 text-gray-600'}`}>
                    {s.status}
                  </span>
                  <button
                    onClick={() => deleteMut.mutate(s.id)}
                    className="text-gray-400 hover:text-red-500 text-sm"
                    title="Delete"
                  >✕</button>
                </div>
              </li>
            ))}
          </ul>
        )}
      </main>
    </div>
  )
}
