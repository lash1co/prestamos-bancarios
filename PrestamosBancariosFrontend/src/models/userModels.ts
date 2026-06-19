export type Role = 'Admin' | 'Customer'

export interface User {
  id: string
  firstName: string
  lastName: string
  email: string
  role: Role
  isActive: boolean
}

export interface CreateCustomerRequest {
  firstName: string
  lastName: string
  email: string
  password: string
}
