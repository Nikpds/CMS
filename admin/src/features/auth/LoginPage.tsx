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
		<Box sx={{ minHeight: '100vh', position: 'relative', display: 'flex', alignItems: 'center', justifyContent: 'center', p: 2 }}>

			{/* Background photo */}
			<Box sx={{
				position: 'fixed',
				inset: 0,
				backgroundImage: 'url(https://images.unsplash.com/photo-1497366754035-f200968a6e72?auto=format&fit=crop&w=1920&q=80)',
				backgroundSize: 'cover',
				backgroundPosition: 'center',
				zIndex: 0,
			}} />

			{/* Dark overlay for readability */}
			<Box sx={{
				position: 'fixed',
				inset: 0,
				background: 'linear-gradient(135deg, rgba(6,13,31,0.82) 0%, rgba(13,43,90,0.75) 100%)',
				zIndex: 1,
			}} />

			{/* Login card */}
			<Box
				sx={{
					position: 'relative',
					zIndex: 2,
					width: '100%',
					maxWidth: 420,
					bgcolor: 'rgba(255,255,255,0.97)',
					backdropFilter: 'blur(8px)',
					borderRadius: 3,
					boxShadow: '0 24px 64px rgba(0,0,0,0.45)',
					p: { xs: 3, sm: 5 },
					display: 'flex',
					flexDirection: 'column',
					alignItems: 'center',
					gap: 2,
				}}
			>
				<Avatar sx={{ bgcolor: 'primary.main', width: 52, height: 52, mb: 1 }}>
					<LockOutlinedIcon fontSize="medium" />
				</Avatar>

				<Typography component="h1" variant="h5" fontWeight={700} color="text.primary">
					CMS Admin
				</Typography>
				<Typography variant="body2" color="text.secondary" sx={{ mt: -1 }}>
					Sign in to manage your sites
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
					sx={{ width: '100%', display: 'flex', flexDirection: 'column', gap: 2, mt: 1 }}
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
						InputProps={{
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
						}}
					/>

					<Button
						type="submit"
						fullWidth
						variant="contained"
						disabled={isSubmitting}
						startIcon={isSubmitting ? <CircularProgress size={18} /> : null}
					>
						{isSubmitting ? 'Signing in…' : 'Sign in'}
					</Button>
				</Box>
			</Box>
		</Box>
	);
}
