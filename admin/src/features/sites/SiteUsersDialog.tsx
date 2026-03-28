import { useState } from 'react'
import {
	Box, Button, CircularProgress, Dialog, DialogActions, DialogContent,
	DialogTitle, Divider, IconButton, List, ListItem, ListItemText,
	MenuItem, TextField, Tooltip, Typography,
} from '@mui/material'
import PersonRemoveIcon from '@mui/icons-material/PersonRemove'
import PersonAddIcon from '@mui/icons-material/PersonAdd'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { siteUsersApi } from '@/api/siteUsersApi'
import { usersApi } from '@/api/usersApi'
import { useSnackbar } from 'notistack'

interface Props {
	siteId: string
	siteName: string
	open: boolean
	onClose: () => void
}

export default function SiteUsersDialog({ siteId, siteName, open, onClose }: Props) {
	const qc = useQueryClient()
	const { enqueueSnackbar } = useSnackbar()
	const [selectedUserId, setSelectedUserId] = useState('')

	const { data: siteUsers, isLoading: loadingUsers } = useQuery({
			queryKey: ['site-users', siteId],
			queryFn: () => siteUsersApi.list(siteId),
			enabled: open,
	})

const { data: allUsers } = useQuery({
		queryKey: ['users-all'],
		queryFn: () => usersApi.list(1, 100),
		enabled: open,
})

const assignedIds = new Set(siteUsers?.map(u => u.userId) ?? [])
const availableUsers = allUsers?.items.filter(u => !assignedIds.has(u.id)) ?? []

const assignMutation = useMutation({
		mutationFn: (userId: string) => siteUsersApi.assign(siteId, userId),
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['site-users', siteId] })
			enqueueSnackbar('User assigned', { variant: 'success' })
			setSelectedUserId('')
		},
	onError: () => enqueueSnackbar('Failed to assign user', { variant: 'error' }),
})

const removeMutation = useMutation({
		mutationFn: (userId: string) => siteUsersApi.remove(siteId, userId),
		onSuccess: () => {
			qc.invalidateQueries({ queryKey: ['site-users', siteId] })
			enqueueSnackbar('User removed', { variant: 'success' })
		},
	onError: () => enqueueSnackbar('Failed to remove user', { variant: 'error' }),
})

return (
	<Dialog open={open} onClose={onClose} maxWidth="sm" fullWidth>
	<DialogTitle>Manage Users — {siteName}</DialogTitle>
	<DialogContent>
	{loadingUsers ? (
			<Box display="flex" justifyContent="center" py={3}><CircularProgress /></Box>
		) : (
		<>
		<Typography variant="subtitle2" gutterBottom>Assigned Users</Typography>
		{siteUsers?.length === 0 && (
				<Typography variant="body2" color="text.secondary">No users assigned yet.</Typography>
		)}
<List dense>
{siteUsers?.map(u => (
			<ListItem
			key={u.userId}
			secondaryAction={
				<Tooltip title="Remove user">
				<IconButton edge="end" size="small" color="error" onClick={() => removeMutation.mutate(u.userId)}>
				<PersonRemoveIcon fontSize="small" />
				</IconButton>
				</Tooltip>
			}
		>
		<ListItemText primary={u.displayName} secondary={u.email} />
		</ListItem>
))}
</List>

<Divider sx={{ my: 2 }} />

<Typography variant="subtitle2" gutterBottom>Add User</Typography>
<Box display="flex" gap={1} alignItems="center">
<TextField
select
size="small"
label="Select user"
value={selectedUserId}
onChange={e => setSelectedUserId(e.target.value)}
sx={{ flex: 1 }}
disabled={availableUsers.length === 0}
>
{availableUsers.length === 0 ? (
		<MenuItem value="" disabled>All users assigned</MenuItem>
	) : (
	availableUsers.map(u => (
			<MenuItem key={u.id} value={u.id}>{u.displayName} ({u.email})</MenuItem>
	))
)}
</TextField>
<Button
variant="contained"
startIcon={<PersonAddIcon />}
disabled={!selectedUserId || assignMutation.isPending}
onClick={() => assignMutation.mutate(selectedUserId)}
>
Assign
</Button>
</Box>
</>
)}
</DialogContent>
<DialogActions>
<Button onClick={onClose}>Close</Button>
</DialogActions>
</Dialog>
)
}
