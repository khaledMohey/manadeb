import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react'
import { getData, getToken, postData, setToken } from './api'
import type { AuthUser } from '../types'

type AuthContextValue = {
  user: AuthUser | null
  loading: boolean
  login: (username: string, password: string) => Promise<void>
  logout: () => Promise<void>
  isAdmin: boolean
  isRep: boolean
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const token = getToken()
    if (!token) {
      setLoading(false)
      return
    }
    getData<AuthUser>('/auth/me')
      .then(setUser)
      .catch(() => { setToken(null); setUser(null) })
      .finally(() => setLoading(false))
  }, [])

  const value = useMemo<AuthContextValue>(() => ({
    user,
    loading,
    isAdmin: user?.role === 'Admin',
    isRep: user?.role === 'Representative',
    async login(username, password) {
      const res = await postData<AuthUser>('/auth/login', { username, password })
      setToken(res.token)
      setUser(res)
    },
    async logout() {
      try { await postData('/auth/logout') } catch { /* ignore */ }
      setToken(null)
      setUser(null)
    },
  }), [user, loading])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
