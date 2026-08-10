import { z } from 'zod'

export const customerSchema = z.object({
  firstName: z.string().trim().min(1, 'A keresztnév kötelező.').max(100),
  lastName: z.string().trim().min(1, 'A vezetéknév kötelező.').max(100),
  email: z.string().trim().email('Érvénytelen e-mail cím.').or(z.literal('')),
  phoneNumber: z.string().trim().min(1, 'A telefonszám kötelező.').max(50),
  addressLine: z.string().trim().max(255),
  city: z.string().trim().max(100),
  postalCode: z.string().trim().max(20),
  notes: z.string().trim().max(2000),
})

export type CustomerFormValues = z.infer<typeof customerSchema>
