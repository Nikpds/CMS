import client from './client'
import type { PagedResult } from './sitesApi'

export interface MediaAssetDto {
  id: string
  siteId: string
  fileName: string
  mimeType: string
  fileSizeBytes: number
  altText: string | null
  createdAtUtc: string
}

export const mediaApi = {
  list: (siteId: string, page = 1, pageSize = 24) =>
    client
      .get<PagedResult<MediaAssetDto>>('/api/media', { params: { siteId, page, pageSize } })
      .then(r => r.data),

  upload: (siteId: string, file: File, altText?: string) => {
    const form = new FormData()
    form.append('siteId', siteId)
    form.append('file', file)
    if (altText) form.append('altText', altText)
    return client.post<MediaAssetDto>('/api/media', form).then(r => r.data)
  },

  delete: (id: string) =>
    client.delete(`/api/media/${id}`),

  getUrl: (id: string) =>
    `${client.defaults.baseURL}/api/media/${id}/file`,
}
