import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { useMutation } from '@tanstack/react-query'
import { Navigate, useLocation, useNavigate } from 'react-router-dom'
import { login } from '../api/authApi'
import { useAuth } from '../useAuth'
import { Icon } from '../../../shared/components/Icon'

const loginSchema = z.object({
  email: z.string().email('Adj meg egy érvényes e-mail címet.'),
  password: z.string().min(8, 'A jelszó legalább 8 karakter legyen.'),
})

type LoginForm = z.infer<typeof loginSchema>

export function LoginPage() {
  const { session, setSession } = useAuth()
  const navigate = useNavigate()
  const location = useLocation()
  const { register, handleSubmit, formState } = useForm<LoginForm>({ resolver: zodResolver(loginSchema), defaultValues: { email: '', password: '' } })

  const loginMutation = useMutation({
    mutationFn: login,
    onSuccess: (authenticatedSession) => {
      setSession(authenticatedSession)
      navigate((location.state as { from?: string } | null)?.from ?? '/', { replace: true })
    },
  })

  if (session) return <Navigate to="/" replace />

  return <main className="login-page">
    <section className="login-showcase">
      <span className="brand"><span className="brand-mark"><Icon name="wrench" /></span><span>GarageHub<small>Műhelykezelő</small></span></span>
      <div><p className="eyebrow">Minden munkafolyamat egy helyen</p><h1>Átláthatóbb műhely.<br />Gyorsabb kiszolgálás.</h1><p>Ügyfelek, időpontok, munkalapok és készlet valós időben, egyetlen könnyen kezelhető rendszerben.</p></div>
      <div className="login-feature-row"><span><Icon name="dashboard" /> Élő áttekintés</span><span><Icon name="chat" /> Csapatchat</span><span><Icon name="check" /> PWA támogatás</span></div>
    </section>
    <section className="login-panel">
      <div className="login-card">
        <div className="login-card-heading"><span className="login-icon"><Icon name="wrench" /></span><div><p className="eyebrow">Üdv újra!</p><h2>Bejelentkezés</h2></div></div>
        <p className="muted">Lépj be a GarageHub műhelykezelő rendszerbe.</p>
        <form onSubmit={handleSubmit((values) => loginMutation.mutate(values))}>
          <label>E-mail cím<input type="email" autoComplete="email" placeholder="nev@garagehub.hu" {...register('email')} /><small>{formState.errors.email?.message}</small></label>
          <label>Jelszó<input type="password" autoComplete="current-password" placeholder="••••••••" {...register('password')} /><small>{formState.errors.password?.message}</small></label>
          {loginMutation.isError && <p className="error-message">Hibás e-mail cím vagy jelszó.</p>}
          <button className="button login-submit" type="submit" disabled={loginMutation.isPending}>{loginMutation.isPending ? 'Bejelentkezés…' : 'Bejelentkezés'}</button>
        </form>
      </div>
    </section>
  </main>
}
