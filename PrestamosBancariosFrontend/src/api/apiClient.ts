import axios from 'axios'
import { ApiConfig } from '../config/apiConfig'
import { StorageKeys } from '../constants/storageKeys'
import { Session } from '../models/authModels'

export const apiClient = axios.create({
  baseURL: ApiConfig.baseUrl,
  timeout: ApiConfig.timeoutInMilliseconds
})

apiClient.interceptors.request.use(config => {
  const storedSession = sessionStorage.getItem(StorageKeys.Session)
  if (storedSession) {
    const session = JSON.parse(storedSession) as Session
    config.headers.Authorization = `Bearer ${session.accessToken}`
  }
  return config
})

apiClient.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401) {
      sessionStorage.removeItem(StorageKeys.Session)
      if (location.pathname !== '/login') location.assign('/login')
    }
    return Promise.reject(error)
  }
)
