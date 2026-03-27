import { createContext, useContext, useState, type ReactNode } from 'react'

interface AuthUser { token: string; email: string; name: string }

interface AuthContextValue {
  user: AuthUser | null
  signIn: (u: AuthUser) => void
  signOut: () => void
}

const AuthContext = createContext<AuthContextValue>(null!)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(() => {
    const token = localStorage.getItem('token')
    const name = localStorage.getItem('name')
    const email = localStorage.getItem('email')
    return token && name && email ? { token, name, email } : null
  })

  const signIn = (u: AuthUser) => {
    localStorage.setItem('token', u.token)
    localStorage.setItem('name', u.name)
    localStorage.setItem('email', u.email)
    setUser(u)
  }

  const signOut = () => {
    localStorage.clear()
    setUser(null)
  }

  return <AuthContext.Provider value={{ user, signIn, signOut }}>{children}</AuthContext.Provider>
}

export const useAuth = () => useContext(AuthContext)
