import { screen, waitFor } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import * as mediaApiModule from '@/api/mediaApi'
import MediaPickerModal from './MediaPickerModal'
import { renderWithProviders } from '@/test/renderWithProviders'

vi.mock('@/api/mediaApi')

const mockedMediaApi = vi.mocked(mediaApiModule.mediaApi)

const testAsset: mediaApiModule.MediaAssetDto = {
	id: 'm1',
	siteId: 'site-1',
	fileName: 'photo.jpg',
	mimeType: 'image/jpeg',
	fileSizeBytes: 1000,
	altText: null,
	createdAtUtc: '2024-01-01',
}

const pagedMedia = {
	items: [testAsset],
	totalCount: 1,
	page: 1,
	pageSize: 24,
}

describe('MediaPickerModal', () => {
	beforeEach(() => {
		vi.clearAllMocks()
		mockedMediaApi.getUrl.mockImplementation((id: string) => `/media/${id}`)
	})

	it('does not render when closed', () => {
		// Arrange & Act
		renderWithProviders(
			<MediaPickerModal siteId="site-1" open={false} onClose={vi.fn()} onSelect={vi.fn()} />,
		)

		// Assert — MUI Dialog with open={false} does not mount its content
		expect(screen.queryByRole('dialog')).not.toBeInTheDocument()
	})

	it('renders media grid when open', async () => {
		// Arrange
		mockedMediaApi.list.mockResolvedValue(pagedMedia)

		// Act
		renderWithProviders(
			<MediaPickerModal siteId="site-1" open={true} onClose={vi.fn()} onSelect={vi.fn()} />,
		)

		// Assert
		await waitFor(() => {
			expect(screen.getByText('photo.jpg')).toBeInTheDocument()
		})
	})

	it('calls onSelect with the asset when an image is clicked', async () => {
		// Arrange
		const mockOnSelect = vi.fn()
		mockedMediaApi.list.mockResolvedValue(pagedMedia)

		renderWithProviders(
			<MediaPickerModal siteId="site-1" open={true} onClose={vi.fn()} onSelect={mockOnSelect} />,
		)
		await waitFor(() => expect(screen.getByText('photo.jpg')).toBeInTheDocument())

		// Act
		await userEvent.click(screen.getByText('photo.jpg'))

		// Assert
		expect(mockOnSelect).toHaveBeenCalledWith(testAsset)
	})
})
