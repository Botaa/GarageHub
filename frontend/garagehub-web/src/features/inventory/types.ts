export type Supplier = { id: string; name: string; email: string | null; phoneNumber: string | null; address: string | null; notes: string | null; createdAt: string }

export type InventoryItem = {
  id: string; supplierId: string | null; supplierName: string | null; name: string; partNumber: string | null
  category: string | null; purchasePrice: number; sellingPrice: number; quantityOnHand: number
  minimumQuantity: number; location: string | null; isLowStock: boolean; createdAt: string; updatedAt: string | null
}

export type InventoryPage = { items: InventoryItem[]; page: number; pageSize: number; totalCount: number; totalPages: number }
export type StockMovementType = 'Purchase' | 'Usage' | 'Correction' | 'Return'
export type StockMovement = { id: string; type: StockMovementType; quantity: number; reason: string | null; workOrderId: string | null; createdByName: string; createdAt: string }
export type InventoryItemInput = { supplierId: string | null; name: string; partNumber: string | null; category: string | null; purchasePrice: number; sellingPrice: number; quantityOnHand: number; minimumQuantity: number; location: string | null }
export type UpdateInventoryItemInput = Omit<InventoryItemInput, 'quantityOnHand'>
export type SupplierInput = { name: string; email: string | null; phoneNumber: string | null; address: string | null; notes: string | null }
export type StockMovementInput = { type: Exclude<StockMovementType, 'Usage'>; quantity: number; reason: string | null }
