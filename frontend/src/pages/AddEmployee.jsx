
import { useEffect, useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { createEmployee } from '../services/employeeService';
import { getDepartments } from '../services/departmentService';
import { getErrorMessage } from '../services/api';
import Loading from '../components/Loading';

const emptyForm = {
  firstName: '',
  lastName: '',
  email: '',
  phone: '',
  salary: '',
  hireDate: '',
  departmentId: '',
};

function validateForm(form) {
  const errors = {};

  if (!form.firstName.trim()) errors.firstName = 'First name is required.';
  else if (form.firstName.trim().length > 50) errors.firstName = 'Maximum 50 characters allowed.';

  if (!form.lastName.trim()) errors.lastName = 'Last name is required.';
  else if (form.lastName.trim().length > 50) errors.lastName = 'Maximum 50 characters allowed.';

  if (!form.email.trim()) errors.email = 'Email is required.';
  else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(form.email.trim())) errors.email = 'Enter a valid email address.';

  const digits = form.phone.replace(/\D/g, '');
  if (!form.phone.trim()) errors.phone = 'Phone is required.';
  else if (digits.length < 7 || digits.length > 15) errors.phone = 'Enter a valid phone number.';

  if (form.salary === '') errors.salary = 'Salary is required.';
  else if (Number.isNaN(Number(form.salary)) || Number(form.salary) < 0 || Number(form.salary) > 10000000) errors.salary = 'Salary must be between 0 and 10,000,000.';

  if (!form.hireDate) errors.hireDate = 'Hire date is required.';
  if (!form.departmentId) errors.departmentId = 'Department is required.';

  return errors;
}

function AddEmployee() {
  const navigate = useNavigate();
  const { isAdmin } = useAuth();

  const [form, setForm] = useState(emptyForm);
  const [departments, setDepartments] = useState([]);
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [errorMessage, setErrorMessage] = useState('');
  const [createdEmployee, setCreatedEmployee] = useState(null);

  useEffect(() => {
    let ignore = false;

    async function loadDepartments() {
      try {
        const result = await getDepartments();
        if (!ignore) setDepartments(result);
      } catch (error) {
        if (!ignore) setErrorMessage(getErrorMessage(error));
      } finally {
        if (!ignore) setLoading(false);
      }
    }

    loadDepartments();
    return () => { ignore = true; };
  }, []);

  if (!isAdmin) return null;

  function handleChange(event) {
    const { name, value } = event.target;
    setForm((current) => ({ ...current, [name]: value }));
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setErrorMessage('');

    const nextErrors = validateForm(form);
    setErrors(nextErrors);
    if (Object.keys(nextErrors).length) return;

    const employee = {
      firstName: form.firstName.trim(),
      lastName: form.lastName.trim(),
      email: form.email.trim(),
      phone: form.phone.trim(),
      salary: Number(form.salary),
      hireDate: form.hireDate,
      departmentId: Number(form.departmentId),
    };

    try {
      setSaving(true);
      const result = await createEmployee(employee);
      setCreatedEmployee(result);
      setForm(emptyForm);
      setErrors({});
    } catch (error) {
      setErrorMessage(getErrorMessage(error));
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="modern-form-page">
      <div className="modern-form-header">
        <div>
          <span className="dashboard-eyebrow">WORKFORCE MANAGEMENT</span>
          <h2>Add Employee</h2>
          <p>Create a new employee record and login account.</p>
        </div>
        <Link to="/employees" className="form-back-button">
          <i className="bi bi-arrow-left"></i> Back to Employees
        </Link>
      </div>

      {errorMessage && (
        <div className="alert alert-danger" role="alert">{errorMessage}</div>
      )}

      {createdEmployee && (
        <div className="employee-created-card">
          <div className="created-success-icon"><i className="bi bi-check-lg"></i></div>
          <h5>Employee Created Successfully!</h5>
          <p>Employee: <strong>{createdEmployee.employee.firstName} {createdEmployee.employee.lastName}</strong></p>
          <p>Email: <strong>{createdEmployee.employee.email}</strong></p>
          <label className="form-label">Temporary Password</label>
          <div className="input-group">
            <input className="form-control" value={createdEmployee.temporaryPassword} readOnly />
            <button
              type="button"
              className="dashboard-primary-action"
              onClick={() => navigator.clipboard.writeText(createdEmployee.temporaryPassword)}
            >
              <i className="bi bi-clipboard"></i> Copy
            </button>
          </div>
          <p className="created-warning">
            Save this password securely. It will not be shown again.
            The employee must change it during first login.
          </p>
          <button className="dashboard-primary-action" onClick={() => navigate('/employees')}>
            Go to Employees
          </button>
        </div>
      )}

      <section className="modern-form-card">
        <div className="modern-form-card-header">
          <div className="modern-form-icon"><i className="bi bi-person-plus"></i></div>
          <div>
            <h5>Employee Information</h5>
            <p>Enter the employee's personal and employment details.</p>
          </div>
        </div>

        {loading ? (
          <Loading message="Loading departments..." />
        ) : createdEmployee ? null : (
          <form onSubmit={handleSubmit} noValidate>
            <div className="modern-form-grid">
              <div className="modern-field">
                <label htmlFor="firstName">First Name *</label>
                <input id="firstName" name="firstName" maxLength="50" className={`form-control ${errors.firstName ? 'is-invalid' : ''}`} value={form.firstName} onChange={handleChange} placeholder="Enter first name" />
                {errors.firstName && <div className="invalid-feedback">{errors.firstName}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="lastName">Last Name *</label>
                <input id="lastName" name="lastName" maxLength="50" className={`form-control ${errors.lastName ? 'is-invalid' : ''}`} value={form.lastName} onChange={handleChange} placeholder="Enter last name" />
                {errors.lastName && <div className="invalid-feedback">{errors.lastName}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="email">Email Address *</label>
                <input id="email" name="email" type="email" className={`form-control ${errors.email ? 'is-invalid' : ''}`} value={form.email} onChange={handleChange} placeholder="employee@company.com" />
                {errors.email && <div className="invalid-feedback">{errors.email}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="phone">Phone Number *</label>
                <input id="phone" name="phone" type="tel" className={`form-control ${errors.phone ? 'is-invalid' : ''}`} value={form.phone} onChange={handleChange} placeholder="9876543210" />
                {errors.phone && <div className="invalid-feedback">{errors.phone}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="salary">Salary (₹) *</label>
                <input id="salary" name="salary" type="number" min="0" max="10000000" step="0.01" className={`form-control ${errors.salary ? 'is-invalid' : ''}`} value={form.salary} onChange={handleChange} placeholder="Enter salary" />
                {errors.salary && <div className="invalid-feedback">{errors.salary}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="hireDate">Hire Date *</label>
                <input id="hireDate" name="hireDate" type="date" className={`form-control ${errors.hireDate ? 'is-invalid' : ''}`} value={form.hireDate} onChange={handleChange} />
                {errors.hireDate && <div className="invalid-feedback">{errors.hireDate}</div>}
              </div>

              <div className="modern-field full-width-field">
                <label htmlFor="departmentId">Department *</label>
                <select id="departmentId" name="departmentId" className={`form-select ${errors.departmentId ? 'is-invalid' : ''}`} value={form.departmentId} onChange={handleChange}>
                  <option value="">Select a department</option>
                  {departments.map((department) => (
                    <option key={department.id} value={department.id}>{department.name}</option>
                  ))}
                </select>
                {errors.departmentId && <div className="invalid-feedback">{errors.departmentId}</div>}
              </div>
            </div>

            <div className="modern-form-footer">
              <Link to="/employees" className="employee-clear-button">Cancel</Link>
              <button type="submit" className="dashboard-primary-action" disabled={saving}>
                {saving ? <><span className="spinner-border spinner-border-sm"></span> Creating...</> : <><i className="bi bi-person-plus"></i> Create Employee</>}
              </button>
            </div>
          </form>
        )}
      </section>
    </div>
  );
}

export default AddEmployee;
