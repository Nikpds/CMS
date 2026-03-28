import client from './client'
import type { PagedResult } from './sitesApi'

export interface UserDto {
  id: string
  email: string
  displayName: string
  role: 'SuperAdmin' | 'SiteAdmin'
  isActive: boolean
  createdAtUtc: string
}

export const usersApi = {
  list: (page = 1, pageSize = 20, search = '') =>
    client
      .get<PagedResult<UserDto>>('/api/users', { params: { page, pageSize, search } })
      .then(r => r.data),

  get: (id: string) =>
    client.get<UserDto>(`/api/users/${id}`).then(r => r.data),

  create: (data: { email: string; password: string; displayName: string; role: string }) =>
    client.post<UserDto>('/api/users', data).then(r => r.data),

  update: (id: string, data: { displayName: string; role: string; isActive: boolean }) =>
    client.put<UserDto>(`/api/users/${id}`, data).then(r => r.data),

  deactivate: (id: string) =>
    client.delete(`/api/users/${id}`),
}
