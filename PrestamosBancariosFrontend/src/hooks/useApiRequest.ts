import { AxiosRequestConfig, Method } from 'axios'
import { useCallback, useMemo } from 'react'
import { apiClient } from '../api/apiClient'
import { buildApiPath } from '../constants/apiRoutes'

interface ApiRequestOptions<TBody> {
  method: Method
  controller: string
  endpoint?: string
  body?: TBody
  config?: AxiosRequestConfig
}

export function useApiRequest() {
  const request = useCallback(async <TResponse, TBody = unknown>({
    method,
    controller,
    endpoint = '',
    body,
    config
  }: ApiRequestOptions<TBody>): Promise<TResponse> => {
    const response = await apiClient.request<TResponse>({
      ...config,
      method,
      url: buildApiPath(controller, endpoint),
      data: body
    })
    return response.data
  }, [])

  return useMemo(() => ({
    request,
    get: <TResponse>(controller: string, endpoint = '', config?: AxiosRequestConfig) =>
      request<TResponse>({ method: 'GET', controller, endpoint, config }),
    post: <TResponse, TBody = unknown>(controller: string, endpoint = '', body?: TBody, config?: AxiosRequestConfig) =>
      request<TResponse, TBody>({ method: 'POST', controller, endpoint, body, config }),
    put: <TResponse, TBody = unknown>(controller: string, endpoint = '', body?: TBody, config?: AxiosRequestConfig) =>
      request<TResponse, TBody>({ method: 'PUT', controller, endpoint, body, config }),
    patch: <TResponse, TBody = unknown>(controller: string, endpoint = '', body?: TBody, config?: AxiosRequestConfig) =>
      request<TResponse, TBody>({ method: 'PATCH', controller, endpoint, body, config }),
    remove: <TResponse = void>(controller: string, endpoint = '', config?: AxiosRequestConfig) =>
      request<TResponse>({ method: 'DELETE', controller, endpoint, config })
  }), [request])
}
