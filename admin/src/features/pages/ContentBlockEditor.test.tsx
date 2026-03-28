import { render, screen, fireEvent } from '@testing-library/react'
import { vi, describe, it, expect, beforeEach } from 'vitest'
import ContentBlockEditor from './ContentBlockEditor'

vi.mock('@/api/mediaApi', () => ({
	mediaApi: {
		getUrl: vi.fn((id: string) => `/media/${id}`),
		list: vi.fn(),
		upload: vi.fn(),
		delete: vi.fn(),
	},
}))

vi.mock('@/features/media/MediaPickerModal', () => ({
	default: () => null,
}))

describe('ContentBlockEditor', () => {
	beforeEach(() => {
		vi.clearAllMocks()
	})

	it('renders TextField for Text type', () => {
		// Arrange & Act
		render(
			<ContentBlockEditor blockKey="title" contentType="Text" value="Hello" siteId="s1" onChange={vi.fn()} />,
		)

		// Assert
		expect(screen.getByDisplayValue('Hello')).toBeInTheDocument()
	})

	it('renders multiline textarea for RichText', () => {
		// Arrange & Act
		render(
			<ContentBlockEditor blockKey="body" contentType="RichText" value="Some text" siteId="s1" onChange={vi.fn()} />,
		)

		// Assert — multiline TextField renders a <textarea>
		expect(document.querySelector('textarea')).toBeInTheDocument()
	})

	it('renders monospace textarea for Html type', () => {
		// Arrange & Act
		render(
			<ContentBlockEditor blockKey="html" contentType="Html" value="<p>test</p>" siteId="s1" onChange={vi.fn()} />,
		)

		// Assert — Html type also uses multiline TextField → <textarea>
		expect(document.querySelector('textarea')).toBeInTheDocument()
	})

	it('renders Pick Media button for Image type', () => {
		// Arrange & Act
		render(
			<ContentBlockEditor blockKey="image" contentType="Image" value={null} siteId="s1" onChange={vi.fn()} />,
		)

		// Assert
		expect(screen.getByRole('button', { name: /pick media/i })).toBeInTheDocument()
	})

	it('calls onChange when text input value changes', () => {
		// Arrange
		const mockOnChange = vi.fn()
		render(
			<ContentBlockEditor blockKey="title" contentType="Text" value="" siteId="s1" onChange={mockOnChange} />,
		)
		const input = screen.getByRole('textbox')

		// Act
		fireEvent.change(input, { target: { value: 'World' } })

		// Assert
		expect(mockOnChange).toHaveBeenCalledWith('World')
	})
})
