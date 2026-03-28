import { useState } from 'react'
import {
  Box, Button, Chip, CircularProgress, Dialog, DialogActions, DialogContent,
  DialogTitle, IconButton, InputAdornment, MenuItem, Paper, Table, TableBody,
  TableCell, TableContainer, TableHead, TablePagination, TableRow, TextField,
  Typography,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import BlockIcon from '@mui/icons-material/Block'
import SearchIcon from '@mui/icons-material/Search'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { useForm } from 'react-hook-form'
import { z } from 'zod'
import { zodResolver } from '@hookform/resolvers/zod'
import { usersApi } from '@/api/usersApi'
import { useSnackbar } from 'notistack'

const createSchema = z.object({
  email: z.string().email('Valid email required'),
  password: z.string().min(8, 'Minimum 8 characters'),
  displayName: z.string().min(1, 'Display name required'),
  role: z.enum(['SuperAdmin', 'SiteAdmin']),
})
type CreateForm = z.infer<typeof createSchema>

export default function UserListPage() {
  const qc = useQueryClient()
  const { enqueueSnackbar } = useSnackbar()
  const [page, setPage] = useState(0)
  const [search, setSearch] = useState('')
  const [open, setOpen] = useState(false)

  const { data, isLoading } = useQuery({
    queryKey: ['users', page, search],
    queryFn: () => usersApi.list(page + 1, 10, search),
  })

  const createMutation = useMutation({
    mutationFn: usersApi.create,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['users'] })
      enqueueSnackbar('User created', { variant: 'success' })
      setOpen(false)
    },
    onError: () => enqueueSnackbar('Failed to create user', { variant: 'error' }),
  })

  const deactivateMutation = useMutation({
    mutationFn: usersApi.deactivate,
    onSuccess: () => {
      qc.invalidateQueries({ queryKey: ['users'] })
      enqueueSnackbar('User deactivated', { variant: 'success' })
    },
    onError: () => enqueueSnackbar('Failed to deactivate user', { variant: 'error' }),
  })

  const { register, handleSubmit, reset, formState: { errors } } = useForm<CreateForm>({
    resolver: zodResolver(createSchema),
    defaultValues: { role: 'SiteAdmin' },
  })

  const onSubmit = (values: CreateForm) => createMutation.mutate(values)

  return (
    <Box>
      <Box display="flex" justifyContent="space-between" alignItems="center" mb={2}>
        <Typography variant="h5" fontWeight={600}>Users</Typography>
        <Button variant="contained" startIcon={<AddIcon />} onClick={() => { reset(); setOpen(true) }}>
          New User
        </Button>
      </Box>

      <TextField
        size="small"
        placeholder="Search users…"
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
              <TableCell>Email</TableCell>
              <TableCell>Role</TableCell>
              <TableCell>Status</TableCell>
              <TableCell align="right">Actions</TableCell>
            </TableRow>
          </TableHead>
          <TableBody>
            {isLoading ? (
              <TableRow><TableCell colSpan={5} align="center"><CircularProgress size={24} /></TableCell></TableRow>
            ) : data?.items.map(user => (
              <TableRow key={user.id} hover>
                <TableCell>{user.displayName}</TableCell>
                <TableCell>{user.email}</TableCell>
                <TableCell>
                  <Chip label={user.role} color={user.role === 'SuperAdmin' ? 'primary' : 'default'} size="small" />
                </TableCell>
                <TableCell>
                  <Chip label={user.isActive ? 'Active' : 'Inactive'} color={user.isActive ? 'success' : 'default'} size="small" />
                </TableCell>
                <TableCell align="right">
                  {user.isActive && (
                    <IconButton size="small" color="warning" onClick={() => deactivateMutation.mutate(user.id)} title="Deactivate">
                      <BlockIcon fontSize="small" />
                    </IconButton>
                  )}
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

      <Dialog open={open} onClose={() => setOpen(false)} maxWidth="xs" fullWidth>
        <form onSubmit={handleSubmit(onSubmit)}>
          <DialogTitle>Create User</DialogTitle>
          <DialogContent sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: '16px !important' }}>
            <TextField label="Display Name" {...register('displayName')} error={!!errors.displayName} helperText={errors.displayName?.message} fullWidth />
            <TextField label="Email" type="email" {...register('email')} error={!!errors.email} helperText={errors.email?.message} fullWidth />
            <TextField label="Password" type="password" {...register('password')} error={!!errors.password} helperText={errors.password?.message} fullWidth />
            <TextField select label="Role" defaultValue="SiteAdmin" {...register('role')} error={!!errors.role} helperText={errors.role?.message} fullWidth>
              <MenuItem value="SiteAdmin">Site Admin</MenuItem>
              <MenuItem value="SuperAdmin">Super Admin</MenuItem>
            </TextField>
          </DialogContent>
          <DialogActions>
            <Button onClick={() => setOpen(false)}>Cancel</Button>
            <Button type="submit" variant="contained" disabled={createMutation.isPending}>Create</Button>
          </DialogActions>
        </form>
      </Dialog>
    </Box>
  )
}
