export interface AuthUser {
	id: string;
	email: string;
	displayName: string;
	role: 'SuperAdmin' | 'SiteAdmin';
}

export interface LoginRequest {
	email: string;
	password: string;
}

export interface LoginResponse {
	accessToken: string;
	user: AuthUser;
}
