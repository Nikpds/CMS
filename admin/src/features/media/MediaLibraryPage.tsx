import { useRef, useState } from 'react'
import {
	Box, Button, Card, CardActions, CardMedia, CircularProgress, Grid,
	IconButton, MenuItem, Pagination, TextField, Typography,
} from '@mui/material'
import CloudUploadIcon from '@mui/icons-material/CloudUpload'
import DeleteIcon from '@mui/icons-material/Delete'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { mediaApi } from '@/api/mediaApi'
import { sitesApi } from '@/api/sitesApi'
import { useSnackbar } from 'notistack'

export default function MediaLibraryPage() {
	const qc = useQueryClient()
	const { enqueueSnackbar } = useSnackbar()
	const fileRef = useRef<HTMLInputElement>(null)
	const [siteId, setSiteId] = useState('')
	const [page, setPage] = useState(1)
	const [isDragging, setIsDragging] = useState(false)

	const { data: sites } = useQuery({
			queryKey: ['sites-all'],
			queryFn: () => sitesApi.list(1, 100),
	})

const { data, isLoading } = useQuery({
		queryKey: ['media', siteId, page],
		queryFn: () => mediaApi.list(siteId, page),
		enabled: !!siteId,
})

const uploadMutation = useMutation({
		mutationFn: (file: File) => mediaApi.upload(siteId, file),
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['media', siteId] })
			enqueueSnackbar('File uploaded', { variant: 'success' })
		},
	onError: () => enqueueSnackbar('Upload failed', { variant: 'error' }),
})

const deleteMutation = useMutation({
		mutationFn: mediaApi.delete,
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['media', siteId] })
			enqueueSnackbar('File deleted', { variant: 'success' })
		},
	onError: () => enqueueSnackbar('Delete failed', { variant: 'error' }),
})

const handleFileChange = (e: React.ChangeEvent<HTMLInputElement>) => {
	const file = e.target.files?.[0]
	if (file) uploadMutation.mutate(file)
	e.target.value = ''
}

const handleDragOver = (e: React.DragEvent) => {
	e.preventDefault()
	if (siteId) setIsDragging(true)
}

const handleDragLeave = () => setIsDragging(false)

const handleDrop = (e: React.DragEvent) => {
	e.preventDefault()
	setIsDragging(false)
	if (!siteId) return
	const file = e.dataTransfer.files?.[0]
	if (file) uploadMutation.mutate(file)
}

const totalPages = data ? Math.ceil(data.totalCount / 24) : 0

return (
	<Box
	onDragOver={handleDragOver}
	onDragLeave={handleDragLeave}
	onDrop={handleDrop}
	sx={{ position: 'relative', minHeight: 400 }}
	>
	{isDragging && (
			<Box
			sx={{
					position: 'absolute', inset: 0, zIndex: 10,
					bgcolor: 'primary.light', opacity: 0.85,
					display: 'flex', alignItems: 'center', justifyContent: 'center',
					border: '3px dashed', borderColor: 'primary.main', borderRadius: 2,
					pointerEvents: 'none',
			}}
	>
	<Typography variant="h6" color="primary.contrastText">Drop files here</Typography>
	</Box>
)}

<Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
<Typography variant="h5" fontWeight={600}>Media Library</Typography>
<Button
variant="contained"
startIcon={<CloudUploadIcon />}
onClick={() => fileRef.current?.click()}
disabled={!siteId || uploadMutation.isPending}
>
Upload
</Button>
<input ref={fileRef} type="file" hidden accept="image/*,application/pdf" onChange={handleFileChange} />
</Box>

<TextField
select
size="small"
label="Site"
value={siteId}
onChange={e => { setSiteId(e.target.value); setPage(1) }}
sx={{ mb: 3, minWidth: 220 }}
>
{sites?.items.map(s => (
			<MenuItem key={s.id} value={s.id}>{s.name}</MenuItem>
))}
</TextField>

{!siteId && (
		<Typography color="text.secondary">Select a site to browse its media.</Typography>
)}

{isLoading && <CircularProgress />}

<Grid container spacing={2}>
{data?.items.map(asset => (
			<Grid key={asset.id}>
			<Card sx={{ width: 180 }}>
			{asset.mimeType.startsWith('image/') ? (
					<CardMedia
					component="img"
					height="120"
					image={mediaApi.getUrl(asset.id)}
					alt={asset.altText ?? asset.fileName}
					sx={{ objectFit: 'cover' }}
					/>
				) : (
				<Box height={120} display="flex" alignItems="center" justifyContent="center" bgcolor="grey.100">
				<Typography variant="caption">{asset.mimeType}</Typography>
				</Box>
		)}
<CardActions sx={{ justifyContent: 'space-between', px: 1, py: 0.5 }}>
<Typography variant="caption" noWrap sx={{ maxWidth: 120 }}>{asset.fileName}</Typography>
<IconButton size="small" color="error" onClick={() => deleteMutation.mutate(asset.id)}>
<DeleteIcon fontSize="small" />
</IconButton>
</CardActions>
</Card>
</Grid>
))}
</Grid>

{totalPages > 1 && (
		<Box display="flex" justifyContent="center" mt={3}>
		<Pagination count={totalPages} page={page} onChange={(_, p) => setPage(p)} />
		</Box>
)}
</Box>
)
}
