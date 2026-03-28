import ArticleIcon from '@mui/icons-material/Article'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import ImageIcon from '@mui/icons-material/Image'
import ListAltIcon from '@mui/icons-material/ListAlt'
import OpenInNewIcon from '@mui/icons-material/OpenInNew'
import PeopleIcon from '@mui/icons-material/People'
import PhotoLibraryIcon from '@mui/icons-material/PhotoLibrary'
import WebIcon from '@mui/icons-material/Web'
import {
	Avatar,
	Box,
	Card,
	CardActionArea,
	CardContent,
	Chip,
	Divider,
	Grid,
	List,
	ListItem,
	ListItemAvatar,
	ListItemText,
	Paper,
	Stack,
	Typography,
} from '@mui/material'
import { keyframes } from '@mui/system'
import { useEffect, useState } from 'react'
import { useNavigate } from 'react-router-dom'
import { useAuth } from '../auth/useAuth'

// ─── Keyframe animations ────────────────────────────────────────────────────

const fadeInUp = keyframes`
	from {
		opacity: 0;
		transform: translateY(24px);
	}
	to {
		opacity: 1;
		transform: translateY(0);
	}
`

const slideInLeft = keyframes`
	from {
		opacity: 0;
		transform: translateX(-20px);
	}
	to {
		opacity: 1;
		transform: translateX(0);
	}
`

const shimmer = keyframes`
	0% { background-position: -200% center; }
	100% { background-position: 200% center; }
`

const float = keyframes`
	0%, 100% { transform: translateY(0px) rotate(0deg); }
	33% { transform: translateY(-8px) rotate(1deg); }
	66% { transform: translateY(-4px) rotate(-1deg); }
`

// ─── Types ───────────────────────────────────────────────────────────────────

interface StatCard {
	label: string
	value: number
	icon: React.ReactNode
	color: string
	bgColor: string
	trend: string
}

interface QuickAction {
	title: string
	description: string
	icon: React.ReactNode
	path: string
	gradient: string
}

interface ActivityItem {
	id: number
	initials: string
	avatarColor: string
	action: string
	detail: string
	time: string
}

interface StatusItem {
	label: string
	status: 'Online' | 'Degraded' | 'Offline'
}

// ─── Static data ─────────────────────────────────────────────────────────────

const STAT_CARDS: StatCard[] = [
	{
		label: 'Sites',
		value: 3,
		icon: <WebIcon fontSize="medium" />,
		color: '#0D47A1',
		bgColor: 'rgba(13, 71, 161, 0.10)',
		trend: '+1 this month',
	},
	{
		label: 'Pages',
		value: 24,
		icon: <ArticleIcon fontSize="medium" />,
		color: '#4A148C',
		bgColor: 'rgba(74, 20, 140, 0.10)',
		trend: '+12% this month',
	},
	{
		label: 'Media Files',
		value: 156,
		icon: <ImageIcon fontSize="medium" />,
		color: '#00695C',
		bgColor: 'rgba(0, 105, 92, 0.10)',
		trend: '+8 this week',
	},
	{
		label: 'Users',
		value: 8,
		icon: <PeopleIcon fontSize="medium" />,
		color: '#B71C1C',
		bgColor: 'rgba(183, 28, 28, 0.10)',
		trend: '+2 this month',
	},
]

const QUICK_ACTIONS: QuickAction[] = [
	{
		title: 'Create New Site',
		description: 'Launch a new site and start publishing content immediately',
		icon: <WebIcon sx={{ fontSize: 40 }} />,
		path: '/sites',
		gradient: 'linear-gradient(135deg, #0D47A1 0%, #1565C0 50%, #1976D2 100%)',
	},
	{
		title: 'Upload Media',
		description: 'Add images, videos and documents to your media library',
		icon: <PhotoLibraryIcon sx={{ fontSize: 40 }} />,
		path: '/media',
		gradient: 'linear-gradient(135deg, #4A148C 0%, #6A1B9A 50%, #7B1FA2 100%)',
	},
	{
		title: 'Manage Users',
		description: 'Control access, roles and permissions for your team',
		icon: <PeopleIcon sx={{ fontSize: 40 }} />,
		path: '/users',
		gradient: 'linear-gradient(135deg, #00695C 0%, #00796B 50%, #00897B 100%)',
	},
]

const ACTIVITY_ITEMS: ActivityItem[] = [
	{
		id: 1,
		initials: 'SJ',
		avatarColor: '#0D47A1',
		action: 'Published page',
		detail: '"Getting Started Guide" on acme.com',
		time: '2 hours ago',
	},
	{
		id: 2,
		initials: 'MR',
		avatarColor: '#4A148C',
		action: 'Uploaded 12 images',
		detail: 'Added to media library — product photography batch',
		time: '4 hours ago',
	},
	{
		id: 3,
		initials: 'AL',
		avatarColor: '#00695C',
		action: 'Created new site',
		detail: '"Beta Portal" site created and configured',
		time: 'Yesterday',
	},
	{
		id: 4,
		initials: 'KP',
		avatarColor: '#B71C1C',
		action: 'Invited new user',
		detail: 'editor@partner.com joined as Editor',
		time: '2 days ago',
	},
	{
		id: 5,
		initials: 'SJ',
		avatarColor: '#0D47A1',
		action: 'Updated homepage',
		detail: 'Hero section content refreshed on main site',
		time: '3 days ago',
	},
]

const STATUS_ITEMS: StatusItem[] = [
	{ label: 'API', status: 'Online' },
	{ label: 'Database', status: 'Online' },
	{ label: 'Media Storage', status: 'Online' },
]

// ─── Counter hook ─────────────────────────────────────────────────────────────

function useCountUp(target: number, duration = 1500): number {
	const [count, setCount] = useState(0)

	useEffect(() => {
		let startTime: number | null = null
		let rafId: number

		const step = (timestamp: number) => {
			if (!startTime) startTime = timestamp
			const elapsed = timestamp - startTime
			const progress = Math.min(elapsed / duration, 1)
			// ease-out cubic
			const eased = 1 - Math.pow(1 - progress, 3)
			setCount(Math.round(eased * target))
			if (progress < 1) {
				rafId = requestAnimationFrame(step)
			}
		}

		rafId = requestAnimationFrame(step)
		return () => cancelAnimationFrame(rafId)
	}, [target, duration])

	return count
}

// ─── Sub-components ───────────────────────────────────────────────────────────

function AnimatedStatCard({ card, index }: { card: StatCard; index: number }) {
	const count = useCountUp(card.value, 1500)

	return (
		<Card
			elevation={0}
			sx={{
				border: '1px solid',
				borderColor: 'divider',
				borderRadius: 3,
				overflow: 'hidden',
				animation: `${slideInLeft} 0.5s ease forwards`,
				animationDelay: `${index * 0.1}s`,
				opacity: 0,
				transition: 'transform 0.25s ease, box-shadow 0.25s ease',
				'&:hover': {
					transform: 'translateY(-4px)',
					boxShadow: '0 12px 32px rgba(0,0,0,0.12)',
				},
			}}
		>
			<CardContent sx={{ p: 3 }}>
				<Stack direction="row" alignItems="flex-start" justifyContent="space-between">
					<Box>
						<Typography
							variant="h3"
							sx={{
								fontWeight: 800,
								fontSize: { xs: '2rem', sm: '2.5rem' },
								lineHeight: 1,
								color: 'text.primary',
								letterSpacing: '-0.02em',
							}}
						>
							{count}
						</Typography>
						<Typography
							variant="body2"
							sx={{
								mt: 0.5,
								fontWeight: 600,
								color: 'text.secondary',
								fontSize: '0.875rem',
							}}
						>
							{card.label}
						</Typography>
					</Box>
					<Box
						sx={{
							width: 52,
							height: 52,
							borderRadius: 2.5,
							bgcolor: card.bgColor,
							display: 'flex',
							alignItems: 'center',
							justifyContent: 'center',
							color: card.color,
							flexShrink: 0,
						}}
					>
						{card.icon}
					</Box>
				</Stack>
				<Chip
					label={card.trend}
					size="small"
					sx={{
						mt: 2,
						fontSize: '0.7rem',
						fontWeight: 700,
						bgcolor: card.bgColor,
						color: card.color,
						border: 'none',
						height: 22,
					}}
				/>
			</CardContent>
		</Card>
	)
}

function QuickActionCard({ action }: { action: QuickAction }) {
	const navigate = useNavigate()

	return (
		<Card
			elevation={0}
			sx={{
				borderRadius: 3,
				overflow: 'hidden',
				transition: 'transform 0.2s ease, box-shadow 0.2s ease',
				'&:hover': {
					transform: 'scale(1.02)',
					boxShadow: '0 16px 40px rgba(0,0,0,0.18)',
				},
			}}
		>
			<CardActionArea
				onClick={() => navigate(action.path)}
				sx={{
					background: action.gradient,
					p: 3,
					minHeight: 160,
					display: 'flex',
					flexDirection: 'column',
					alignItems: 'flex-start',
					justifyContent: 'space-between',
				}}
			>
				<Box
					sx={{
						width: 64,
						height: 64,
						borderRadius: 2.5,
						bgcolor: 'rgba(255,255,255,0.15)',
						display: 'flex',
						alignItems: 'center',
						justifyContent: 'center',
						color: '#fff',
						backdropFilter: 'blur(4px)',
					}}
				>
					{action.icon}
				</Box>
				<Box sx={{ mt: 'auto', pt: 2 }}>
					<Stack direction="row" alignItems="center" spacing={0.5}>
						<Typography
							variant="h6"
							sx={{ color: '#fff', fontWeight: 700, fontSize: '1rem' }}
						>
							{action.title}
						</Typography>
						<OpenInNewIcon sx={{ color: 'rgba(255,255,255,0.7)', fontSize: 16 }} />
					</Stack>
					<Typography
						variant="body2"
						sx={{ color: 'rgba(255,255,255,0.78)', fontSize: '0.8rem', mt: 0.5, lineHeight: 1.4 }}
					>
						{action.description}
					</Typography>
				</Box>
			</CardActionArea>
		</Card>
	)
}

// ─── Wave SVG decoration ──────────────────────────────────────────────────────

function HeroDecoration() {
	return (
		<Box
			sx={{
				position: 'absolute',
				right: 0,
				top: 0,
				bottom: 0,
				width: { xs: '40%', md: '45%' },
				overflow: 'hidden',
				pointerEvents: 'none',
			}}
		>
			{/* Floating geometric circles */}
			<Box
				sx={{
					position: 'absolute',
					right: '15%',
					top: '10%',
					width: 90,
					height: 90,
					borderRadius: '50%',
					background: 'rgba(255,255,255,0.08)',
					animation: `${float} 6s ease-in-out infinite`,
				}}
			/>
			<Box
				sx={{
					position: 'absolute',
					right: '5%',
					top: '40%',
					width: 140,
					height: 140,
					borderRadius: '50%',
					background: 'rgba(255,255,255,0.05)',
					animation: `${float} 8s ease-in-out infinite`,
					animationDelay: '1s',
				}}
			/>
			<Box
				sx={{
					position: 'absolute',
					right: '35%',
					bottom: '5%',
					width: 60,
					height: 60,
					borderRadius: '50%',
					background: 'rgba(255,255,255,0.10)',
					animation: `${float} 5s ease-in-out infinite`,
					animationDelay: '2s',
				}}
			/>
			{/* Grid dots pattern */}
			<svg
				width="100%"
				height="100%"
				viewBox="0 0 300 200"
				preserveAspectRatio="xMidYMid slice"
				style={{ position: 'absolute', top: 0, right: 0, opacity: 0.12 }}
			>
				<defs>
					<pattern id="grid" width="24" height="24" patternUnits="userSpaceOnUse">
						<circle cx="2" cy="2" r="1.5" fill="white" />
					</pattern>
				</defs>
				<rect width="100%" height="100%" fill="url(#grid)" />
			</svg>
			{/* Diagonal accent lines */}
			<svg
				width="100%"
				height="100%"
				viewBox="0 0 300 200"
				preserveAspectRatio="xMidYMid slice"
				style={{ position: 'absolute', top: 0, right: 0, opacity: 0.08 }}
			>
				<line x1="0" y1="200" x2="300" y2="0" stroke="white" strokeWidth="40" />
				<line x1="100" y1="200" x2="400" y2="0" stroke="white" strokeWidth="20" />
			</svg>
		</Box>
	)
}

// ─── Main Page ────────────────────────────────────────────────────────────────

export default function DashboardPage() {
	const { user } = useAuth()

	const now = new Date()
	const dateLabel = now.toLocaleDateString('en-GB', {
		weekday: 'long',
		day: 'numeric',
		month: 'long',
		year: 'numeric',
	})

	const greeting = (() => {
		const hour = now.getHours()
		if (hour < 12) return 'Good morning'
		if (hour < 17) return 'Good afternoon'
		return 'Good evening'
	})()

	return (
		<Box sx={{ maxWidth: 1280, mx: 'auto' }}>

			{/* ── Hero Banner ───────────────────────────────────────────────── */}
			<Paper
				elevation={0}
				sx={{
					position: 'relative',
					borderRadius: 4,
					overflow: 'hidden',
					background: 'linear-gradient(135deg, #0D47A1 0%, #1a237e 40%, #4A148C 100%)',
					p: { xs: 3, md: 5 },
					mb: 4,
					animation: `${fadeInUp} 0.6s ease forwards`,
					opacity: 0,
					// Subtle shimmer overlay
					'&::before': {
						content: '""',
						position: 'absolute',
						inset: 0,
						background:
							'linear-gradient(90deg, transparent 0%, rgba(255,255,255,0.04) 50%, transparent 100%)',
						backgroundSize: '200% 100%',
						animation: `${shimmer} 4s linear infinite`,
					},
				}}
			>
				<HeroDecoration />

				<Box sx={{ position: 'relative', zIndex: 1, maxWidth: { xs: '100%', md: '55%' } }}>
					<Chip
						label={dateLabel}
						size="small"
						sx={{
							mb: 2,
							bgcolor: 'rgba(255,255,255,0.15)',
							color: 'rgba(255,255,255,0.9)',
							fontWeight: 600,
							fontSize: '0.72rem',
							backdropFilter: 'blur(4px)',
							border: '1px solid rgba(255,255,255,0.2)',
						}}
					/>
					<Typography
						variant="h4"
						sx={{
							color: '#fff',
							fontWeight: 700,
							fontSize: { xs: '1.5rem', sm: '1.875rem', md: '2.125rem' },
							lineHeight: 1.2,
							letterSpacing: '-0.02em',
						}}
					>
						{greeting},{' '}
						<Box component="span" sx={{ color: 'rgba(255,255,255,0.9)' }}>
							{user?.displayName ?? 'there'}
						</Box>{' '}
						👋
					</Typography>
					<Typography
						variant="body1"
						sx={{
							mt: 1.5,
							color: 'rgba(255,255,255,0.72)',
							fontSize: { xs: '0.9rem', md: '1rem' },
							maxWidth: 440,
						}}
					>
						Here's what's happening in your CMS today. Everything looks healthy and up to date.
					</Typography>

					{/* Mini status badges */}
					<Stack direction="row" spacing={1} sx={{ mt: 3, flexWrap: 'wrap', gap: 1 }}>
						{STATUS_ITEMS.map((s) => (
							<Chip
								key={s.label}
								icon={
									<CheckCircleIcon
										sx={{ fontSize: '14px !important', color: '#69f0ae !important' }}
									/>
								}
								label={s.label}
								size="small"
								sx={{
									bgcolor: 'rgba(105,240,174,0.12)',
									color: 'rgba(255,255,255,0.85)',
									border: '1px solid rgba(105,240,174,0.25)',
									fontWeight: 600,
									fontSize: '0.72rem',
								}}
							/>
						))}
					</Stack>
				</Box>
			</Paper>

			{/* ── Stat Cards ────────────────────────────────────────────────── */}
			<Grid container spacing={3} sx={{ mb: 4 }}>
				{STAT_CARDS.map((card, i) => (
					<Grid key={card.label} size={{ xs: 12, sm: 6, lg: 3 }}>
						<AnimatedStatCard card={card} index={i} />
					</Grid>
				))}
			</Grid>

			{/* ── Quick Actions ─────────────────────────────────────────────── */}
			<Box sx={{ mb: 4 }}>
				<Typography
					variant="h6"
					sx={{ mb: 2, fontWeight: 700, color: 'text.primary', fontSize: '1rem' }}
				>
					Quick Actions
				</Typography>
				<Grid container spacing={3}>
					{QUICK_ACTIONS.map((action) => (
						<Grid key={action.title} size={{ xs: 12, sm: 4 }}>
							<QuickActionCard action={action} />
						</Grid>
					))}
				</Grid>
			</Box>

			{/* ── Activity + Status ─────────────────────────────────────────── */}
			<Grid container spacing={3}>

				{/* Recent Activity */}
				<Grid size={{ xs: 12, md: 8 }}>
					<Paper
						elevation={0}
						sx={{
							border: '1px solid',
							borderColor: 'divider',
							borderRadius: 3,
							overflow: 'hidden',
						}}
					>
						<Box
							sx={{
								px: 3,
								py: 2,
								borderBottom: '1px solid',
								borderColor: 'divider',
								display: 'flex',
								alignItems: 'center',
								gap: 1,
							}}
						>
							<ListAltIcon sx={{ color: 'primary.main', fontSize: 20 }} />
							<Typography variant="subtitle1" sx={{ fontWeight: 700, fontSize: '0.9rem' }}>
								Recent Activity
							</Typography>
						</Box>
						<List disablePadding>
							{ACTIVITY_ITEMS.map((item, idx) => (
								<Box key={item.id}>
									<ListItem
										alignItems="flex-start"
										sx={{
											px: 3,
											py: 1.75,
											transition: 'background 0.15s',
											'&:hover': { bgcolor: 'action.hover' },
										}}
									>
										<ListItemAvatar>
											<Avatar
												sx={{
													bgcolor: item.avatarColor,
													width: 36,
													height: 36,
													fontSize: '0.78rem',
													fontWeight: 700,
												}}
											>
												{item.initials}
											</Avatar>
										</ListItemAvatar>
										<ListItemText
											primary={
												<Typography
													component="span"
													variant="body2"
													sx={{ fontWeight: 600, color: 'text.primary', fontSize: '0.85rem' }}
												>
													{item.action}
												</Typography>
											}
											secondary={
												<>
													<Typography
														component="span"
														variant="caption"
														sx={{ color: 'text.secondary', display: 'block', mt: 0.25 }}
													>
														{item.detail}
													</Typography>
													<Typography
														component="span"
														variant="caption"
														sx={{
															color: 'text.disabled',
															fontStyle: 'italic',
															display: 'block',
															mt: 0.25,
														}}
													>
														{item.time}
													</Typography>
												</>
											}
										/>
									</ListItem>
									{idx < ACTIVITY_ITEMS.length - 1 && (
										<Divider variant="inset" component="li" />
									)}
								</Box>
							))}
						</List>
					</Paper>
				</Grid>

				{/* System Status */}
				<Grid size={{ xs: 12, md: 4 }}>
					<Paper
						elevation={0}
						sx={{
							border: '1px solid',
							borderColor: 'divider',
							borderRadius: 3,
							overflow: 'hidden',
							height: '100%',
						}}
					>
						<Box
							sx={{
								px: 3,
								py: 2,
								borderBottom: '1px solid',
								borderColor: 'divider',
								display: 'flex',
								alignItems: 'center',
								gap: 1,
							}}
						>
							<CheckCircleIcon sx={{ color: 'success.main', fontSize: 20 }} />
							<Typography variant="subtitle1" sx={{ fontWeight: 700, fontSize: '0.9rem' }}>
								System Status
							</Typography>
							<Chip
								label="All systems operational"
								size="small"
								sx={{
									ml: 'auto',
									fontSize: '0.68rem',
									fontWeight: 700,
									bgcolor: 'rgba(27, 94, 32, 0.10)',
									color: 'success.dark',
									height: 20,
								}}
							/>
						</Box>
						<Box sx={{ p: 3 }}>
							<Stack spacing={2.5}>
								{STATUS_ITEMS.map((item) => (
									<Box
										key={item.label}
										sx={{
											display: 'flex',
											alignItems: 'center',
											justifyContent: 'space-between',
										}}
									>
										<Stack direction="row" alignItems="center" spacing={1.5}>
											<Box
												sx={{
													width: 8,
													height: 8,
													borderRadius: '50%',
													bgcolor:
														item.status === 'Online'
															? 'success.main'
															: item.status === 'Degraded'
																? 'warning.main'
																: 'error.main',
													boxShadow:
														item.status === 'Online'
															? '0 0 0 3px rgba(27,94,32,0.20)'
															: 'none',
												}}
											/>
											<Typography
												variant="body2"
												sx={{ fontWeight: 600, color: 'text.primary', fontSize: '0.875rem' }}
											>
												{item.label}
											</Typography>
										</Stack>
										<Chip
											label={item.status}
											size="small"
											sx={{
												fontSize: '0.7rem',
												fontWeight: 700,
												height: 22,
												bgcolor:
													item.status === 'Online'
														? 'rgba(27,94,32,0.10)'
														: item.status === 'Degraded'
															? 'rgba(230,81,0,0.10)'
															: 'rgba(183,28,28,0.10)',
												color:
													item.status === 'Online'
														? 'success.dark'
														: item.status === 'Degraded'
															? 'warning.dark'
															: 'error.dark',
											}}
										/>
									</Box>
								))}
							</Stack>

							<Divider sx={{ my: 3 }} />

							{/* Uptime block */}
							<Box>
								<Typography
									variant="caption"
									sx={{ color: 'text.disabled', fontWeight: 600, textTransform: 'uppercase', letterSpacing: '0.08em' }}
								>
									Uptime (30 days)
								</Typography>
								<Stack spacing={1} sx={{ mt: 1.5 }}>
									{[
										{ label: 'API', pct: 99.98 },
										{ label: 'DB', pct: 99.95 },
										{ label: 'Storage', pct: 100 },
									].map((u) => (
										<Box key={u.label}>
											<Stack direction="row" justifyContent="space-between" sx={{ mb: 0.5 }}>
												<Typography variant="caption" sx={{ color: 'text.secondary', fontWeight: 600 }}>
													{u.label}
												</Typography>
												<Typography variant="caption" sx={{ color: 'success.dark', fontWeight: 700 }}>
													{u.pct}%
												</Typography>
											</Stack>
											<Box
												sx={{
													height: 4,
													borderRadius: 2,
													bgcolor: 'rgba(27,94,32,0.10)',
													overflow: 'hidden',
												}}
											>
												<Box
													sx={{
														height: '100%',
														width: `${u.pct}%`,
														bgcolor: 'success.main',
														borderRadius: 2,
														transition: 'width 1s ease',
													}}
												/>
											</Box>
										</Box>
									))}
								</Stack>
							</Box>
						</Box>
					</Paper>
				</Grid>

			</Grid>
		</Box>
	)
}
