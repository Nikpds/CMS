import client from './client'

export type ContentType = 'Text' | 'RichText' | 'Image' | 'Link' | 'Html'

export interface ContentBlockDto {
	id: string
	sectionId: string
	key: string
	languageCode: string
	value: string | null
	contentType: ContentType
	sortOrder: number
}

export interface ContentBlockUpsertItem {
	key: string
	value: string | null
	contentType: ContentType
	sortOrder: number
}

export const contentBlocksApi = {
	list: (sectionId: string, languageCode: string) =>
		client.get<ContentBlockDto[]>(`/api/sections/${sectionId}/content/${languageCode}`).then(r => r.data),
	bulkUpsert: (sectionId: string, languageCode: string, blocks: ContentBlockUpsertItem[]) =>
		client.put<ContentBlockDto[]>(`/api/sections/${sectionId}/content/${languageCode}`, { blocks }).then(r => r.data),
	delete: (sectionId: string, id: string) =>
		client.delete(`/api/sections/${sectionId}/content/${id}`),
}
