
import { useEffect, useState } from 'react';
import { Link } from 'react-router-dom';
import { getEmployees } from '../services/employeeService';
import { getDepartments } from '../services/departmentService';
import { getErrorMessage } from '../services/api';
import Loading from '../components/Loading';
import { useAuth } from '../context/AuthContext';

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

function getInitials(firstName, lastName) {
  return `${firstName?.charAt(0) || ''}${lastName?.charAt(0) || ''}`.toUpperCase();
}

function Dashboard() {
  const [totalEmployees, setTotalEmployees] = useState(0);
  const [totalDepartments, setTotalDepartments] = useState(0);
  const [recentEmployees, setRecentEmployees] = useState([]);
  const [loading, setLoading] = useState(true);
  const [errorMessage, setErrorMessage] = useState('');
  const { isAdmin } = useAuth();

  useEffect(() => {
    let ignore = false;

    async function loadDashboard() {
      try {
        setLoading(true);
        setErrorMessage('');

        const [employeePage, departments] = await Promise.all([
          getEmployees({
            page: 1,
            pageSize: 5,
            sortBy: 'hiredate',
            sortOrder: 'desc',
          }),
          getDepartments(),
        ]);

        if (ignore) return;

        setTotalEmployees(employeePage.totalRecords || 0);
        setRecentEmployees(employeePage.employees || []);
        setTotalDepartments(departments.length);
      } catch (error) {
        if (!ignore) {
          setErrorMessage(getErrorMessage(error));
        }
      } finally {
        if (!ignore) setLoading(false);
      }
    }

    loadDashboard();

    return () => {
      ignore = true;
    };
  }, []);

  return (
    <div className="dashboard-page">
      <div className="dashboard-welcome">
        <div>
          <span className="dashboard-eyebrow">WORKSPACE OVERVIEW</span>
          <h2>Dashboard</h2>
          <p>Here's what's happening with your organization.</p>
        </div>


        <div className="dashboard-actions">
  <Link to="/employees" className="dashboard-secondary-action">
    <i className="bi bi-people"></i>
    View Employees
  </Link>

  {isAdmin ? (
    <>
      <Link to="/departments/add" className="dashboard-primary-action">
        <i className="bi bi-plus-lg"></i>
        Add Department
      </Link>

      <Link to="/employees/add" className="dashboard-primary-action">
        <i className="bi bi-person-plus-fill"></i>
        Add Employee
      </Link>
    </>
  ) : (
    <Link to="/departments" className="dashboard-secondary-action">
      <i className="bi bi-building"></i>
      View Departments
    </Link>
  )}
</div>

      </div>



      {errorMessage && (
        <div className="alert alert-danger" role="alert">
          <i className="bi bi-exclamation-circle me-2"></i>
          {errorMessage}
        </div>
      )}

      {loading ? (
        <Loading message="Loading dashboard..." />
      ) : (
        <>
          <div className="dashboard-stats">
            <div className="dashboard-stat-card">
              <div className="stat-card-top">
                <div className="stat-icon employees-icon">
                  <i className="bi bi-people-fill"></i>
                </div>
                <span className="stat-label">EMPLOYEES</span>
              </div>

              <h3>{totalEmployees.toLocaleString('en-IN')}</h3>
              <p>Total registered employees</p>
              <Link to="/employees" className="stat-link">
                View employees <i className="bi bi-arrow-up-right"></i>
              </Link>
            </div>

            <div className="dashboard-stat-card">
              <div className="stat-card-top">
                <div className="stat-icon departments-icon">
                  <i className="bi bi-building"></i>
                </div>
                <span className="stat-label">DEPARTMENTS</span>
              </div>

              <h3>{totalDepartments.toLocaleString('en-IN')}</h3>
              <p>Active organizational departments</p>
              <Link to="/departments" className="stat-link">
                View departments <i className="bi bi-arrow-up-right"></i>
              </Link>
            </div>
          </div>

          <section className="dashboard-table-card">
            <div className="dashboard-section-header">
              <div>
                <h5>Recently Hired Employees</h5>
                <p>Your latest employee additions</p>
              </div>

              <Link to="/employees" className="dashboard-view-all">
                View all <i className="bi bi-arrow-right"></i>
              </Link>
            </div>

            {recentEmployees.length === 0 ? (
              <div className="dashboard-empty-state">
                <i className="bi bi-people"></i>
                <h6>No employees yet</h6>
                <p>Employee records will appear here once added.</p>
                <Link to="/employees" className="dashboard-primary-action">
                  View Employees
                </Link>
              </div>
            ) : (
              <div className="table-responsive">
                <table className="table dashboard-table align-middle">
                  <thead>
                    <tr>
                      <th>EMPLOYEE</th>
                      <th>EMAIL ADDRESS</th>
                      <th>DEPARTMENT</th>
                      <th>HIRE DATE</th>
                    </tr>
                  </thead>

                  <tbody>
                    {recentEmployees.map((employee) => (
                      <tr key={employee.id}>
                        <td>
                          <div className="employee-table-profile">
                            <div className="employee-table-avatar">
                              {getInitials(employee.firstName, employee.lastName)}
                            </div>
                            <strong>
                              {employee.firstName} {employee.lastName}
                            </strong>
                          </div>
                        </td>

                        <td className="employee-email">
                          {employee.email}
                        </td>

                        <td>
                          <span className="department-tag">
                            {employee.departmentName || '-'}
                          </span>
                        </td>

                        <td className="employee-hire-date">
                          {formatDate(employee.hireDate)}
                        </td>
                      </tr>
                    ))}
                  </tbody>
                </table>
              </div>
            )}
          </section>
        </>
      )}
    </div>
  );
}

export default Dashboard;
