import api from './api';

export async function getEmployees({
  search,
  departmentId,
  minSalary,
  maxSalary,
  sortBy,
  sortOrder,
  page = 1,
  pageSize = 10,
} = {}) {
  const params = {
    page,
    pageSize,
  };

  if (search) {
    params.search = search;
  }

  if (departmentId) {
    params.departmentId = departmentId;
  }

  if (minSalary !== '' && minSalary !== null && minSalary !== undefined) {
    params.minSalary = minSalary;
  }

  if (maxSalary !== '' && maxSalary !== null && maxSalary !== undefined) {
    params.maxSalary = maxSalary;
  }

  if (sortBy) {
    params.sortBy = sortBy;
  }

  if (sortOrder) {
    params.sortOrder = sortOrder;
  }

  const response = await api.get('/Employees', { params });
  return response.data;
}

export async function getEmployeeById(id) {
  const response = await api.get(`/Employees/${id}`);
  return response.data;
}

export async function createEmployee(employee) {
  const response = await api.post('/Employees', employee);
  return response.data;
}

export async function updateEmployee(id, employee) {
  const response = await api.put(`/Employees/${id}`, employee);
  return response.data;
}

export async function deleteEmployee(id) {
  await api.delete(`/Employees/${id}`);
}
