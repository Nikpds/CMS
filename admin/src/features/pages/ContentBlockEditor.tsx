import { useState } from 'react'
import { Box, Button, TextField, Chip } from '@mui/material'
import ImageIcon from '@mui/icons-material/Image'
import type { ContentType } from '@/api/contentBlocksApi'
import MediaPickerModal from '@/features/media/MediaPickerModal'
import { mediaApi } from '@/api/mediaApi'
import type { MediaAssetDto } from '@/api/mediaApi'

interface Props {
	blockKey: string
	contentType: ContentType
	value: string | null
	siteId: string
	onChange: (value: string) => void
}

export default function ContentBlockEditor({ blockKey, contentType, value, siteId, onChange }: Props) {
	const [pickerOpen, setPickerOpen] = useState(false)

	const handleMediaSelect = (asset: MediaAssetDto) => {
		onChange(mediaApi.getUrl(asset.id))
		setPickerOpen(false)
	}

const renderInput = () => {
	switch (contentType) {
		case 'Text':
		return <TextField label={blockKey} value={value ?? ''} onChange={e => onChange(e.target.value)} size="small" fullWidth />
		case 'RichText':
		return <TextField label={blockKey} value={value ?? ''} onChange={e => onChange(e.target.value)} size="small" fullWidth multiline rows={4} />
		case 'Html':
		return <TextField label={blockKey} value={value ?? ''} onChange={e => onChange(e.target.value)} size="small" fullWidth multiline rows={6} InputProps={{ sx: { fontFamily: 'monospace', fontSize: '0.8rem' } }} />
		case 'Link':
		return <TextField label={blockKey} value={value ?? ''} onChange={e => onChange(e.target.value)} size="small" fullWidth />
		case 'Image':
		return (
			<Box display="flex" gap={1} alignItems="flex-start">
			<TextField label={blockKey} value={value ?? ''} onChange={e => onChange(e.target.value)} size="small" sx={{ flex: 1 }} />
			<Button variant="outlined" size="small" startIcon={<ImageIcon />} onClick={() => setPickerOpen(true)} sx={{ mt: 0.5, whiteSpace: 'nowrap' }}>
			Pick Media
			</Button>
			{pickerOpen && (
					<MediaPickerModal
					siteId={siteId}
					open={pickerOpen}
					onClose={() => setPickerOpen(false)}
					onSelect={handleMediaSelect}
					/>
			)}
	</Box>
)
default:
return <TextField label={blockKey} value={value ?? ''} onChange={e => onChange(e.target.value)} size="small" fullWidth />
}
}

return (
	<Box display="flex" alignItems="flex-start" gap={1} py={0.5}>
	<Chip label={contentType} size="small" variant="outlined" sx={{ mt: 1, minWidth: 72 }} />
	<Box flex={1}>{renderInput()}</Box>
	</Box>
)
}
