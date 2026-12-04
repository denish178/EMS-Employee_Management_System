
import { useEffect, useState } from 'react';
import { Link, Navigate, useNavigate, useParams } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getEmployeeById, updateEmployee } from '../services/employeeService';
import { getDepartments } from '../services/departmentService';
import { getErrorMessage } from '../services/api';
import Loading from '../components/Loading';

function toDateInputValue(value) {
  return value ? String(value).slice(0, 10) : '';
}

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

function EditEmployee() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { isAdmin } = useAuth();

  const [form, setForm] = useState({
    firstName: '', lastName: '', email: '', phone: '',
    salary: '', hireDate: '', departmentId: '',
  });
  const [errors, setErrors] = useState({});
  const [departments, setDepartments] = useState([]);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [errorMessage, setErrorMessage] = useState('');

  useEffect(() => {
    let ignore = false;

    async function loadEmployee() {
      try {
        setLoading(true);
        setErrorMessage('');

        const [employee, departmentList] = await Promise.all([
          getEmployeeById(id),
          getDepartments(),
        ]);

        if (ignore) return;

        setDepartments(departmentList);
        setForm({
          firstName: employee.firstName || '',
          lastName: employee.lastName || '',
          email: employee.email || '',
          phone: employee.phone || '',
          salary: employee.salary ?? '',
          hireDate: toDateInputValue(employee.hireDate),
          departmentId: employee.departmentId ? String(employee.departmentId) : '',
        });
      } catch (error) {
        if (!ignore) setErrorMessage(getErrorMessage(error));
      } finally {
        if (!ignore) setLoading(false);
      }
    }

    loadEmployee();
    return () => { ignore = true; };
  }, [id]);

  if (!isAdmin) return <Navigate to="/employees" replace />;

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
      await updateEmployee(id, employee);
      navigate('/employees');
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
          <h2>Edit Employee</h2>
          <p>Update employee profile and employment information.</p>
        </div>
        <Link to="/employees" className="form-back-button">
          <i className="bi bi-arrow-left"></i> Back to Employees
        </Link>
      </div>

      <section className="modern-form-card">
        <div className="modern-form-card-header">
          <div className="modern-form-icon"><i className="bi bi-person-gear"></i></div>
          <div>
            <h5>Employee Information</h5>
            <p>Update the details below and save your changes.</p>
          </div>
        </div>

        {loading ? (
          <Loading message="Loading employee..." />
        ) : errorMessage && !form.email ? (
          <div className="alert alert-danger m-4">{errorMessage}</div>
        ) : (
          <form onSubmit={handleSubmit} noValidate>
            {errorMessage && <div className="alert alert-danger mx-4 mt-4">{errorMessage}</div>}

            <div className="modern-form-grid">
              <div className="modern-field">
                <label htmlFor="firstName">First Name *</label>
                <input id="firstName" name="firstName" maxLength="50" className={`form-control ${errors.firstName ? 'is-invalid' : ''}`} value={form.firstName} onChange={handleChange} />
                {errors.firstName && <div className="invalid-feedback">{errors.firstName}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="lastName">Last Name *</label>
                <input id="lastName" name="lastName" maxLength="50" className={`form-control ${errors.lastName ? 'is-invalid' : ''}`} value={form.lastName} onChange={handleChange} />
                {errors.lastName && <div className="invalid-feedback">{errors.lastName}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="email">Email Address *</label>
                <input id="email" name="email" type="email" className={`form-control ${errors.email ? 'is-invalid' : ''}`} value={form.email} onChange={handleChange} />
                {errors.email && <div className="invalid-feedback">{errors.email}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="phone">Phone Number *</label>
                <input id="phone" name="phone" type="tel" className={`form-control ${errors.phone ? 'is-invalid' : ''}`} value={form.phone} onChange={handleChange} />
                {errors.phone && <div className="invalid-feedback">{errors.phone}</div>}
              </div>

              <div className="modern-field">
                <label htmlFor="salary">Salary (₹) *</label>
                <input id="salary" name="salary" type="number" min="0" max="10000000" step="0.01" className={`form-control ${errors.salary ? 'is-invalid' : ''}`} value={form.salary} onChange={handleChange} />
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
                {saving ? 'Saving...' : <><i className="bi bi-check-lg"></i> Update Employee</>}
              </button>
            </div>
          </form>
        )}
      </section>
    </div>
  );
}

export default EditEmployee;
