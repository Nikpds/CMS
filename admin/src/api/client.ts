import axios, { type InternalAxiosRequestConfig } from 'axios'

const BASE_URL = import.meta.env.VITE_API_URL ?? 'http://localhost:5000'

// Access token lives in memory only — never persisted to localStorage
let accessToken: string | null = null

export const setAccessToken = (token: string | null): void => {
	accessToken = token
}

export const getAccessToken = (): string | null => accessToken

const client = axios.create({
	baseURL: BASE_URL,
	withCredentials: true, // sends httpOnly refresh-token cookie automatically
})

// ── Request interceptor — attach access token ─────────────────────────────
client.interceptors.request.use((config: InternalAxiosRequestConfig) => {
	if (accessToken) {
		config.headers.Authorization = `Bearer ${accessToken}`
	}
	return config
})

// ── Response interceptor — silent token refresh on 401 ───────────────────
let isRefreshing = false
type QueueEntry = { resolve: (token: string) => void; reject: (err: unknown) => void }
let queue: QueueEntry[] = []

const flushQueue = (error: unknown, token: string | null): void => {
	queue.forEach(({ resolve, reject }) => (error ? reject(error) : resolve(token!)))
	queue = []
}

client.interceptors.response.use(
	response => response,
	async error => {
		const original = error.config as InternalAxiosRequestConfig & { _retry?: boolean }

		if (error.response?.status !== 401 || original._retry) {
			return Promise.reject(error)
		}

		if (isRefreshing) {
			return new Promise<string>((resolve, reject) => {
				queue.push({ resolve, reject })
			}).then(token => {
				original.headers.Authorization = `Bearer ${token}`
				return client(original)
			})
		}

		original._retry = true
		isRefreshing = true

		try {
			const { data } = await axios.post<{ accessToken: string }>(
				`${BASE_URL}/api/auth/refresh`,

				{},
				{ withCredentials: true },
			)
			setAccessToken(data.accessToken)
			flushQueue(null, data.accessToken)
			original.headers.Authorization = `Bearer ${data.accessToken}`
			return client(original)
		} catch (refreshError) {
			flushQueue(refreshError, null)
			setAccessToken(null)
			// Signal app-wide logout — AuthProvider listens for this event
			window.dispatchEvent(new CustomEvent('auth:sessionExpired'))
			return Promise.reject(refreshError)
		} finally {
			isRefreshing = false
		}
	},
)

export default client
