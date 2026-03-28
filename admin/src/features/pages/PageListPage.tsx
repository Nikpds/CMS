import { useState } from 'react'
import {
	Box, Button, Chip, CircularProgress, Dialog, DialogActions, DialogContent,
	DialogTitle, IconButton, InputAdornment, Paper, Table, TableBody,
	TableCell, TableContainer, TableHead, TablePagination, TableRow, TextField,
	Tooltip, Typography,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import DeleteIcon from '@mui/icons-material/Delete'
import EditIcon from '@mui/icons-material/Edit'
import SearchIcon from '@mui/icons-material/Search'
import ArrowBackIcon from '@mui/icons-material/ArrowBack'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { useParams, useNavigate, Link as RouterLink } from 'react-router-dom'
import { pagesApi } from '@/api/pagesApi'
import { sitesApi } from '@/api/sitesApi'
import { useSnackbar } from 'notistack'

const createSchema = z.object({
	title: z.string().min(1, 'Title is required'),
	slug: z.string().min(1, 'Slug is required').regex(/^[a-z0-9-]+$/, 'Lowercase letters, numbers and hyphens only'),
	sortOrder: z.number().int().min(0),
})
type CreateForm = z.infer<typeof createSchema>

function slugify(title: string): string {
	return title.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '')
}

export default function PageListPage() {
	const { siteId = '' } = useParams<{ siteId: string }>()
	const navigate = useNavigate()
	const qc = useQueryClient()
	const { enqueueSnackbar } = useSnackbar()
	const [page, setPage] = useState(0)
	const [search, setSearch] = useState('')
	const [createOpen, setCreateOpen] = useState(false)

	const { data: site } = useQuery({
		queryKey: ['sites', siteId],
		queryFn: () => sitesApi.get(siteId),
		enabled: !!siteId,
	})

	const { data, isLoading } = useQuery({
		queryKey: ['pages', siteId, page, search],
		queryFn: () => pagesApi.list(siteId, search || undefined, page + 1, 20),
		enabled: !!siteId,
	})

	const createMutation = useMutation({
		mutationFn: (values: CreateForm) => pagesApi.create(siteId, values),
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['pages', siteId] })
			enqueueSnackbar('Page created', { variant: 'success' })
			setCreateOpen(false)
		},
		onError: () => enqueueSnackbar('Failed to create page', { variant: 'error' }),
	})

	const deleteMutation = useMutation({
		mutationFn: (id: string) => pagesApi.delete(siteId, id),
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['pages', siteId] })
			enqueueSnackbar('Page deleted', { variant: 'success' })
		},
		onError: () => enqueueSnackbar('Failed to delete page', { variant: 'error' }),
	})

	const { register, handleSubmit, reset, setValue, watch, formState: { errors } } = useForm<CreateForm>({
		resolver: zodResolver(createSchema),
		defaultValues: { sortOrder: 0 },
	})

	const titleValue = watch('title')

	const onTitleBlur = () => {
		if (titleValue) setValue('slug', slugify(titleValue))
	}

	const onSubmit = (values: CreateForm) => createMutation.mutate(values)

	return (
		<Box>
			<Box display="flex" alignItems="center" gap={1} mb={2}>
				<IconButton component={RouterLink} to="/sites" size="small">
					<ArrowBackIcon />
				</IconButton>
				<Typography variant="h5" fontWeight={600}>
					Pages {site ? `— ${site.name}` : ''}
				</Typography>
				<Box flex={1} />
				<Button variant="contained" startIcon={<AddIcon />} onClick={() => { reset({ sortOrder: 0 }); setCreateOpen(true) }}>
					New Page
				</Button>
			</Box>

			<TextField
				size="small"
				placeholder="Search pages…"
				value={search}
				onChange={e => { setSearch(e.target.value); setPage(0) }}
				InputProps={{ startAdornment: <InputAdornment position="start"><SearchIcon fontSize="small" /></InputAdornment> }}
				sx={{ mb: 2, width: 300 }}
			/>

			<TableContainer component={Paper}>
				<Table size="small">
					<TableHead>
						<TableRow>
							<TableCell>Title</TableCell>
							<TableCell>Slug</TableCell>
							<TableCell>Published</TableCell>
							<TableCell>Sort Order</TableCell>
							<TableCell align="right">Actions</TableCell>
						</TableRow>
					</TableHead>
					<TableBody>
						{isLoading ? (
							<TableRow><TableCell colSpan={5} align="center"><CircularProgress size={24} /></TableCell></TableRow>
						) : data?.items.map(p => (
							<TableRow key={p.id} hover>
								<TableCell>{p.title}</TableCell>
								<TableCell><code>{p.slug}</code></TableCell>
								<TableCell>
									<Chip label={p.isPublished ? 'Published' : 'Draft'} color={p.isPublished ? 'success' : 'default'} size="small" />
								</TableCell>
								<TableCell>{p.sortOrder}</TableCell>
								<TableCell align="right">
									<Tooltip title="Edit page">
										<IconButton size="small" onClick={() => navigate(`/sites/${siteId}/pages/${p.id}/edit`)}>
											<EditIcon fontSize="small" />
										</IconButton>
									</Tooltip>
									<Tooltip title="Delete page">
										<IconButton size="small" color="error" onClick={() => deleteMutation.mutate(p.id)}>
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
					rowsPerPage={20}
					rowsPerPageOptions={[20]}
				/>
			)}

			<Dialog open={createOpen} onClose={() => setCreateOpen(false)} maxWidth="xs" fullWidth>
				<form onSubmit={handleSubmit(onSubmit)}>
					<DialogTitle>New Page</DialogTitle>
					<DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
						<TextField
							label="Title"
							{...register('title')}
							onBlur={onTitleBlur}
							error={!!errors.title}
							helperText={errors.title?.message}
							fullWidth
						/>
						<TextField
							label="Slug"
							{...register('slug')}
							error={!!errors.slug}
							helperText={errors.slug?.message}
							fullWidth
						/>
						<TextField
							label="Sort Order"
							type="number"
							{...register('sortOrder', { valueAsNumber: true })}
							error={!!errors.sortOrder}
							helperText={errors.sortOrder?.message}
							fullWidth
						/>
					</DialogContent>
					<DialogActions>
						<Button onClick={() => setCreateOpen(false)}>Cancel</Button>
						<Button type="submit" variant="contained" disabled={createMutation.isPending}>Create</Button>
					</DialogActions>
				</form>
			</Dialog>
		</Box>
	)
}
