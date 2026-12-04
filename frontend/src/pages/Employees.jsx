
import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { deleteEmployee, getEmployees } from '../services/employeeService';
import { getDepartments } from '../services/departmentService';
import { getErrorMessage } from '../services/api';
import Loading from '../components/Loading';

const PAGE_SIZE = 10;

function formatDate(value) {
  if (!value) return '-';

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) return '-';

  return date.toLocaleDateString('en-IN', {
    day: '2-digit',
    month: 'short',
    year: 'numeric',
  });
}

function formatSalary(value) {
  return Number(value).toLocaleString('en-IN', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2,
  });
}

function getInitials(firstName, lastName) {
  return `${firstName?.charAt(0) || ''}${lastName?.charAt(0) || ''}`.toUpperCase();
}

function Employees() {
  const { isAdmin } = useAuth();

  const [employees, setEmployees] = useState([]);
  const [departments, setDepartments] = useState([]);
  const [page, setPage] = useState(1);
  const [totalPages, setTotalPages] = useState(0);
  const [totalRecords, setTotalRecords] = useState(0);
  const [loading, setLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState('');
  const [employeeToDelete, setEmployeeToDelete] = useState(null);
  const [deleting, setDeleting] = useState(false);

  const [search, setSearch] = useState('');
  const [departmentId, setDepartmentId] = useState('');
  const [minSalary, setMinSalary] = useState('');
  const [maxSalary, setMaxSalary] = useState('');
  const [sortBy, setSortBy] = useState('');
  const [sortOrder, setSortOrder] = useState('asc');

  const [appliedFilters, setAppliedFilters] = useState({
    search: '',
    departmentId: '',
    minSalary: '',
    maxSalary: '',
  });

  const [filterError, setFilterError] = useState('');

  useEffect(() => {
    let ignore = false;

    async function loadDepartments() {
      try {
        const result = await getDepartments();

        if (!ignore) setDepartments(result);
      } catch (error) {
        if (!ignore) setErrorMessage(getErrorMessage(error));
      }
    }

    loadDepartments();

    return () => {
      ignore = true;
    };
  }, []);

  useEffect(() => {
    let ignore = false;

    async function loadEmployees() {
      try {
        setLoading(true);
        setErrorMessage('');

        const result = await getEmployees({
          search: appliedFilters.search,
          departmentId: appliedFilters.departmentId,
          minSalary: appliedFilters.minSalary,
          maxSalary: appliedFilters.maxSalary,
          sortBy,
          sortOrder,
          page,
          pageSize: PAGE_SIZE,
        });

        if (ignore) return;

        setEmployees(result.employees || []);
        setTotalPages(result.totalPages || 0);
        setTotalRecords(result.totalRecords || 0);
      } catch (error) {
        if (!ignore) setErrorMessage(getErrorMessage(error));
      } finally {
        if (!ignore) setLoading(false);
      }
    }

    loadEmployees();

    return () => {
      ignore = true;
    };
  }, [appliedFilters, sortBy, sortOrder, page]);

  function handleApplyFilters(event) {
    event.preventDefault();

    if (
      minSalary !== '' &&
      maxSalary !== '' &&
      Number(minSalary) > Number(maxSalary)
    ) {
      setFilterError(
        'Minimum salary cannot be greater than maximum salary.'
      );
      return;
    }

    setFilterError('');
    setPage(1);

    setAppliedFilters({
      search: search.trim(),
      departmentId,
      minSalary,
      maxSalary,
    });
  }

  function handleClearFilters() {
    setSearch('');
    setDepartmentId('');
    setMinSalary('');
    setMaxSalary('');
    setSortBy('');
    setSortOrder('asc');
    setFilterError('');
    setPage(1);

    setAppliedFilters({
      search: '',
      departmentId: '',
      minSalary: '',
      maxSalary: '',
    });
  }

  async function handleDelete() {
    if (!employeeToDelete) return;

    try {
      setDeleting(true);

      await deleteEmployee(employeeToDelete.id);
      setEmployeeToDelete(null);

      if (employees.length === 1 && page > 1) {
        setPage(page - 1);
      } else {
        setAppliedFilters((current) => ({ ...current }));
      }
    } catch (error) {
      setErrorMessage(getErrorMessage(error));
      setEmployeeToDelete(null);
    } finally {
      setDeleting(false);
    }
  }

  return (
    <div className="employees-page">

      {/* Page Header */}
      <div className="employees-page-header">
        <div>
          <span className="dashboard-eyebrow">
            WORKFORCE MANAGEMENT
          </span>
          <h2>Employees</h2>
          <p>View, search and manage your employee records.</p>
        </div>

        {isAdmin && (
          <Link
            to="/employees/add"
            className="dashboard-primary-action"
          >
            <i className="bi bi-person-plus-fill"></i>
            Add Employee
          </Link>
        )}
      </div>

      {/* Error */}
      {errorMessage && (
        <div className="alert alert-danger" role="alert">
          <i className="bi bi-exclamation-circle me-2"></i>
          {errorMessage}
        </div>
      )}

      {/* Filters */}
      <section className="employee-filter-card">
        <div className="employee-card-heading">
          <div className="employee-filter-heading-icon">
            <i className="bi bi-funnel"></i>
          </div>

          <div>
            <h5>Search & Filters</h5>
            <p>Find employees using different criteria</p>
          </div>
        </div>

        <form onSubmit={handleApplyFilters}>
          <div className="employee-filter-grid">

            <div className="employee-filter-field">
              <label htmlFor="search">Search employees</label>
              <div className="employee-input-wrapper">
                <i className="bi bi-search"></i>
                <input
                  id="search"
                  type="text"
                  className="form-control"
                  placeholder="Name or email"
                  value={search}
                  onChange={(event) => setSearch(event.target.value)}
                />
              </div>
            </div>

            <div className="employee-filter-field">
              <label htmlFor="department">Department</label>
              <select
                id="department"
                className="form-select"
                value={departmentId}
                onChange={(event) => setDepartmentId(event.target.value)}
              >
                <option value="">All departments</option>
                {departments.map((department) => (
                  <option key={department.id} value={department.id}>
                    {department.name}
                  </option>
                ))}
              </select>
            </div>

            <div className="employee-filter-field">
              <label htmlFor="minSalary">Minimum salary</label>
              <input
                id="minSalary"
                type="number"
                min="0"
                className="form-control"
                placeholder="Minimum"
                value={minSalary}
                onChange={(event) => setMinSalary(event.target.value)}
              />
            </div>

            <div className="employee-filter-field">
              <label htmlFor="maxSalary">Maximum salary</label>
              <input
                id="maxSalary"
                type="number"
                min="0"
                className="form-control"
                placeholder="Maximum"
                value={maxSalary}
                onChange={(event) => setMaxSalary(event.target.value)}
              />
            </div>

            <div className="employee-filter-field">
              <label htmlFor="sortBy">Sort by</label>
              <select
                id="sortBy"
                className="form-select"
                value={sortBy}
                onChange={(event) => {
                  setSortBy(event.target.value);
                  setPage(1);
                }}
              >
                <option value="">ID</option>
                <option value="firstname">First Name</option>
                <option value="lastname">Last Name</option>
                <option value="salary">Salary</option>
                <option value="hiredate">Hire Date</option>
                <option value="department">Department</option>
              </select>
            </div>

            <div className="employee-filter-field">
              <label htmlFor="sortOrder">Sort order</label>
              <select
                id="sortOrder"
                className="form-select"
                value={sortOrder}
                onChange={(event) => {
                  setSortOrder(event.target.value);
                  setPage(1);
                }}
              >
                <option value="asc">Ascending</option>
                <option value="desc">Descending</option>
              </select>
            </div>

          </div>

          {filterError && (
            <div className="alert alert-warning mt-3 mb-0">
              {filterError}
            </div>
          )}

          <div className="employee-filter-actions">
            <button type="submit" className="dashboard-primary-action">
              <i className="bi bi-search"></i>
              Apply Filters
            </button>

            <button
              type="button"
              className="employee-clear-button"
              onClick={handleClearFilters}
            >
              <i className="bi bi-arrow-counterclockwise"></i>
              Clear Filters
            </button>
          </div>
        </form>
      </section>

      {/* Employee Table */}
      <section className="employee-list-card">

        <div className="employee-list-header">
          <div>
            <h5>Employee Directory</h5>
            <p>Manage and view all registered employees</p>
          </div>

          <div className="employee-total-badge">
            <i className="bi bi-people"></i>
            {totalRecords} Employees
          </div>
        </div>

        {loading ? (
          <div className="employee-loading">
            <Loading message="Loading employees..." />
          </div>
        ) : employees.length === 0 ? (
          <div className="employee-empty-state">
            <i className="bi bi-person-x"></i>
            <h5>No employees found</h5>
            <p>Try changing your search or filter criteria.</p>
            <button
              type="button"
              className="employee-clear-button"
              onClick={handleClearFilters}
            >
              Clear Filters
            </button>
          </div>
        ) : (
          <div className="table-responsive">
            <table className="table employee-directory-table align-middle">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>EMPLOYEE</th>
                  <th>EMAIL</th>
                  <th>PHONE</th>
                  <th>SALARY</th>
                  <th>HIRE DATE</th>
                  <th>DEPARTMENT</th>
                  {isAdmin && <th>ACTIONS</th>}
                </tr>
              </thead>

              <tbody>
                {employees.map((employee) => (
                  <tr key={employee.id}>
                    <td className="employee-id">
                      #{employee.id}
                    </td>

                    <td>
                      <div className="employee-directory-profile">
                        <div className="employee-directory-avatar">
                          {getInitials(
                            employee.firstName,
                            employee.lastName
                          )}
                        </div>

                        <div>
                          <strong>
                            {employee.firstName} {employee.lastName}
                          </strong>
                          <small>
                            Employee #{employee.id}
                          </small>
                        </div>
                      </div>
                    </td>

                    <td className="employee-directory-email">
                      {employee.email}
                    </td>

                    <td>{employee.phone || '-'}</td>

                    <td className="employee-directory-salary">
                      ₹{formatSalary(employee.salary)}
                    </td>

                    <td>{formatDate(employee.hireDate)}</td>

                    <td>
                      <span className="employee-department-badge">
                        {employee.departmentName || '-'}
                      </span>
                    </td>

                    {isAdmin && (
                      <td>
                        <div className="employee-row-actions">
                          <Link
                            to={`/employees/edit/${employee.id}`}
                            className="employee-action-edit"
                            title="Edit employee"
                            aria-label={`Edit ${employee.firstName}`}
                          >
                            <i className="bi bi-pencil-square"></i>
                          </Link>

                          <button
                            type="button"
                            className="employee-action-delete"
                            title="Delete employee"
                            aria-label={`Delete ${employee.firstName}`}
                            onClick={() => setEmployeeToDelete(employee)}
                          >
                            <i className="bi bi-trash3"></i>
                          </button>
                        </div>
                      </td>
                    )}
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {/* Pagination */}
        <div className="employee-pagination">
          <span>
            Showing {employees.length} of {totalRecords} employees
          </span>

          {totalPages > 1 && (
            <div className="employee-pagination-controls">
              <button
                type="button"
                className="employee-page-button"
                disabled={page <= 1 || loading}
                onClick={() => setPage(page - 1)}
              >
                <i className="bi bi-chevron-left"></i>
                Previous
              </button>

              <span className="employee-page-indicator">
                Page {page} of {totalPages}
              </span>

              <button
                type="button"
                className="employee-page-button"
                disabled={page >= totalPages || loading}
                onClick={() => setPage(page + 1)}
              >
                Next
                <i className="bi bi-chevron-right"></i>
              </button>
            </div>
          )}
        </div>
      </section>

      {/* Delete Confirmation Modal */}
      {employeeToDelete && (
        <div
          className="employee-modal-backdrop"
          role="presentation"
          onClick={() => {
            if (!deleting) setEmployeeToDelete(null);
          }}
        >
          <div
            className="employee-delete-modal"
            role="dialog"
            aria-modal="true"
            aria-labelledby="deleteEmployeeTitle"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="employee-delete-icon">
              <i className="bi bi-trash3"></i>
            </div>

            <h5 id="deleteEmployeeTitle">Delete Employee?</h5>

            <p>
              Are you sure you want to delete{' '}
              <strong>
                {employeeToDelete.firstName} {employeeToDelete.lastName}
              </strong>
              ? This action cannot be undone.
            </p>

            <div className="employee-delete-actions">
              <button
                type="button"
                className="employee-clear-button"
                onClick={() => setEmployeeToDelete(null)}
                disabled={deleting}
              >
                Cancel
              </button>

              <button
                type="button"
                className="employee-confirm-delete"
                onClick={handleDelete}
                disabled={deleting}
              >
                {deleting ? (
                  <>
                    <span className="spinner-border spinner-border-sm"></span>
                    Deleting...
                  </>
                ) : (
                  <>
                    <i className="bi bi-trash3"></i>
                    Delete Employee
                  </>
                )}
              </button>
            </div>
          </div>
        </div>
      )}

    </div>
  );
}

export default Employees;
