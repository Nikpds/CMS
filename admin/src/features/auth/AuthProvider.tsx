import {
	createContext,
	useCallback,
	useEffect,
	useMemo,
	useState,
	type ReactNode,
} from 'react';
import { authApi } from '../../api/authApi';
import type { AuthUser } from '../../types/auth';

interface AuthContextValue {
	user: AuthUser | null;
	isLoading: boolean;
	login: (email: string, password: string) => Promise<void>;
	logout: () => Promise<void>;
}

export const AuthContext = createContext<AuthContextValue | null>(null);

export function AuthProvider({ children }: { children: ReactNode }) {
	const [user, setUser] = useState<AuthUser | null>(null);
	const [isLoading, setIsLoading] = useState(true);

	// Restore session on mount via refresh token cookie
	useEffect(() => {
		authApi
			.refresh()
			.then(() => authApi.me())
			.then(setUser)
			.catch(() => setUser(null))
			.finally(() => setIsLoading(false));
	}, []);

	// Listen for session expiry events emitted by the HTTP client
	useEffect(() => {
		const handler = () => setUser(null);
		window.addEventListener('auth:sessionExpired', handler);
		return () => window.removeEventListener('auth:sessionExpired', handler);
	}, []);

	const login = useCallback(async (email: string, password: string) => {
		const res = await authApi.login({ email, password });
		setUser(res.user);
	}, []);

	const logout = useCallback(async () => {
		await authApi.logout();
		setUser(null);
	}, []);

	const value = useMemo(
		() => ({ user, isLoading, login, logout }),
		[user, isLoading, login, logout],
	);

	return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
