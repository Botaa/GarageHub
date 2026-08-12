import { z } from 'zod'

export const appointmentSchema = z.object({
  customerId: z.string().uuid('Válassz ügyfelet.'),
  vehicleId: z.string().uuid('Válassz járművet.'),
  scheduledStart: z.string().min(1, 'Az időpont kötelező.').refine(
    (value) => new Date(value).getTime() > Date.now(),
    'Az időpontnak a jövőben kell lennie.',
  ),
  estimatedDurationMinutes: z.string().trim()
    .refine((value) => /^\d+$/.test(value) && Number(value) >= 15 && Number(value) <= 1440,
      'Az időtartam 15 és 1440 perc között lehet.'),
  problemDescription: z.string().trim().min(1, 'A hibaleírás kötelező.').max(2000),
  notes: z.string().trim().max(2000),
})

export type AppointmentFormValues = z.infer<typeof appointmentSchema>
