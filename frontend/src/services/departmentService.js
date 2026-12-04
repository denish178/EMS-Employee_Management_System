import api from './api';

export async function getDepartments() {
  const response = await api.get('/Departments');
  return response.data;
}

export async function getDepartmentById(id) {
  const response = await api.get(`/Departments/${id}`);
  return response.data;
}

export async function createDepartment(department) {
  const response = await api.post('/Departments', department);
  return response.data;
}

export async function updateDepartment(id, department) {
  const response = await api.put(`/Departments/${id}`, department);
  return response.data;
}

export async function deleteDepartment(id) {
  await api.delete(`/Departments/${id}`);
}
