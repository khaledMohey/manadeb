import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { Warehouse } from 'lucide-react'
import { useAuth } from '../lib/auth'
import { Card, CardTitle } from '../components/ui/Card'
import { Button } from '../components/ui/Button'
import { Input } from '../components/ui/Input'

export function Login() {
  const { login } = useAuth()
  const navigate = useNavigate()
  const [username, setUsername] = useState('admin')
  const [password, setPassword] = useState('admin123')
  const [err, setErr] = useState('')
  const [loading, setLoading] = useState(false)

  const submit = async (e: React.FormEvent) => {
    e.preventDefault()
    setErr('')
    setLoading(true)
    try {
      await login(username, password)
      navigate('/')
    } catch (e: unknown) {
      setErr(e instanceof Error ? e.message : 'فشل تسجيل الدخول')
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="flex min-h-screen items-center justify-center app-mesh p-6">
      <Card className="w-full max-w-md">
        <div className="mb-6 flex items-center gap-3">
          <div className="flex h-12 w-12 items-center justify-center rounded-2xl bg-gradient-to-br from-indigo-500 to-violet-600 text-white">
            <Warehouse size={22} />
          </div>
          <div>
            <p className="text-lg font-bold text-slate-900">WDMS</p>
            <p className="text-sm text-slate-500">تسجيل الدخول للنظام</p>
          </div>
        </div>
        <CardTitle>الدخول</CardTitle>
        <form className="space-y-4" onSubmit={submit}>
          <Input label="اسم المستخدم" value={username} onChange={(e) => setUsername(e.target.value)} autoFocus />
          <Input label="كلمة المرور" type="password" value={password} onChange={(e) => setPassword(e.target.value)} />
          {err && <p className="text-sm text-red-600">{err}</p>}
          <Button className="w-full" type="submit" loading={loading}>
            {loading ? 'جاري الدخول...' : 'دخول'}
          </Button>
          <p className="text-center text-xs text-slate-400">الأدمن الافتراضي: admin / admin123</p>
        </form>
      </Card>
    </div>
  )
}
