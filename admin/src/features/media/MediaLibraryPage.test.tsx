import { screen, waitFor, fireEvent } from '@testing-library/react'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import * as mediaApiModule from '@/api/mediaApi'
import * as sitesApiModule from '@/api/sitesApi'
import MediaLibraryPage from './MediaLibraryPage'
import { renderWithProviders } from '@/test/renderWithProviders'

vi.mock('@/api/mediaApi')
vi.mock('@/api/sitesApi')

const mockedMediaApi = vi.mocked(mediaApiModule.mediaApi)
const mockedSitesApi = vi.mocked(sitesApiModule.sitesApi)

const testSite: sitesApiModule.SiteDto = {
	id: 'site-1',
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
	pageSize: 100,
}

const testAsset: mediaApiModule.MediaAssetDto = {
	id: 'm1',
	siteId: 'site-1',
	fileName: 'photo.jpg',
	mimeType: 'image/jpeg',
	fileSizeBytes: 1000,
	altText: null,
	createdAtUtc: '2024-01-01',
}

const pagedMedia: sitesApiModule.PagedResult<mediaApiModule.MediaAssetDto> = {
	items: [testAsset],
	totalCount: 1,
	page: 1,
	pageSize: 24,
}

describe('MediaLibraryPage', () => {
	beforeEach(() => {
		vi.clearAllMocks()
		mockedMediaApi.getUrl.mockImplementation((id: string) => `/media/${id}`)
	})

	it('shows site selector', async () => {
		// Arrange
		mockedSitesApi.list.mockResolvedValue(pagedSites)

		// Act
		renderWithProviders(<MediaLibraryPage />)

		// Assert — the Site select field is rendered
		await waitFor(() => {
			expect(screen.getByRole('combobox')).toBeInTheDocument()
		})
	})

	it('shows "Select a site" message when no site is selected', async () => {
		// Arrange
		mockedSitesApi.list.mockResolvedValue(pagedSites)

		// Act
		renderWithProviders(<MediaLibraryPage />)

		// Assert — empty state message shown while siteId is still ''
		await waitFor(() => {
			expect(screen.getByText(/select a site/i)).toBeInTheDocument()
		})
	})

	it('shows media grid after site is selected', async () => {
		// Arrange
		mockedSitesApi.list.mockResolvedValue(pagedSites)
		mockedMediaApi.list.mockResolvedValue(pagedMedia)
		renderWithProviders(<MediaLibraryPage />)

		// Act — open the select dropdown and choose the test site
		const combobox = screen.getByRole('combobox')
		fireEvent.mouseDown(combobox)
		const option = await screen.findByRole('option', { name: 'Test Site' })
		fireEvent.click(option)

		// Assert — media items appear after siteId is set
		await waitFor(() => {
			expect(screen.getByText('photo.jpg')).toBeInTheDocument()
		})
	})
})
