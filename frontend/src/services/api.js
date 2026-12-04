import axios from 'axios';

const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL,
});

// Attach the saved JWT to every request that needs authentication.
api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token');

  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }

  return config;
});

api.interceptors.response.use(
  (response) => response,
  (error) => {
    const isLoginRequest = error.config?.url?.includes('/Auth/login');

    if (error.response?.status === 401 && !isLoginRequest) {
      localStorage.removeItem('token');
      localStorage.removeItem('user');

      if (window.location.pathname !== '/') {
        window.location.href = '/';
      }
    }

    return Promise.reject(error);
  }
);

export function getErrorMessage(error) {
  if (!error.response) {
    return 'Unable to connect to the server. Please check that the API is running.';
  }

  const data = error.response.data;

  if (typeof data === 'string' && data.trim()) {
    return data;
  }

  if (data?.message) {
    return data.message;
  }

  if (data?.errors && typeof data.errors === 'object') {
    const messages = Object.values(data.errors).flat().filter(Boolean);

    if (messages.length > 0) {
      return messages.join(' ');
    }
  }

  if (data?.title) {
    return data.title;
  }

  if (error.response.status === 401) {
    return 'Invalid email or password.';
  }

  if (error.response.status === 403) {
    return 'You do not have permission to perform this action.';
  }

  if (error.response.status === 404) {
    return 'The requested record was not found.';
  }

  return 'Something went wrong. Please try again.';
}

export default api;
