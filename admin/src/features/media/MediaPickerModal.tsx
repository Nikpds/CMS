import {
	Box, Card, CardActionArea, CardMedia, CircularProgress, Dialog,
	DialogContent, DialogTitle, Grid, IconButton, Pagination, Typography,
} from '@mui/material'
import CloseIcon from '@mui/icons-material/Close'
import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { mediaApi, type MediaAssetDto } from '@/api/mediaApi'

interface Props {
	siteId: string
	open: boolean
	onClose: () => void
	onSelect: (asset: MediaAssetDto) => void
}

export default function MediaPickerModal({ siteId, open, onClose, onSelect }: Props) {
	const [page, setPage] = useState(1)

	const { data, isLoading } = useQuery({
			queryKey: ['media-picker', siteId, page],
			queryFn: () => mediaApi.list(siteId, page, 24),
			enabled: open && !!siteId,
	})

const totalPages = data ? Math.ceil(data.totalCount / 24) : 0

return (
	<Dialog open={open} onClose={onClose} maxWidth="md" fullWidth>
	<DialogTitle sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
	Pick Media
	<IconButton size="small" onClick={onClose}><CloseIcon /></IconButton>
	</DialogTitle>
	<DialogContent>
	{isLoading && <Box display="flex" justifyContent="center" py={4}><CircularProgress /></Box>}
	{!isLoading && data?.items.length === 0 && (
			<Typography color="text.secondary">No media assets found.</Typography>
	)}
<Grid container spacing={2}>
{data?.items.map(asset => (
			<Grid key={asset.id}>
			<Card sx={{ width: 160, cursor: 'pointer' }}>
			<CardActionArea onClick={() => onSelect(asset)}>
			{asset.mimeType.startsWith('image/') ? (
					<CardMedia
					component="img"
					height="100"
					image={mediaApi.getUrl(asset.id)}
					alt={asset.altText ?? asset.fileName}
					sx={{ objectFit: 'cover' }}
					/>
				) : (
				<Box height={100} display="flex" alignItems="center" justifyContent="center" bgcolor="grey.100">
				<Typography variant="caption">{asset.mimeType}</Typography>
				</Box>
		)}
<Box px={1} py={0.5}>
<Typography variant="caption" noWrap display="block">{asset.fileName}</Typography>
</Box>
</CardActionArea>
</Card>
</Grid>
))}
</Grid>
{totalPages > 1 && (
		<Box display="flex" justifyContent="center" mt={2}>
		<Pagination count={totalPages} page={page} onChange={(_, p) => setPage(p)} />
		</Box>
)}
</DialogContent>
</Dialog>
)
}
