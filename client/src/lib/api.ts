import axios from 'axios'

const baseURL = import.meta.env.VITE_API_URL ?? window.wdms?.apiUrl ?? '/api'
export const api = axios.create({ baseURL, timeout: 20_000 })

api.interceptors.response.use(
  (res) => res,
  (err: unknown) => {
    if (axios.isAxiosError(err)) {
      if (err.code === 'ECONNABORTED') throw new Error('انتهت مهلة الاتصال بالخادم — تأكد أن الـ API شغال')
      if (!err.response) throw new Error('تعذر الاتصال بالخادم — تحقق من VITE_API_URL أو حالة Render')
    }
    throw err
  },
)

const TOKEN_KEY = 'wdms_token'

export function getToken() {
  return localStorage.getItem(TOKEN_KEY)
}

export function setToken(token: string | null) {
  if (token) localStorage.setItem(TOKEN_KEY, token)
  else localStorage.removeItem(TOKEN_KEY)
}

api.interceptors.request.use((config) => {
  const token = getToken()
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

export type ApiResponse<T> = { success: boolean; data?: T; error?: string }

export async function getData<T>(url: string, params?: object): Promise<T> {
  const { data } = await api.get<ApiResponse<T>>(url, { params })
  if (!data.success) throw new Error(data.error ?? 'خطأ غير معروف')
  return data.data as T
}

export async function postData<T>(url: string, body?: unknown): Promise<T> {
  const { data } = await api.post<ApiResponse<T>>(url, body)
  if (!data.success) throw new Error(data.error ?? 'خطأ غير معروف')
  return data.data as T
}

export async function putData<T>(url: string, body?: unknown): Promise<T> {
  const { data } = await api.put<ApiResponse<T>>(url, body)
  if (!data.success) throw new Error(data.error ?? 'خطأ غير معروف')
  return data.data as T
}

export async function deleteReq(url: string): Promise<void> {
  const { data } = await api.delete<ApiResponse<unknown>>(url)
  if (!data.success) throw new Error(data.error ?? 'خطأ غير معروف')
}

export async function downloadFile(url: string, filename: string) {
  const { data } = await api.get(url, { responseType: 'blob' })
  const blobUrl = URL.createObjectURL(data)
  const a = document.createElement('a')
  a.href = blobUrl
  a.download = filename
  a.click()
  URL.revokeObjectURL(blobUrl)
}
