import { z } from 'zod'

const nonNegativeNumber = (label: string) => z.string().trim().refine(
  (value) => value === '' || (!Number.isNaN(Number(value)) && Number(value) >= 0),
  `${label} nem lehet negatív.`,
)

export const createWorkOrderSchema = z.object({
  appointmentId: z.string().uuid('Válassz időpontot.'),
  assignedMechanicId: z.string(),
  mileageAtService: nonNegativeNumber('A kilométeróra állása'),
})

export const updateWorkOrderSchema = z.object({
  assignedMechanicId: z.string(),
  reportedIssue: z.string().trim().min(1, 'A hibaleírás kötelező.').max(2000),
  diagnosis: z.string().trim().max(4000),
  workPerformed: z.string().trim().max(4000),
  mileageAtService: nonNegativeNumber('A kilométeróra állása'),
  laborHours: nonNegativeNumber('A munkaóra'),
  laborRate: nonNegativeNumber('Az óradíj'),
  partsTotal: nonNegativeNumber('Az alkatrészköltség'),
})

export type CreateWorkOrderFormValues = z.infer<typeof createWorkOrderSchema>
export type UpdateWorkOrderFormValues = z.infer<typeof updateWorkOrderSchema>
