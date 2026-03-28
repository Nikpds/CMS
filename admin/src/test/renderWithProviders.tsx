import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { SnackbarProvider } from 'notistack'
import { MemoryRouter } from 'react-router-dom'
import { render } from '@testing-library/react'
import type { RenderOptions } from '@testing-library/react'

function makeQueryClient() {
	return new QueryClient({ defaultOptions: { queries: { retry: false } } })
}

interface Options extends RenderOptions {
	initialPath?: string
}

export function renderWithProviders(ui: React.ReactElement, { initialPath = '/', ...rest }: Options = {}) {
	const queryClient = makeQueryClient()
	return render(
		<QueryClientProvider client={queryClient}>
			<SnackbarProvider>
				<MemoryRouter initialEntries={[initialPath]}>
					{ui}
				</MemoryRouter>
			</SnackbarProvider>
		</QueryClientProvider>,
		rest,
	)
}
