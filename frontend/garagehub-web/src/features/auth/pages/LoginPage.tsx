import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'

const loginSchema = z.object({
  email: z.string().email('Adj meg egy érvényes e-mail címet.'),
  password: z.string().min(8, 'A jelszó legalább 8 karakter legyen.'),
})

type LoginForm = z.infer<typeof loginSchema>

export function LoginPage() {
  const { register, handleSubmit, formState } = useForm<LoginForm>({
    resolver: zodResolver(loginSchema),
  })

  return (
    <main className="login-page">
      <section className="login-card">
        <h1>GarageHub</h1>
        <p>Jelentkezz be a szerviz kezeléséhez.</p>
        <form onSubmit={handleSubmit(() => undefined)}>
          <label>
            E-mail
            <input type="email" {...register('email')} />
            <small>{formState.errors.email?.message}</small>
          </label>
          <label>
            Jelszó
            <input type="password" {...register('password')} />
            <small>{formState.errors.password?.message}</small>
          </label>
          <button type="submit">Bejelentkezés</button>
        </form>
      </section>
    </main>
  )
}
