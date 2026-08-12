import { z } from 'zod'

const nonNegative = (message: string) => z.string().trim().refine((value) => value !== '' && !Number.isNaN(Number(value)) && Number(value) >= 0, message)

export const inventoryItemSchema = z.object({
  supplierId: z.string(), name: z.string().trim().min(1, 'A név kötelező.').max(200), partNumber: z.string().trim().max(100),
  category: z.string().trim().max(100), purchasePrice: nonNegative('Érvényes beszerzési ár szükséges.'),
  sellingPrice: nonNegative('Érvényes eladási ár szükséges.'), quantityOnHand: nonNegative('A kezdőkészlet nem lehet negatív.'),
  minimumQuantity: nonNegative('A minimumkészlet nem lehet negatív.'), location: z.string().trim().max(100),
}).refine((value) => Number(value.sellingPrice) >= Number(value.purchasePrice), { path: ['sellingPrice'], message: 'Az eladási ár nem lehet kisebb a beszerzési árnál.' })

export const supplierSchema = z.object({ name: z.string().trim().min(1, 'A név kötelező.').max(200), email: z.string().trim().email('Érvénytelen e-mail.').or(z.literal('')), phoneNumber: z.string().trim().max(50), address: z.string().trim().max(255), notes: z.string().trim().max(2000) })
export const movementSchema = z.object({ type: z.enum(['Purchase', 'Correction', 'Return']), quantity: z.string().trim().refine((value) => !Number.isNaN(Number(value)) && Number(value) !== 0, 'A mennyiség nem lehet nulla.'), reason: z.string().trim().max(1000) }).refine((value) => value.type === 'Correction' || Number(value.quantity) > 0, { path: ['quantity'], message: 'Ehhez a mozgáshoz pozitív mennyiség kell.' })

export type InventoryItemFormValues = z.infer<typeof inventoryItemSchema>
export type SupplierFormValues = z.infer<typeof supplierSchema>
export type MovementFormValues = z.infer<typeof movementSchema>
