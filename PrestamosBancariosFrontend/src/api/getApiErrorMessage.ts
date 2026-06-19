import axios from 'axios'

export function getApiErrorMessage(error: unknown): string {
  if (axios.isAxiosError(error))
    return error.response?.data?.title ?? 'No fue posible completar la operación.'

  return 'Ocurrió un error inesperado.'
}
