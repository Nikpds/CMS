import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { vi, describe, it, expect, beforeEach } from 'vitest';
import { AuthProvider, AuthContext } from './AuthProvider';
import * as authApiModule from '../../api/authApi';
import { useContext } from 'react';

vi.mock('../../api/authApi');

const mockedAuthApi = vi.mocked(authApiModule.authApi);

function ConsumerComponent() {
	const ctx = useContext(AuthContext);
	if (!ctx) return <div>no context</div>;
	if (ctx.isLoading) return <div>loading</div>;
	return (
		<div>
			<span data-testid="user">{ctx.user?.email ?? 'no user'}</span>
			<button onClick={() => ctx.login('a@b.com', 'pass')}>Login</button>
			<button onClick={() => ctx.logout()}>Logout</button>
		</div>
	);
}

describe('AuthProvider', () => {
	beforeEach(() => {
		vi.clearAllMocks();
	});

	it('shows no user when refresh fails', async () => {
		mockedAuthApi.refresh.mockRejectedValue(new Error('No session'));

		render(
			<AuthProvider>
				<ConsumerComponent />
			</AuthProvider>,
		);

		await waitFor(() => {
			expect(screen.getByTestId('user').textContent).toBe('no user');
		});
	});

	it('restores user after successful refresh + me', async () => {
		mockedAuthApi.refresh.mockResolvedValue('new-token');
		mockedAuthApi.me.mockResolvedValue({
			id: '1',
			email: 'a@b.com',
			displayName: 'Alice',
			role: 'SiteAdmin',
		});

		render(
			<AuthProvider>
				<ConsumerComponent />
			</AuthProvider>,
		);

		await waitFor(() => {
			expect(screen.getByTestId('user').textContent).toBe('a@b.com');
		});
	});

	it('sets user on login', async () => {
		mockedAuthApi.refresh.mockRejectedValue(new Error('No session'));
		mockedAuthApi.login.mockResolvedValue({
			accessToken: 'tok',
			user: { id: '1', email: 'a@b.com', displayName: 'Alice', role: 'SiteAdmin' },
		});

		render(
			<AuthProvider>
				<ConsumerComponent />
			</AuthProvider>,
		);

		await waitFor(() => expect(screen.getByText('Login')).toBeInTheDocument());

		await userEvent.click(screen.getByText('Login'));

		await waitFor(() => {
			expect(screen.getByTestId('user').textContent).toBe('a@b.com');
		});
	});

	it('clears user on logout', async () => {
		mockedAuthApi.refresh.mockResolvedValue('tok');
		mockedAuthApi.me.mockResolvedValue({
			id: '1',
			email: 'a@b.com',
			displayName: 'Alice',
			role: 'SiteAdmin',
		});
		mockedAuthApi.logout.mockResolvedValue(undefined);

		render(
			<AuthProvider>
				<ConsumerComponent />
			</AuthProvider>,
		);

		await waitFor(() => expect(screen.getByTestId('user').textContent).toBe('a@b.com'));

		await userEvent.click(screen.getByText('Logout'));

		await waitFor(() => {
			expect(screen.getByTestId('user').textContent).toBe('no user');
		});
	});

	it('clears user on auth:sessionExpired event', async () => {
		mockedAuthApi.refresh.mockResolvedValue('tok');
		mockedAuthApi.me.mockResolvedValue({
			id: '1',
			email: 'a@b.com',
			displayName: 'Alice',
			role: 'SiteAdmin',
		});

		render(
			<AuthProvider>
				<ConsumerComponent />
			</AuthProvider>,
		);

		await waitFor(() => expect(screen.getByTestId('user').textContent).toBe('a@b.com'));

		window.dispatchEvent(new CustomEvent('auth:sessionExpired'));

		await waitFor(() => {
			expect(screen.getByTestId('user').textContent).toBe('no user');
		});
	});
});
