import { z } from 'zod'

const currentYear = new Date().getFullYear()

export const vehicleSchema = z.object({
  customerId: z.string().uuid('Válassz ügyfelet.'),
  licensePlate: z.string().trim().min(1, 'A rendszám kötelező.').max(20),
  vin: z.string().trim().max(50),
  make: z.string().trim().min(1, 'A márka kötelező.').max(100),
  model: z.string().trim().min(1, 'A modell kötelező.').max(100),
  year: z.string().trim().refine(
    (value) => value === '' || (/^\d{4}$/.test(value) && Number(value) >= 1886 && Number(value) <= currentYear + 1),
    `Az évjárat 1886 és ${currentYear + 1} közötti lehet.`,
  ),
  mileage: z.string().trim()
    .min(1, 'A kilométeróra állása kötelező.')
    .refine((value) => /^\d+$/.test(value), 'A kilométeróra nem lehet negatív.'),
  fuelType: z.string().trim().max(50),
  engineCode: z.string().trim().max(100),
  notes: z.string().trim().max(2000),
})

export type VehicleFormValues = z.infer<typeof vehicleSchema>
