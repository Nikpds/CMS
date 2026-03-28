import { Box, Button, Card, CardContent, CardHeader, IconButton, TextField, Tooltip, Typography } from '@mui/material'
import DeleteIcon from '@mui/icons-material/Delete'
import AddIcon from '@mui/icons-material/Add'
import type { SectionDto } from '@/api/sectionsApi'
import type { ContentBlockDto, ContentBlockUpsertItem, ContentType } from '@/api/contentBlocksApi'
import ContentBlockEditor from './ContentBlockEditor'

interface Props {
	section: SectionDto
	blocks: ContentBlockDto[]
	siteId: string
	onSectionLabelChange: (sectionId: string, label: string) => void
	onBlockValueChange: (sectionId: string, key: string, value: string) => void
	onAddBlock: (sectionId: string) => void
	onDeleteSection: (sectionId: string) => void
	pendingBlocks: Record<string, ContentBlockUpsertItem>
}

export default function SectionEditor({
		section,
		blocks,
		siteId,
		onSectionLabelChange,
		onBlockValueChange,
		onAddBlock,
		onDeleteSection,
		pendingBlocks,
	}: Props) {
// Merge persisted blocks with any pending (new) ones
const allBlockKeys = new Set([...blocks.map(b => b.key), ...Object.keys(pendingBlocks)])
const mergedBlocks = Array.from(allBlockKeys).map(key => {
		const persisted = blocks.find(b => b.key === key)
		const pending = pendingBlocks[key]
		return {
			key,
			contentType: (pending?.contentType ?? persisted?.contentType ?? 'Text') as ContentType,
			value: pending?.value ?? persisted?.value ?? null,
			sortOrder: pending?.sortOrder ?? persisted?.sortOrder ?? 0,
		}
}).sort((a, b) => a.sortOrder - b.sortOrder)

return (
	<Card variant="outlined" sx={{ mb: 2 }}>
	<CardHeader
	title={
		<Box display="flex" alignItems="center" gap={1}>
		<TextField
		size="small"
		label="Section Label"
		value={section.label}
		onChange={e => onSectionLabelChange(section.id, e.target.value)}
		sx={{ width: 220 }}
		/>
		<Typography variant="caption" color="text.secondary">key: <code>{section.key}</code></Typography>
		</Box>
	}
action={
	<Tooltip title="Delete section">
	<IconButton size="small" color="error" onClick={() => onDeleteSection(section.id)}>
	<DeleteIcon fontSize="small" />
	</IconButton>
	</Tooltip>
}
sx={{ pb: 0 }}
/>
<CardContent>
{mergedBlocks.map(block => (
			<ContentBlockEditor
			key={block.key}
			blockKey={block.key}
			contentType={block.contentType}
			value={block.value}
			siteId={siteId}
			onChange={val => onBlockValueChange(section.id, block.key, val)}
			/>
))}
<Button size="small" startIcon={<AddIcon />} onClick={() => onAddBlock(section.id)} sx={{ mt: 1 }}>
Add Block
</Button>
</CardContent>
</Card>
)
}
