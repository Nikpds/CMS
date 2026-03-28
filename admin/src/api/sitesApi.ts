import client from './client'

export interface SiteDto {
	id: string
	name: string
	slug: string
	defaultLanguage: string
	isActive: boolean
	apiKey: string
	createdAtUtc: string
}

export interface PagedResult<T> {
	items: T[]
	totalCount: number
	page: number
	pageSize: number
}

export const sitesApi = {
	list: (page = 1, pageSize = 20, search = '') =>
	client
	  .get<PagedResult<SiteDto>>('/api/sites', { params: { page, pageSize, search } })
	  .then(r => r.data),

	get: (id: string) =>
	client.get<SiteDto>(`/api/sites/${id}`).then(r => r.data),

	create: (data: { name: string; slug: string; defaultLanguage: string }) =>
	client.post<SiteDto>('/api/sites', data).then(r => r.data),

	update: (id: string, data: { name: string; defaultLanguage: string; isActive: boolean }) =>
	client.put<SiteDto>(`/api/sites/${id}`, data).then(r => r.data),

	delete: (id: string) =>
	client.delete(`/api/sites/${id}`),

	regenerateApiKey: (id: string) =>
	client.post<SiteDto>(`/api/sites/${id}/regenerate-api-key`).then(r => r.data),
}
