import DashboardIcon from '@mui/icons-material/Dashboard';
import ImageIcon from '@mui/icons-material/Image';
import LogoutIcon from '@mui/icons-material/Logout';
import PeopleIcon from '@mui/icons-material/People';
import WebIcon from '@mui/icons-material/Web';
import {
	AppBar,
	Avatar,
	Box,
	Divider,
	Drawer,
	IconButton,
	List,
	ListItem,
	ListItemButton,
	ListItemIcon,
	ListItemText,
	Toolbar,
	Tooltip,
	Typography,
} from '@mui/material';
import type { ReactNode } from 'react';
import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../../features/auth/useAuth';

const DRAWER_WIDTH = 240;

interface NavItem {
	label: string;
	path: string;
	icon: ReactNode;
	superAdminOnly?: boolean;
}

const navItems: NavItem[] = [
	{ label: 'Dashboard', path: '/', icon: <DashboardIcon /> },
	{ label: 'Sites', path: '/sites', icon: <WebIcon /> },
	{ label: 'Media', path: '/media', icon: <ImageIcon /> },
	{ label: 'Users', path: '/users', icon: <PeopleIcon />, superAdminOnly: true },
];

interface AppShellProps {
	children: ReactNode;
}

export function AppShell({ children }: AppShellProps) {
	const { user, logout } = useAuth();
	const navigate = useNavigate();

	const handleLogout = async () => {
		await logout();
		navigate('/login', { replace: true });
	};

	const visibleItems = navItems.filter(
		item => !item.superAdminOnly || user?.role === 'SuperAdmin',
	);

	return (
		<Box sx={{ display: 'flex', minHeight: '100vh' }}>
			<AppBar
				position="fixed"
				sx={{ zIndex: theme => theme.zIndex.drawer + 1 }}
			>
				<Toolbar sx={{ justifyContent: 'space-between' }}>
					<Typography variant="h6" noWrap>
						CMS Admin
					</Typography>
					<Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
						<Typography variant="body2">{user?.displayName}</Typography>
						<Tooltip title="Logout">
							<IconButton color="inherit" onClick={handleLogout} aria-label="logout">
								<LogoutIcon />
							</IconButton>
						</Tooltip>
					</Box>
				</Toolbar>
			</AppBar>

			<Drawer
				variant="permanent"
				sx={{
					width: DRAWER_WIDTH,
					flexShrink: 0,
					'& .MuiDrawer-paper': {
						width: DRAWER_WIDTH,
						boxSizing: 'border-box',
					},
				}}
			>
				<Toolbar />
				<Box sx={{ overflow: 'auto', display: 'flex', flexDirection: 'column', height: '100%' }}>
					<List>
						{visibleItems.map(item => (
							<ListItem key={item.path} disablePadding>
								<ListItemButton
									component={NavLink}
									to={item.path}
									end={item.path === '/'}
									sx={{
										'&.active': {
											bgcolor: 'action.selected',
											fontWeight: 'bold',
										},
									}}
								>
									<ListItemIcon>{item.icon}</ListItemIcon>
									<ListItemText primary={item.label} />
								</ListItemButton>
							</ListItem>
						))}
					</List>
					<Box sx={{ flexGrow: 1 }} />
					<Divider />
					<List>
						<ListItem disablePadding>
							<ListItemButton>
								<ListItemIcon>
									<Avatar sx={{ width: 28, height: 28, fontSize: 14 }}>
										{user?.displayName?.charAt(0).toUpperCase()}
									</Avatar>
								</ListItemIcon>
								<ListItemText
									primary={user?.displayName}
									secondary={user?.role}
									primaryTypographyProps={{ variant: 'body2' }}
									secondaryTypographyProps={{ variant: 'caption' }}
								/>
							</ListItemButton>
						</ListItem>
					</List>
				</Box>
			</Drawer>

			<Box component="main" sx={{ flexGrow: 1, p: 3 }}>
				<Toolbar />
				{children}
			</Box>
		</Box>
	);
}
