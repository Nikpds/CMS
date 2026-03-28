import { zodResolver } from '@hookform/resolvers/zod';
import LockOutlinedIcon from '@mui/icons-material/LockOutlined';
import VisibilityIcon from '@mui/icons-material/Visibility';
import VisibilityOffIcon from '@mui/icons-material/VisibilityOff';
import {
	Alert,
	Avatar,
	Box,
	Button,
	CircularProgress,
	Container,
	IconButton,
	InputAdornment,
	TextField,
	Typography,
} from '@mui/material';
import { useState } from 'react';
import { useForm } from 'react-hook-form';
import { useNavigate } from 'react-router-dom';
import { z } from 'zod';
import { useAuth } from './useAuth';

const schema = z.object({
	email: z.string().min(1, 'Email is required').email('Must be a valid email'),
	password: z.string().min(1, 'Password is required'),
});

type FormData = z.infer<typeof schema>;

export function LoginPage() {
	const { login } = useAuth();
	const navigate = useNavigate();
	const [serverError, setServerError] = useState<string | null>(null);
	const [showPassword, setShowPassword] = useState(false);

	const {
		register,
		handleSubmit,
		formState: { errors, isSubmitting },
	} = useForm<FormData>({ resolver: zodResolver(schema) });

	const onSubmit = async (data: FormData) => {
		setServerError(null);
		try {
			await login(data.email, data.password);
			navigate('/', { replace: true });
		} catch {
			setServerError('Invalid email or password.');
		}
	};

	return (
		<Box
			sx={{
				minHeight: '100vh',
				display: 'flex',
				alignItems: 'center',
				justifyContent: 'center',
				bgcolor: 'background.default',
			}}
		>
			<Container maxWidth="xs">
				<Box
					sx={{
						bgcolor: 'background.paper',
						borderRadius: 2,
						p: 4,
						boxShadow: '0 4px 24px rgba(0,0,0,0.08)',
						display: 'flex',
						flexDirection: 'column',
						alignItems: 'center',
						gap: 2,
					}}
				>
					<Avatar sx={{ bgcolor: 'primary.main', width: 48, height: 48 }}>
						<LockOutlinedIcon />
					</Avatar>

					<Typography component="h1" variant="h5" fontWeight={700}>
						CMS Admin
					</Typography>

					<Typography variant="body2" color="text.secondary">
						Sign in to your account
					</Typography>

					{serverError && (
						<Alert severity="error" sx={{ width: '100%' }} role="alert">
							{serverError}
						</Alert>
					)}

					<Box
						component="form"
						onSubmit={handleSubmit(onSubmit)}
						noValidate
						sx={{ width: '100%', display: 'flex', flexDirection: 'column', gap: 2 }}
					>
						<TextField
							label="Email"
							type="email"
							autoComplete="email"
							autoFocus
							fullWidth
							{...register('email')}
							error={!!errors.email}
							helperText={errors.email?.message}
						/>

						<TextField
							label="Password"
							type={showPassword ? 'text' : 'password'}
							autoComplete="current-password"
							fullWidth
							{...register('password')}
							error={!!errors.password}
							helperText={errors.password?.message}
							slotProps={{
								input: {
									endAdornment: (
										<InputAdornment position="end">
											<IconButton
												aria-label={showPassword ? 'Hide password' : 'Show password'}
												onClick={() => setShowPassword(v => !v)}
												edge="end"
											>
												{showPassword ? <VisibilityOffIcon /> : <VisibilityIcon />}
											</IconButton>
										</InputAdornment>
									),
								},
							}}
						/>

						<Button
							type="submit"
							fullWidth
							variant="contained"
							size="large"
							disabled={isSubmitting}
							startIcon={isSubmitting ? <CircularProgress size={18} color="inherit" /> : null}
							sx={{ mt: 1 }}
						>
							{isSubmitting ? 'Signing in…' : 'Sign in'}
						</Button>
					</Box>
				</Box>
			</Container>
		</Box>
	);
}
