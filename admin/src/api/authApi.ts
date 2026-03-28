import client, { setAccessToken } from '../api/client';
import type { AuthUser, LoginRequest, LoginResponse } from '../types/auth';

export const authApi = {
	async login(data: LoginRequest): Promise<LoginResponse> {
		const res = await client.post<LoginResponse>('/api/auth/login', data);
		setAccessToken(res.data.accessToken);
		return res.data;
	},

	async logout(): Promise<void> {
		await client.post('/api/auth/logout');
		setAccessToken(null);
	},

	async refresh(): Promise<string> {
		const res = await client.post<{ accessToken: string }>('/api/auth/refresh');
		setAccessToken(res.data.accessToken);
		return res.data.accessToken;
	},

	async me(): Promise<AuthUser> {
		const res = await client.get<AuthUser>('/api/auth/me');
		return res.data;
	},
};
