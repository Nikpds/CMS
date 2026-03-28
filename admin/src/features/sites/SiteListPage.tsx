import { useState } from 'react'
import {
	Box, Button, Chip, CircularProgress, Dialog, DialogActions, DialogContent,
	DialogTitle, FormControlLabel, IconButton, InputAdornment, Paper, Switch,
	Table, TableBody, TableCell, TableContainer, TableHead, TablePagination,
	TableRow, TextField, Tooltip, Typography,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import DeleteIcon from '@mui/icons-material/Delete'
import EditIcon from '@mui/icons-material/Edit'
import GroupIcon from '@mui/icons-material/Group'
import SearchIcon from '@mui/icons-material/Search'
import ContentCopyIcon from '@mui/icons-material/ContentCopy'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm, Controller } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { sitesApi, type SiteDto } from '@/api/sitesApi'
import { useSnackbar } from 'notistack'
import { Link as RouterLink } from 'react-router-dom'
import SiteUsersDialog from './SiteUsersDialog'

const createSchema = z.object({
		name: z.string().min(1, 'Name is required'),
		slug: z.string().min(1, 'Slug is required').regex(/^[a-z0-9-]+$/, 'Lowercase letters, numbers and hyphens only'),
		defaultLanguage: z.string().min(2, 'Language code required'),
})
type CreateForm = z.infer<typeof createSchema>

const editSchema = z.object({
		name: z.string().min(1, 'Name is required'),
		defaultLanguage: z.string().min(2, 'Language code required'),
		isActive: z.boolean(),
})
type EditForm = z.infer<typeof editSchema>

export default function SiteListPage() {
	const qc = useQueryClient()
	const { enqueueSnackbar } = useSnackbar()
	const [page, setPage] = useState(0)
	const [search, setSearch] = useState('')
	const [createOpen, setCreateOpen] = useState(false)
	const [editSite, setEditSite] = useState<SiteDto | null>(null)
	const [usersSite, setUsersSite] = useState<SiteDto | null>(null)

	const { data, isLoading } = useQuery({
			queryKey: ['sites', page, search],
			queryFn: () => sitesApi.list(page + 1, 10, search),
	})

const createMutation = useMutation({
		mutationFn: sitesApi.create,
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['sites'] })
			enqueueSnackbar('Site created', { variant: 'success' })
			setCreateOpen(false)
		},
	onError: () => enqueueSnackbar('Failed to create site', { variant: 'error' }),
})

const deleteMutation = useMutation({
		mutationFn: sitesApi.delete,
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['sites'] })
			enqueueSnackbar('Site deleted', { variant: 'success' })
		},
	onError: () => enqueueSnackbar('Failed to delete site', { variant: 'error' }),
})

const updateMutation = useMutation({
		mutationFn: ({ id, data }: { id: string; data: EditForm }) => sitesApi.update(id, data),
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['sites'] })
			enqueueSnackbar('Site updated', { variant: 'success' })
			setEditSite(null)
		},
	onError: () => enqueueSnackbar('Failed to update site', { variant: 'error' }),
})

const regenMutation = useMutation({
		mutationFn: (id: string) => sitesApi.regenerateApiKey(id),
		onSuccess: (updated) => {
			qc.invalidateQueries({ queryKey: ['sites'] })
			setEditSite(updated)
			enqueueSnackbar('API key regenerated', { variant: 'success' })
		},
	onError: () => enqueueSnackbar('Failed to regenerate API key', { variant: 'error' }),
})

const createForm = useForm<CreateForm>({
		resolver: zodResolver(createSchema),
		defaultValues: { defaultLanguage: 'en' },
})

const editForm = useForm<EditForm>({
		resolver: zodResolver(editSchema),
})

const openEdit = (site: SiteDto) => {
	setEditSite(site)
	editForm.reset({ name: site.name, defaultLanguage: site.defaultLanguage, isActive: site.isActive })
}

const onCreateSubmit = (values: CreateForm) => createMutation.mutate(values)
const onEditSubmit = (values: EditForm) => {
	if (!editSite) return
	updateMutation.mutate({ id: editSite.id, data: values })
}

return (
	<Box>
	<Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
	<Typography variant="h5" fontWeight={600}>Sites</Typography>
	<Button variant="contained" startIcon={<AddIcon />} onClick={() => { createForm.reset(); setCreateOpen(true) }}>
	New Site
	</Button>
	</Box>

	<TextField
	size="small"
	placeholder="Search sites…"
	value={search}
	onChange={e => { setSearch(e.target.value); setPage(0) }}
	InputProps={{ startAdornment: <InputAdornment position="start"><SearchIcon fontSize="small" /></InputAdornment> }}
	sx={{ mb: 2, width: 300 }}
	/>

	<TableContainer component={Paper}>
	<Table size="small">
	<TableHead>
	<TableRow>
	<TableCell>Name</TableCell>
	<TableCell>Slug</TableCell>
	<TableCell>Language</TableCell>
	<TableCell>Status</TableCell>
	<TableCell align="right">Actions</TableCell>
	</TableRow>
	</TableHead>
	<TableBody>
	{isLoading ? (
			<TableRow><TableCell colSpan={5} align="center"><CircularProgress size={24} /></TableCell></TableRow>
		) : data?.items.map(site => (
			<TableRow key={site.id} hover>
			<TableCell>
			<RouterLink to={`/sites/${site.id}/pages`} style={{ textDecoration: 'none', color: 'inherit', fontWeight: 500 }}>
			{site.name}
			</RouterLink>
			</TableCell>
			<TableCell><code>{site.slug}</code></TableCell>
			<TableCell>{site.defaultLanguage}</TableCell>
			<TableCell>
			<Chip label={site.isActive ? 'Active' : 'Inactive'} color={site.isActive ? 'success' : 'default'} size="small" />
			</TableCell>
			<TableCell align="right">
			<Tooltip title="Edit site">
			<IconButton size="small" onClick={() => openEdit(site)}>
			<EditIcon fontSize="small" />
			</IconButton>
			</Tooltip>
			<Tooltip title="Manage users">
			<IconButton size="small" onClick={() => setUsersSite(site)}>
			<GroupIcon fontSize="small" />
			</IconButton>
			</Tooltip>
			<Tooltip title="Delete site">
			<IconButton size="small" color="error" onClick={() => deleteMutation.mutate(site.id)}>
			<DeleteIcon fontSize="small" />
			</IconButton>
			</Tooltip>
			</TableCell>
			</TableRow>
))}
</TableBody>
</Table>
</TableContainer>

{data && (
		<TablePagination
		component="div"
		count={data.totalCount}
		page={page}
		onPageChange={(_, p) => setPage(p)}
		rowsPerPage={10}
		rowsPerPageOptions={[10]}
		/>
)}

{/* Create Dialog */}
<Dialog open={createOpen} onClose={() => setCreateOpen(false)} maxWidth="xs" fullWidth>
<form onSubmit={createForm.handleSubmit(onCreateSubmit)}>
<DialogTitle>Create Site</DialogTitle>
<DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
<TextField label="Name" {...createForm.register('name')} error={!!createForm.formState.errors.name} helperText={createForm.formState.errors.name?.message} fullWidth />
<TextField label="Slug" {...createForm.register('slug')} error={!!createForm.formState.errors.slug} helperText={createForm.formState.errors.slug?.message} fullWidth />
<TextField label="Default Language" {...createForm.register('defaultLanguage')} error={!!createForm.formState.errors.defaultLanguage} helperText={createForm.formState.errors.defaultLanguage?.message} fullWidth />
</DialogContent>
<DialogActions>
<Button onClick={() => setCreateOpen(false)}>Cancel</Button>
<Button type="submit" variant="contained" disabled={createMutation.isPending}>Create</Button>
</DialogActions>
</form>
</Dialog>

{/* Edit Dialog */}
<Dialog open={!!editSite} onClose={() => setEditSite(null)} maxWidth="sm" fullWidth>
<form onSubmit={editForm.handleSubmit(onEditSubmit)}>
<DialogTitle>Edit Site</DialogTitle>
<DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
<TextField label="Name" {...editForm.register('name')} error={!!editForm.formState.errors.name} helperText={editForm.formState.errors.name?.message} fullWidth />
<TextField label="Default Language" {...editForm.register('defaultLanguage')} error={!!editForm.formState.errors.defaultLanguage} helperText={editForm.formState.errors.defaultLanguage?.message} fullWidth />
<Controller
name="isActive"
control={editForm.control}
render={({ field }) => (
		<FormControlLabel
		control={<Switch checked={field.value} onChange={e => field.onChange(e.target.checked)} />}
		label="Active"
		/>
)}
/>
{editSite && (
		<Box>
		<Typography variant="caption" color="text.secondary">API Key</Typography>
		<Box display="flex" alignItems="center" gap={1} mt={0.5}>
		<TextField
		value={editSite.apiKey}
		size="small"
		fullWidth
		InputProps={{ readOnly: true, sx: { fontFamily: 'monospace', fontSize: '0.75rem' } }}
		/>
		<Tooltip title="Copy API key">
		<IconButton size="small" onClick={() => { navigator.clipboard.writeText(editSite.apiKey); enqueueSnackbar('API key copied', { variant: 'info' }) }}>
		<ContentCopyIcon fontSize="small" />
		</IconButton>
		</Tooltip>
		<Button size="small" variant="outlined" onClick={() => regenMutation.mutate(editSite.id)} disabled={regenMutation.isPending}>
		Regenerate
		</Button>
		</Box>
		</Box>
)}
</DialogContent>
<DialogActions>
<Button onClick={() => setEditSite(null)}>Cancel</Button>
<Button type="submit" variant="contained" disabled={updateMutation.isPending}>Save</Button>
</DialogActions>
</form>
</Dialog>

{/* Manage Users Dialog */}
{usersSite && (
		<SiteUsersDialog
		siteId={usersSite.id}
		siteName={usersSite.name}
		open={!!usersSite}
		onClose={() => setUsersSite(null)}
		/>
)}
</Box>
)
}
