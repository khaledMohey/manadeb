import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react'
import { getData, getToken, postData, setToken } from './api'
import type { AuthUser } from '../types'

type AuthContextValue = {
  user: AuthUser | null
  loading: boolean
  error: string | null
  isAdmin: boolean
  isRep: boolean
}

const AuthContext = createContext<AuthContextValue | null>(null)

const DEFAULT_ADMIN = { username: 'admin', password: 'admin123' }

async function ensureSession(): Promise<AuthUser> {
  const token = getToken()
  if (token) {
    try {
      return await getData<AuthUser>('/auth/me')
    } catch {
      setToken(null)
    }
  }
  const res = await postData<AuthUser>('/auth/login', DEFAULT_ADMIN)
  setToken(res.token)
  return res
}

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    ensureSession()
      .then(setUser)
      .catch((e: unknown) => {
        setUser(null)
        setError(e instanceof Error ? e.message : 'تعذر الاتصال بالخادم')
      })
      .finally(() => setLoading(false))
  }, [])

  const value = useMemo<AuthContextValue>(() => ({
    user,
    loading,
    error,
    isAdmin: user?.role === 'Admin',
    isRep: user?.role === 'Representative',
  }), [user, loading, error])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth() {
  const ctx = useContext(AuthContext)
  if (!ctx) throw new Error('useAuth must be used within AuthProvider')
  return ctx
}
