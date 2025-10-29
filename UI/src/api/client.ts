import { Api } from './api';

// Create API client instance with base URL from environment
export const apiClient = new Api({
  baseURL: import.meta.env.VITE_API_URL || 'http://localhost:5010',
});
