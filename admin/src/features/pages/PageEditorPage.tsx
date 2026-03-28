import { useEffect, useState, useCallback } from 'react'
import {
	Box, Button, CircularProgress, Dialog, DialogActions, DialogContent,
	DialogTitle, FormControlLabel, IconButton, MenuItem, Switch, Tab, Tabs, TextField,
	Typography,
} from '@mui/material'
import ArrowBackIcon from '@mui/icons-material/ArrowBack'
import AddIcon from '@mui/icons-material/Add'
import SaveIcon from '@mui/icons-material/Save'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { useParams, Link as RouterLink } from 'react-router-dom'
import { pagesApi } from '@/api/pagesApi'
import { sitesApi } from '@/api/sitesApi'
import { sectionsApi, type SectionDto } from '@/api/sectionsApi'
import { contentBlocksApi, type ContentBlockDto, type ContentBlockUpsertItem, type ContentType } from '@/api/contentBlocksApi'
import { useSnackbar } from 'notistack'
import SectionEditor from './SectionEditor'

const addBlockSchema = z.object({
		key: z.string().min(1, 'Key required').regex(/^[a-zA-Z0-9_-]+$/, 'Alphanumeric, underscores, hyphens only'),
		contentType: z.enum(['Text', 'RichText', 'Image', 'Link', 'Html']),
		sortOrder: z.number().int().min(0),
})
type AddBlockForm = z.infer<typeof addBlockSchema>

const addSectionSchema = z.object({
		key: z.string().min(1, 'Key required').regex(/^[a-zA-Z0-9_-]+$/, 'Alphanumeric, underscores, hyphens only'),
		label: z.string().min(1, 'Label required'),
		sortOrder: z.number().int().min(0),
})
type AddSectionForm = z.infer<typeof addSectionSchema>

// Local state: track edits per section per language
type BlockEdits = Record<string, Record<string, string | null>> // sectionId -> key -> value
type PendingBlocks = Record<string, Record<string, ContentBlockUpsertItem>> // sectionId -> key -> item
type SectionLabelEdits = Record<string, string> // sectionId -> label

export default function PageEditorPage() {
	const { siteId = '', pageId = '' } = useParams<{ siteId: string; pageId: string }>()
	const qc = useQueryClient()
	const { enqueueSnackbar } = useSnackbar()

	const [tabIndex, setTabIndex] = useState(0)
	const [blockEdits, setBlockEdits] = useState<BlockEdits>({})
	const [pendingBlocks, setPendingBlocks] = useState<PendingBlocks>({})
	const [sectionLabelEdits, setSectionLabelEdits] = useState<SectionLabelEdits>({})
	const [addSectionOpen, setAddSectionOpen] = useState(false)
	const [addBlockSectionId, setAddBlockSectionId] = useState<string | null>(null)
	const [saving, setSaving] = useState(false)

	const { data: site } = useQuery({
			queryKey: ['site', siteId],
			queryFn: () => sitesApi.get(siteId),
			enabled: !!siteId,
	})

const { data: pageData, isLoading: pageLoading } = useQuery({
		queryKey: ['page', siteId, pageId],
		queryFn: () => pagesApi.get(siteId, pageId),
		enabled: !!siteId && !!pageId,
})

const { data: sections, isLoading: sectionsLoading } = useQuery({
		queryKey: ['sections', pageId],
		queryFn: () => sectionsApi.list(pageId),
		enabled: !!pageId,
})

const languages = site ? [site.defaultLanguage] : ['en']
const currentLang = languages[tabIndex] ?? languages[0]

// Fetch blocks for all sections and current language
const sectionIds = sections?.map(s => s.id) ?? []
const blocksQueries = useQuery({
		queryKey: ['blocks', sectionIds.join(','), currentLang],
		queryFn: async () => {
			const results = await Promise.all(sectionIds.map(id => contentBlocksApi.list(id, currentLang)))
			const map: Record<string, ContentBlockDto[]> = {}
			sectionIds.forEach((id, i) => { map[id] = results[i] })
			return map
		},
	enabled: sectionIds.length > 0,
})

const [pageTitle, setPageTitle] = useState('')
const [pageSlug, setPageSlug] = useState('')
const [isPublished, setIsPublished] = useState(false)

useEffect(() => {
		if (pageData) {
			setPageTitle(pageData.title)
			setPageSlug(pageData.slug)
			setIsPublished(pageData.isPublished)
		}
}, [pageData])

const savePageMutation = useMutation({
		mutationFn: () => pagesApi.update(siteId, pageId, {
				title: pageTitle,
				slug: pageSlug,
				sortOrder: pageData?.sortOrder ?? 0,
				isPublished,
		}),
onSuccess: () => {
	qc.invalidateQueries({ queryKey: ['page', siteId, pageId] })
	qc.invalidateQueries({ queryKey: ['pages', siteId] })
},
})

const deleteSectionMutation = useMutation({
		mutationFn: (sectionId: string) => sectionsApi.delete(pageId, sectionId),
		onSuccess: () => qc.invalidateQueries({ queryKey: ['sections', pageId] }),
})

const addSectionMutation = useMutation({
		mutationFn: (data: AddSectionForm) => sectionsApi.create(pageId, data),
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['sections', pageId] })
			setAddSectionOpen(false)
		},
	onError: () => enqueueSnackbar('Failed to add section', { variant: 'error' }),
})

const addSectionForm = useForm<AddSectionForm>({
		resolver: zodResolver(addSectionSchema),
		defaultValues: { sortOrder: 0 },
})

const addBlockForm = useForm<AddBlockForm>({
		resolver: zodResolver(addBlockSchema),
		defaultValues: { contentType: 'Text', sortOrder: 0 },
})

const handleBlockValueChange = useCallback((sectionId: string, key: string, value: string) => {
		setBlockEdits(prev => ({
					...prev,
					[sectionId]: { ...(prev[sectionId] ?? {}), [key]: value },
		}))
}, [])

const handleSectionLabelChange = useCallback((sectionId: string, label: string) => {
		setSectionLabelEdits(prev => ({ ...prev, [sectionId]: label }))
	}, [])

const handleAddBlock = (sectionId: string) => {
	setAddBlockSectionId(sectionId)
	addBlockForm.reset({ contentType: 'Text', sortOrder: 0 })
}

const handleAddBlockSubmit = (values: AddBlockForm) => {
	if (!addBlockSectionId) return
	setPendingBlocks(prev => ({
				...prev,
				[addBlockSectionId]: {
					...(prev[addBlockSectionId] ?? {}),
					[values.key]: { key: values.key, value: null, contentType: values.contentType as ContentType, sortOrder: values.sortOrder },
				},
}))
setAddBlockSectionId(null)
}

const handleSave = async () => {
	setSaving(true)
	try {
		// Save page metadata
		await savePageMutation.mutateAsync()

		// Update section labels
		const labelUpdatePromises = Object.entries(sectionLabelEdits).map(([sectionId, label]) => {
				const section = sections?.find(s => s.id === sectionId)
				if (!section) return Promise.resolve()
				return sectionsApi.update(pageId, sectionId, { label, sortOrder: section.sortOrder })
		})
await Promise.all(labelUpdatePromises)

// Bulk upsert blocks per section
const allSectionIds = sections?.map(s => s.id) ?? []
const upsertPromises = allSectionIds.map(sectionId => {
		const existing = blocksQueries.data?.[sectionId] ?? []
		const edits = blockEdits[sectionId] ?? {}
		const pending = pendingBlocks[sectionId] ?? {}

		// Merge existing blocks with edits
		const existingMerged: ContentBlockUpsertItem[] = existing.map(b => ({
					key: b.key,
					value: edits[b.key] !== undefined ? edits[b.key] : b.value,
					contentType: b.contentType,
					sortOrder: b.sortOrder,
		}))

// Add new pending blocks
const newBlocks: ContentBlockUpsertItem[] = Object.values(pending).filter(
	pb => !existing.find(b => b.key === pb.key)
)

const allBlocks = [...existingMerged, ...newBlocks]
if (allBlocks.length === 0) return Promise.resolve()
return contentBlocksApi.bulkUpsert(sectionId, currentLang, allBlocks)
})

await Promise.all(upsertPromises)
qc.invalidateQueries({ queryKey: ['blocks'] })
qc.invalidateQueries({ queryKey: ['sections', pageId] })
setSectionLabelEdits({})
setPendingBlocks({})
setBlockEdits({})
enqueueSnackbar('Page saved', { variant: 'success' })
} catch {
enqueueSnackbar('Failed to save page', { variant: 'error' })
} finally {
setSaving(false)
}
}

if (pageLoading || sectionsLoading) {
	return <Box display="flex" justifyContent="center" py={6}><CircularProgress /></Box>
}

return (
	<Box>
	{/* Header */}
	<Box display="flex" alignItems="center" gap={1} mb={2} flexWrap="wrap">
	<IconButton component={RouterLink} to={`/sites/${siteId}/pages`} size="small">
	<ArrowBackIcon />
	</IconButton>
	<TextField
	size="small"
	label="Title"
	value={pageTitle}
	onChange={e => setPageTitle(e.target.value)}
	sx={{ width: 260 }}
	/>
	<TextField
	size="small"
	label="Slug"
	value={pageSlug}
	onChange={e => setPageSlug(e.target.value)}
	sx={{ width: 220 }}
	/>
	<FormControlLabel
	control={<Switch checked={isPublished} onChange={e => setIsPublished(e.target.checked)} />}
	label="Published"
	/>
	<Box flex={1} />
	<Button
	variant="contained"
	startIcon={saving ? <CircularProgress size={16} color="inherit" /> : <SaveIcon />}
	disabled={saving}
	onClick={handleSave}
	>
	Save Page
	</Button>
	</Box>

	{/* Language Tabs */}
	<Tabs value={tabIndex} onChange={(_, v) => setTabIndex(v)} sx={{ mb: 2, borderBottom: 1, borderColor: 'divider' }}>
	{languages.map(lang => (
				<Tab key={lang} label={lang.toUpperCase()} />
	))}
</Tabs>

{/* Sections */}
{sections?.length === 0 && (
		<Typography color="text.secondary" mb={2}>No sections yet. Add one below.</Typography>
)}

{sections?.map(section => (
			<SectionEditor
			key={section.id}
			section={{ ...section, label: sectionLabelEdits[section.id] ?? section.label } as SectionDto}
			blocks={blocksQueries.data?.[section.id] ?? []}
			siteId={siteId}
			onSectionLabelChange={handleSectionLabelChange}
			onBlockValueChange={handleBlockValueChange}
			onAddBlock={handleAddBlock}
			onDeleteSection={(id) => deleteSectionMutation.mutate(id)}
			pendingBlocks={pendingBlocks[section.id] ?? {}}
			/>
))}

<Button variant="outlined" startIcon={<AddIcon />} onClick={() => { addSectionForm.reset({ sortOrder: 0 }); setAddSectionOpen(true) }}>
Add Section
</Button>

{/* Add Section Dialog */}
<Dialog open={addSectionOpen} onClose={() => setAddSectionOpen(false)} maxWidth="xs" fullWidth>
<form onSubmit={addSectionForm.handleSubmit(vals => addSectionMutation.mutate(vals))}>
<DialogTitle>Add Section</DialogTitle>
<DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
<TextField label="Key" {...addSectionForm.register('key')} error={!!addSectionForm.formState.errors.key} helperText={addSectionForm.formState.errors.key?.message} fullWidth />
<TextField label="Label" {...addSectionForm.register('label')} error={!!addSectionForm.formState.errors.label} helperText={addSectionForm.formState.errors.label?.message} fullWidth />
<TextField label="Sort Order" type="number" {...addSectionForm.register('sortOrder', { valueAsNumber: true })} error={!!addSectionForm.formState.errors.sortOrder} helperText={addSectionForm.formState.errors.sortOrder?.message} fullWidth />
</DialogContent>
<DialogActions>
<Button onClick={() => setAddSectionOpen(false)}>Cancel</Button>
<Button type="submit" variant="contained" disabled={addSectionMutation.isPending}>Add</Button>
</DialogActions>
</form>
</Dialog>

{/* Add Block Dialog */}
<Dialog open={!!addBlockSectionId} onClose={() => setAddBlockSectionId(null)} maxWidth="xs" fullWidth>
<form onSubmit={addBlockForm.handleSubmit(handleAddBlockSubmit)}>
<DialogTitle>Add Content Block</DialogTitle>
<DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
<TextField label="Key" {...addBlockForm.register('key')} error={!!addBlockForm.formState.errors.key} helperText={addBlockForm.formState.errors.key?.message} fullWidth />
<TextField
select
label="Content Type"
defaultValue="Text"
{...addBlockForm.register('contentType')}
error={!!addBlockForm.formState.errors.contentType}
helperText={addBlockForm.formState.errors.contentType?.message}
fullWidth
>
{(['Text', 'RichText', 'Image', 'Link', 'Html'] as const).map(ct => (
			<MenuItem key={ct} value={ct}>{ct}</MenuItem>
))}
</TextField>
<TextField label="Sort Order" type="number" {...addBlockForm.register('sortOrder', { valueAsNumber: true })} error={!!addBlockForm.formState.errors.sortOrder} helperText={addBlockForm.formState.errors.sortOrder?.message} fullWidth />
</DialogContent>
<DialogActions>
<Button onClick={() => setAddBlockSectionId(null)}>Cancel</Button>
<Button type="submit" variant="contained">Add</Button>
</DialogActions>
</form>
</Dialog>
</Box>
)
}
