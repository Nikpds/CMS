import { screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import * as sitesApiModule from '@/api/sitesApi'
import * as siteUsersApiModule from '@/api/siteUsersApi'
import * as usersApiModule from '@/api/usersApi'
import SiteListPage from './SiteListPage'
import { renderWithProviders } from '@/test/renderWithProviders'

vi.mock('@/api/sitesApi')
vi.mock('@/api/siteUsersApi')
vi.mock('@/api/usersApi')

const mockedSitesApi = vi.mocked(sitesApiModule.sitesApi)

const testSite: sitesApiModule.SiteDto = {
	id: '1',
	name: 'Test Site',
	slug: 'test',
	defaultLanguage: 'en',
	isActive: true,
	apiKey: 'key123',
	createdAtUtc: '2024-01-01',
}

const pagedSites: sitesApiModule.PagedResult<sitesApiModule.SiteDto> = {
	items: [testSite],
	totalCount: 1,
	page: 1,
	pageSize: 10,
}

const emptyPagedSites: sitesApiModule.PagedResult<sitesApiModule.SiteDto> = {
	items: [],
	totalCount: 0,
	page: 1,
	pageSize: 10,
}

describe('SiteListPage', () => {
	beforeEach(() => {
		vi.clearAllMocks()
	})

	it('renders loading state', () => {
		// Arrange
		mockedSitesApi.list.mockReturnValue(new Promise(() => {}))

		// Act
		renderWithProviders(<SiteListPage />)

		// Assert
		expect(screen.getByRole('progressbar')).toBeInTheDocument()
	})

	it('renders site rows', async () => {
		// Arrange
		mockedSitesApi.list.mockResolvedValue(pagedSites)

		// Act
		renderWithProviders(<SiteListPage />)

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Test Site')).toBeInTheDocument()
		})
	})

	it('opens create dialog on button click', async () => {
		// Arrange
		mockedSitesApi.list.mockResolvedValue(emptyPagedSites)
		renderWithProviders(<SiteListPage />)

		// Act
		await userEvent.click(screen.getByRole('button', { name: /new site/i }))

		// Assert
		expect(screen.getByText('Create Site')).toBeInTheDocument()
	})

	it('site name is a link to pages', async () => {
		// Arrange
		mockedSitesApi.list.mockResolvedValue(pagedSites)

		// Act
		renderWithProviders(<SiteListPage />)

		// Assert
		await waitFor(() => {
			const link = screen.getByRole('link', { name: 'Test Site' })
			expect(link).toHaveAttribute('href', '/sites/1/pages')
		})
	})
})
