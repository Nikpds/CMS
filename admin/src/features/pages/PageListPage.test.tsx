import { screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import { Routes, Route } from 'react-router-dom'
import * as pagesApiModule from '@/api/pagesApi'
import * as sitesApiModule from '@/api/sitesApi'
import PageListPage from './PageListPage'
import { renderWithProviders } from '@/test/renderWithProviders'

vi.mock('@/api/pagesApi')
vi.mock('@/api/sitesApi')

const mockedPagesApi = vi.mocked(pagesApiModule.pagesApi)
const mockedSitesApi = vi.mocked(sitesApiModule.sitesApi)

const testPage: pagesApiModule.PageDto = {
	id: 'p1',
	siteId: 'site-123',
	slug: 'home',
	title: 'Home',
	sortOrder: 0,
	isPublished: true,
	createdAtUtc: '2024-01-01',
}

const pagedPages: sitesApiModule.PagedResult<pagesApiModule.PageDto> = {
	items: [testPage],
	totalCount: 1,
	page: 1,
	pageSize: 20,
}

const testSite: sitesApiModule.SiteDto = {
	id: 'site-123',
	name: 'Test Site',
	slug: 'test',
	defaultLanguage: 'en',
	isActive: true,
	apiKey: 'key123',
	createdAtUtc: '2024-01-01',
}

function renderPageListPage() {
	return renderWithProviders(
		<Routes>
			<Route path="/sites/:siteId/pages" element={<PageListPage />} />
		</Routes>,
		{ initialPath: '/sites/site-123/pages' },
	)
}

describe('PageListPage', () => {
	beforeEach(() => {
		vi.clearAllMocks()
		// Provide a default resolved value for the site lookup used in the page header
		mockedSitesApi.get.mockResolvedValue(testSite)
	})

	it('shows loading state', () => {
		// Arrange
		mockedPagesApi.list.mockReturnValue(new Promise(() => {}))

		// Act
		renderPageListPage()

		// Assert
		expect(screen.getByRole('progressbar')).toBeInTheDocument()
	})

	it('renders page rows', async () => {
		// Arrange
		mockedPagesApi.list.mockResolvedValue(pagedPages)

		// Act
		renderPageListPage()

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Home')).toBeInTheDocument()
		})
	})

	it('opens create dialog on New Page button click', async () => {
		// Arrange
		mockedPagesApi.list.mockResolvedValue(pagedPages)
		renderPageListPage()

		// Act
		await userEvent.click(screen.getByRole('button', { name: /new page/i }))

		// Assert — the create dialog appears (confirmed by the dialog role)
		expect(screen.getByRole('dialog')).toBeInTheDocument()
	})
})
