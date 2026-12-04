
import { useEffect, useMemo, useState } from 'react';
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import {
  deleteDepartment,
  getDepartments,
} from '../services/departmentService';
import { getErrorMessage } from '../services/api';
import Loading from '../components/Loading';

function getInitials(name) {
  return name
    ?.split(' ')
    .filter(Boolean)
    .slice(0, 2)
    .map((word) => word.charAt(0))
    .join('')
    .toUpperCase() || 'D';
}

function Departments() {
  const { isAdmin } = useAuth();

  const [departments, setDepartments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState('');
  const [departmentToDelete, setDepartmentToDelete] = useState(null);
  const [deleting, setDeleting] = useState(false);
  const [refreshKey, setRefreshKey] = useState(0);
  const [search, setSearch] = useState('');

  useEffect(() => {
    let ignore = false;

    async function loadDepartments() {
      try {
        setLoading(true);
        setErrorMessage('');

        const result = await getDepartments();

        if (!ignore) {
          setDepartments(result);
        }
      } catch (error) {
        if (!ignore) {
          setErrorMessage(getErrorMessage(error));
        }
      } finally {
        if (!ignore) {
          setLoading(false);
        }
      }
    }

    loadDepartments();

    return () => {
      ignore = true;
    };
  }, [refreshKey]);

  const filteredDepartments = useMemo(() => {
    const term = search.trim().toLowerCase();

    if (!term) return departments;

    return departments.filter((department) =>
      department.name?.toLowerCase().includes(term) ||
      department.description?.toLowerCase().includes(term) ||
      String(department.id).includes(term)
    );
  }, [departments, search]);

  async function handleDelete() {
    if (!departmentToDelete) return;

    try {
      setDeleting(true);

      await deleteDepartment(departmentToDelete.id);

      setDepartmentToDelete(null);
      setRefreshKey((current) => current + 1);
    } catch (error) {
      setErrorMessage(getErrorMessage(error));
      setDepartmentToDelete(null);
    } finally {
      setDeleting(false);
    }
  }

  return (
    <div className="departments-page">

      {/* Page Header */}
      <div className="departments-page-header">
        <div>
          <span className="dashboard-eyebrow">
            ORGANIZATION MANAGEMENT
          </span>

          <h2>Departments</h2>

          <p>
            Organize and manage your company's departments.
          </p>
        </div>

        {isAdmin && (
          <Link
            to="/departments/add"
            className="dashboard-primary-action"
          >
            <i className="bi bi-plus-lg"></i>
            Add Department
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

      {/* Summary */}
      <div className="department-summary-grid">
        <div className="department-summary-card">
          <div className="department-summary-icon">
            <i className="bi bi-building"></i>
          </div>

          <div>
            <span>TOTAL DEPARTMENTS</span>
            <h3>{departments.length}</h3>
          </div>
        </div>

        <div className="department-summary-card">
          <div className="department-summary-icon department-summary-search-icon">
            <i className="bi bi-search"></i>
          </div>

          <div>
            <span>SEARCH RESULTS</span>
            <h3>{filteredDepartments.length}</h3>
          </div>
        </div>
      </div>

      {/* Department Directory */}
      <section className="department-directory-card">

        <div className="department-directory-header">
          <div>
            <h5>Department Directory</h5>
            <p>View and manage all organizational departments</p>
          </div>

          <div className="department-total-badge">
            <i className="bi bi-building"></i>
            {departments.length} Departments
          </div>
        </div>

        {/* Search */}
        <div className="department-search-section">
          <div className="department-search-input">
            <i className="bi bi-search"></i>

            <input
              type="text"
              className="form-control"
              placeholder="Search by department name, description or ID..."
              value={search}
              onChange={(event) => setSearch(event.target.value)}
              aria-label="Search departments"
            />

            {search && (
              <button
                type="button"
                className="department-search-clear"
                onClick={() => setSearch('')}
                aria-label="Clear search"
              >
                <i className="bi bi-x-lg"></i>
              </button>
            )}
          </div>
        </div>

        {loading ? (
          <div className="department-loading">
            <Loading message="Loading departments..." />
          </div>
        ) : filteredDepartments.length === 0 ? (
          <div className="department-empty-state">
            <i className="bi bi-building-x"></i>

            <h5>
              {departments.length === 0
                ? 'No departments yet'
                : 'No matching departments'}
            </h5>

            <p>
              {departments.length === 0
                ? 'Departments will appear here once created.'
                : 'Try searching with a different name or keyword.'}
            </p>

            {search ? (
              <button
                type="button"
                className="employee-clear-button"
                onClick={() => setSearch('')}
              >
                Clear Search
              </button>
            ) : isAdmin ? (
              <Link
                to="/departments/add"
                className="dashboard-primary-action"
              >
                <i className="bi bi-plus-lg"></i>
                Add Department
              </Link>
            ) : null}
          </div>
        ) : (
          <div className="table-responsive">
            <table className="table department-directory-table align-middle">
              <thead>
                <tr>
                  <th>ID</th>
                  <th>DEPARTMENT</th>
                  <th>DESCRIPTION</th>
                  {isAdmin && <th>ACTIONS</th>}
                </tr>
              </thead>

              <tbody>
                {filteredDepartments.map((department) => (
                  <tr key={department.id}>
                    <td className="department-id">
                      #{department.id}
                    </td>

                    <td>
                      <div className="department-profile">
                        <div className="department-avatar">
                          {getInitials(department.name)}
                        </div>

                        <div>
                          <strong>{department.name}</strong>
                          <small>
                            Department #{department.id}
                          </small>
                        </div>
                      </div>
                    </td>

                    <td className="department-description">
                      {department.description || '-'}
                    </td>

                    {isAdmin && (
                      <td>
                        <div className="department-row-actions">
                          <Link
                            to={`/departments/edit/${department.id}`}
                            className="employee-action-edit"
                            title="Edit department"
                            aria-label={`Edit ${department.name}`}
                          >
                            <i className="bi bi-pencil-square"></i>
                          </Link>

                          <button
                            type="button"
                            className="employee-action-delete"
                            title="Delete department"
                            aria-label={`Delete ${department.name}`}
                            onClick={() => setDepartmentToDelete(department)}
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

        {!loading && departments.length > 0 && (
          <div className="department-directory-footer">
            Showing {filteredDepartments.length} of {departments.length} departments
          </div>
        )}
      </section>

      {/* Delete Confirmation */}
      {departmentToDelete && (
        <div
          className="employee-modal-backdrop"
          role="presentation"
          onClick={() => {
            if (!deleting) setDepartmentToDelete(null);
          }}
        >
          <div
            className="employee-delete-modal"
            role="dialog"
            aria-modal="true"
            aria-labelledby="deleteDepartmentTitle"
            onClick={(event) => event.stopPropagation()}
          >
            <div className="employee-delete-icon">
              <i className="bi bi-trash3"></i>
            </div>

            <h5 id="deleteDepartmentTitle">
              Delete Department?
            </h5>

            <p>
              Are you sure you want to delete{' '}
              <strong>{departmentToDelete.name}</strong>?
              Employees in this department will no longer be assigned to it.
              This action cannot be undone.
            </p>

            <div className="employee-delete-actions">
              <button
                type="button"
                className="employee-clear-button"
                onClick={() => setDepartmentToDelete(null)}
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
                    Delete Department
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

export default Departments;
