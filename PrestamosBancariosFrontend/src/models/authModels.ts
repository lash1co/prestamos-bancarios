import { User } from './userModels'

export interface LoginRequest {
  email: string
  password: string
}

export interface Session {
  accessToken: string
  expiresAtUtc: string
  user: User
}
