import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { MemoryRouter } from 'react-router-dom';
import { vi, describe, it, expect, beforeEach } from 'vitest';
import { AuthContext } from './AuthProvider';
import { LoginPage } from './LoginPage';
import type { AuthUser } from '../../types/auth';

const mockNavigate = vi.fn();
vi.mock('react-router-dom', async () => {
	const actual = await vi.importActual('react-router-dom');
	return { ...actual, useNavigate: () => mockNavigate };
});

const mockLogin = vi.fn();

function renderLoginPage() {
	const contextValue = {
		user: null as AuthUser | null,
		isLoading: false,
		login: mockLogin,
		logout: vi.fn(),
	};

	return render(
		<MemoryRouter>
			<AuthContext.Provider value={contextValue}>
				<LoginPage />
			</AuthContext.Provider>
		</MemoryRouter>,
	);
}

describe('LoginPage', () => {
	beforeEach(() => {
		vi.clearAllMocks();
	});

	it('renders email and password fields', () => {
		renderLoginPage();
		expect(screen.getByLabelText(/email/i)).toBeInTheDocument();
		expect(screen.getByLabelText(/password/i)).toBeInTheDocument();
	});

	it('shows validation errors when submitted empty', async () => {
		renderLoginPage();
		await userEvent.click(screen.getByRole('button', { name: /sign in/i }));

		await waitFor(() => {
			expect(screen.getByText('Email is required')).toBeInTheDocument();
		});
	});

	it('shows server error on failed login', async () => {
		mockLogin.mockRejectedValue(new Error('Unauthorized'));

		renderLoginPage();
		await userEvent.type(screen.getByLabelText(/email/i), 'bad@example.com');
		await userEvent.type(screen.getByLabelText(/password/i), 'wrongpassword');
		await userEvent.click(screen.getByRole('button', { name: /sign in/i }));

		await waitFor(() => {
			expect(screen.getByRole('alert')).toHaveTextContent(/invalid email or password/i);
		});
	});

	it('navigates to / on successful login', async () => {
		mockLogin.mockResolvedValue(undefined);

		renderLoginPage();
		await userEvent.type(screen.getByLabelText(/email/i), 'admin@cms.local');
		await userEvent.type(screen.getByLabelText(/password/i), 'Admin@123456');
		await userEvent.click(screen.getByRole('button', { name: /sign in/i }));

		await waitFor(() => {
			expect(mockNavigate).toHaveBeenCalledWith('/', { replace: true });
		});
	});
});
