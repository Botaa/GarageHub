import { z } from 'zod'

export const userSchema = z.object({
  firstName: z.string().trim().min(1, 'A keresztnév kötelező.').max(100),
  lastName: z.string().trim().min(1, 'A vezetéknév kötelező.').max(100),
  email: z.string().trim().email('Érvénytelen e-mail cím.').max(255),
  role: z.enum(['Admin', 'Manager', 'Receptionist', 'Mechanic']),
  password: z.string()
    .min(8, 'A jelszó legalább 8 karakter legyen.')
    .max(200)
    .regex(/[A-Z]/, 'Legalább egy nagybetű szükséges.')
    .regex(/[a-z]/, 'Legalább egy kisbetű szükséges.')
    .regex(/[0-9]/, 'Legalább egy szám szükséges.'),
})

export type UserFormValues = z.infer<typeof userSchema>
