import { createTheme } from '@mui/material/styles'

const theme = createTheme({
	palette: {
		primary: {
			main: '#0D47A1',
			light: '#5472D3',
			dark: '#002171',
			contrastText: '#FFFFFF',
		},
		secondary: {
			main: '#4A148C',
			light: '#7C43BD',
			dark: '#12005E',
			contrastText: '#FFFFFF',
		},
		error: {
			main: '#B71C1C',
			contrastText: '#FFFFFF',
		},
		warning: {
			main: '#E65100',
			contrastText: '#FFFFFF',
		},
		info: {
			main: '#01579B',
			contrastText: '#FFFFFF',
		},
		success: {
			main: '#1B5E20',
			contrastText: '#FFFFFF',
		},
		text: {
			primary: '#1A1A2E',
			secondary: '#3D3D5C',
			disabled: '#6E6E8A',
		},
		background: {
			default: '#F0F2F5',
			paper: '#FFFFFF',
		},
		divider: '#C5C9D4',
	},

	typography: {
		fontFamily: '"Inter", "Segoe UI", Roboto, Arial, sans-serif',
		h5: { fontWeight: 700 },
		h6: { fontWeight: 600 },
		subtitle1: { fontWeight: 600 },
		body2: { color: '#3D3D5C' },
	},

	shape: { borderRadius: 8 },

	components: {
		MuiAppBar: {
			styleOverrides: {
				root: {
					backgroundColor: '#0D47A1',
					color: '#FFFFFF',
				},
			},
		},
		MuiDrawer: {
			styleOverrides: {
				paper: {
					backgroundColor: '#0A2756',
					color: '#E8EAF6',
					borderRight: 'none',
				},
			},
		},
		MuiListItemButton: {
			styleOverrides: {
				root: {
					color: '#C5CAE9',
					borderRadius: 6,
					margin: '2px 8px',
					'& .MuiListItemIcon-root': { color: '#9FA8DA', minWidth: 40 },
					'&:hover': {
						backgroundColor: 'rgba(255,255,255,0.08)',
						color: '#FFFFFF',
						'& .MuiListItemIcon-root': { color: '#FFFFFF' },
					},
					'&.active': {
						backgroundColor: 'rgba(255,255,255,0.15)',
						color: '#FFFFFF',
						fontWeight: 700,
						'& .MuiListItemIcon-root': { color: '#FFFFFF' },
					},
				},
			},
		},
		MuiListItemText: {
			styleOverrides: {
				primary: { fontSize: '0.875rem', fontWeight: 500 },
			},
		},
		MuiButton: {
			styleOverrides: {
				root: { textTransform: 'none', fontWeight: 600 },
			},
		},
		MuiTableHead: {
			styleOverrides: {
				root: {
					'& .MuiTableCell-head': {
						backgroundColor: '#E8EAF6',
						color: '#1A1A2E',
						fontWeight: 700,
						fontSize: '0.8rem',
						textTransform: 'uppercase',
						letterSpacing: '0.05em',
					},
				},
			},
		},
		MuiTableRow: {
			styleOverrides: {
				root: {
					'&:hover': { backgroundColor: '#F5F6FA' },
					'&:last-child td': { borderBottom: 0 },
				},
			},
		},
		MuiChip: {
			styleOverrides: {
				root: { fontWeight: 600 },
			},
		},
		MuiPaper: {
			styleOverrides: {
				root: { backgroundImage: 'none' },
			},
		},
	},
})

export default theme
