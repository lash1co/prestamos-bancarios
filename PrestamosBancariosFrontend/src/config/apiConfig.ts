export const ApiConfig = {
  baseUrl: import.meta.env.VITE_API_URL ?? '/api',
  timeoutInMilliseconds: 12_000
} as const
