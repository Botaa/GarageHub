export type Vehicle = {
  id: string
  customerId: string
  customerName: string
  licensePlate: string
  make: string
  model: string
  year: number | null
  mileage: number
  fuelType: string | null
}

export type VehicleInput = {
  customerId: string
  licensePlate: string
  vin: string | null
  make: string
  model: string
  year: number | null
  mileage: number
  fuelType: string | null
  engineCode: string | null
  notes: string | null
}

export type VehiclePage = {
  items: Vehicle[]
  page: number
  pageSize: number
  totalCount: number
  totalPages: number
}
