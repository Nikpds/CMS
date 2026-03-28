import client from './client'
import type { PagedResult } from './sitesApi'

export interface PageDto {
	id: string
	siteId: string
	slug: string
	title: string
	sortOrder: number
	isPublished: boolean
	createdAtUtc: string
}

export const pagesApi = {
	list: (siteId: string, search?: string, page = 1, pageSize = 20) =>
		client.get<PagedResult<PageDto>>(`/api/sites/${siteId}/pages`, { params: { search, page, pageSize } }).then(r => r.data),
	get: (siteId: string, id: string) =>
		client.get<PageDto>(`/api/sites/${siteId}/pages/${id}`).then(r => r.data),
	create: (siteId: string, data: { slug: string; title: string; sortOrder: number }) =>
		client.post<PageDto>(`/api/sites/${siteId}/pages`, data).then(r => r.data),
	update: (siteId: string, id: string, data: { title: string; slug: string; sortOrder: number; isPublished: boolean }) =>
		client.put<PageDto>(`/api/sites/${siteId}/pages/${id}`, data).then(r => r.data),
	delete: (siteId: string, id: string) =>
		client.delete(`/api/sites/${siteId}/pages/${id}`),
}
