import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { useState } from 'react'
import { createUser, getUsers } from '../api/usersApi'
import { UserForm } from '../components/UserForm'
import type { UserInput } from '../types'

export function UsersPage() {
  const queryClient = useQueryClient()
  const [isFormOpen, setIsFormOpen] = useState(false)
  const usersQuery = useQuery({ queryKey: ['users'], queryFn: getUsers })
  const createMutation = useMutation({
    mutationFn: createUser,
    onSuccess: async () => {
      setIsFormOpen(false)
      await queryClient.invalidateQueries({ queryKey: ['users'] })
    },
  })

  return (
    <section className="page-stack">
      <header className="page-header">
        <div>
          <p className="eyebrow">Adminisztráció</p>
          <h1>Felhasználók</h1>
          <p className="muted">Munkatársak és rendszerbeli szerepköreik kezelése.</p>
        </div>
        <button type="button" className="button" onClick={() => setIsFormOpen(true)}>
          Új felhasználó
        </button>
      </header>

      {isFormOpen && (
        <section className="card">
          <h2>Új felhasználó</h2>
          <UserForm
            isSubmitting={createMutation.isPending}
            onCancel={() => setIsFormOpen(false)}
            onSubmit={(user: UserInput) => createMutation.mutate(user)}
          />
          {createMutation.isError && (
            <p className="error-message">A felhasználó mentése nem sikerült. Az e-mail cím már foglalt lehet.</p>
          )}
        </section>
      )}

      <section className="card">
        {usersQuery.isLoading && <p>Felhasználók betöltése…</p>}
        {usersQuery.isError && <p className="error-message">A felhasználók nem tölthetők be.</p>}
        {usersQuery.data && (
          <div className="table-scroll">
            <table>
              <thead>
                <tr>
                  <th>Név</th>
                  <th>E-mail</th>
                  <th>Szerepkör</th>
                  <th>Állapot</th>
                </tr>
              </thead>
              <tbody>
                {usersQuery.data.map((user) => (
                  <tr key={user.id}>
                    <td>{user.lastName} {user.firstName}</td>
                    <td>{user.email}</td>
                    <td><span className="role-badge">{user.role}</span></td>
                    <td>{user.isActive ? 'Aktív' : 'Inaktív'}</td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </section>
    </section>
  )
}
