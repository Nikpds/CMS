import { CircularProgress, Box } from '@mui/material'
import { Navigate, Route, Routes } from 'react-router-dom'
import { SnackbarProvider } from 'notistack'
import { AppShell } from './components/AppShell/AppShell'
import { ErrorBoundary } from './components/ErrorBoundary/ErrorBoundary'
import { LoginPage } from './features/auth/LoginPage'
import { useAuth } from './features/auth/useAuth'
import SiteListPage from './features/sites/SiteListPage'
import UserListPage from './features/users/UserListPage'
import MediaLibraryPage from './features/media/MediaLibraryPage'
import PageListPage from './features/pages/PageListPage'
import PageEditorPage from './features/pages/PageEditorPage'
import DashboardPage from './features/dashboard/DashboardPage'

function ProtectedRoute({ children }: { children: React.ReactNode }) {
	const { user, isLoading } = useAuth()

	if (isLoading) {
		return (
			<Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', minHeight: '100vh' }}>
			<CircularProgress />
			</Box>
		)
}

return user ? <>{children}</> : <Navigate to="/login" replace />
}

function NotFoundPage() {
	return <h1>404 — Page not found</h1>
}

export default function App() {
	return (
		<SnackbarProvider maxSnack={3} anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}>
		<ErrorBoundary>
		<Routes>
		<Route path="/login" element={<LoginPage />} />

		<Route
		path="/*"
		element={
			<ProtectedRoute>
			<AppShell>
			<Routes>
			<Route index element={<DashboardPage />} />
			<Route path="sites" element={<SiteListPage />} />
			<Route path="sites/:siteId/pages" element={<PageListPage />} />
			<Route path="sites/:siteId/pages/:pageId/edit" element={<PageEditorPage />} />
			<Route path="users" element={<UserListPage />} />
			<Route path="media" element={<MediaLibraryPage />} />
			<Route path="*" element={<NotFoundPage />} />
			</Routes>
			</AppShell>
			</ProtectedRoute>
		}
	/>
	</Routes>
	</ErrorBoundary>
	</SnackbarProvider>
)
}
