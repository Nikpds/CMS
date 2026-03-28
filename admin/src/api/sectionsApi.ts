import client from './client'

export interface SectionDto {
	id: string
	pageId: string
	key: string
	label: string
	sortOrder: number
}

export const sectionsApi = {
	list: (pageId: string) =>
		client.get<SectionDto[]>(`/api/pages/${pageId}/sections`).then(r => r.data),
	create: (pageId: string, data: { key: string; label: string; sortOrder: number }) =>
		client.post<SectionDto>(`/api/pages/${pageId}/sections`, data).then(r => r.data),
	update: (pageId: string, id: string, data: { label: string; sortOrder: number }) =>
		client.put<SectionDto>(`/api/pages/${pageId}/sections/${id}`, data).then(r => r.data),
	delete: (pageId: string, id: string) =>
		client.delete(`/api/pages/${pageId}/sections/${id}`),
}
