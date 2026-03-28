import client from './client'

export interface SiteUserDto {
	userId: string
	email: string
	displayName: string
	assignedAtUtc: string
}

export const siteUsersApi = {
	list: (siteId: string) =>
		client.get<SiteUserDto[]>(`/api/sites/${siteId}/users`).then(r => r.data),
	assign: (siteId: string, userId: string) =>
		client.post(`/api/sites/${siteId}/users`, { userId }).then(r => r.data),
	remove: (siteId: string, userId: string) =>
		client.delete(`/api/sites/${siteId}/users/${userId}`).then(r => r.data),
}
