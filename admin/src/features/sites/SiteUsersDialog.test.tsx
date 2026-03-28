import { screen, waitFor } from '@testing-library/react'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import * as siteUsersApiModule from '@/api/siteUsersApi'
import * as usersApiModule from '@/api/usersApi'
import SiteUsersDialog from './SiteUsersDialog'
import { renderWithProviders } from '@/test/renderWithProviders'

vi.mock('@/api/siteUsersApi')
vi.mock('@/api/usersApi')

const mockedSiteUsersApi = vi.mocked(siteUsersApiModule.siteUsersApi)
const mockedUsersApi = vi.mocked(usersApiModule.usersApi)

const emptyPagedUsers = {
	items: [] as usersApiModule.UserDto[],
	totalCount: 0,
	page: 1,
	pageSize: 100,
}

const defaultProps = {
	siteId: 'site-1',
	siteName: 'Test Site',
	open: true,
	onClose: vi.fn(),
}

describe('SiteUsersDialog', () => {
	beforeEach(() => {
		vi.clearAllMocks()
	})

	it('shows loading state', () => {
		// Arrange
		mockedSiteUsersApi.list.mockReturnValue(new Promise(() => {}))
		mockedUsersApi.list.mockResolvedValue(emptyPagedUsers)

		// Act
		renderWithProviders(<SiteUsersDialog {...defaultProps} />)

		// Assert
		expect(screen.getByRole('progressbar')).toBeInTheDocument()
	})

	it('shows assigned users', async () => {
		// Arrange
		mockedSiteUsersApi.list.mockResolvedValue([
			{ userId: 'u1', email: 'a@b.com', displayName: 'Alice', assignedAtUtc: '2024-01-01' },
		])
		mockedUsersApi.list.mockResolvedValue(emptyPagedUsers)

		// Act
		renderWithProviders(<SiteUsersDialog {...defaultProps} />)

		// Assert
		await waitFor(() => {
			expect(screen.getByText('Alice')).toBeInTheDocument()
		})
	})

	it('shows empty state when no users are assigned', async () => {
		// Arrange
		mockedSiteUsersApi.list.mockResolvedValue([])
		mockedUsersApi.list.mockResolvedValue(emptyPagedUsers)

		// Act
		renderWithProviders(<SiteUsersDialog {...defaultProps} />)

		// Assert
		await waitFor(() => {
			expect(screen.getByText(/no users assigned/i)).toBeInTheDocument()
		})
	})
})
