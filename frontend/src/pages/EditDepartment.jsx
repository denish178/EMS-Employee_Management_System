
import { useEffect, useState } from 'react';
import { Link, Navigate, useNavigate, useParams } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { getDepartmentById, updateDepartment } from '../services/departmentService';
import { getErrorMessage } from '../services/api';
import Loading from '../components/Loading';

function validateForm(form) {
  const errors = {};

  if (!form.name.trim()) errors.name = 'Department name is required.';
  else if (form.name.trim().length > 100) errors.name = 'Maximum 100 characters allowed.';

  if (form.description.trim().length > 500) errors.description = 'Maximum 500 characters allowed.';

  return errors;
}

function EditDepartment() {
  const { id } = useParams();
  const navigate = useNavigate();
  const { isAdmin } = useAuth();

  const [form, setForm] = useState({ name: '', description: '' });
  const [errors, setErrors] = useState({});
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [errorMessage, setErrorMessage] = useState('');

  useEffect(() => {
    let ignore = false;

    async function loadDepartment() {
      try {
        setLoading(true);
        setErrorMessage('');

        const department = await getDepartmentById(id);

        if (ignore) return;

        setForm({
          name: department.name || '',
          description: department.description || '',
        });
      } catch (error) {
        if (!ignore) setErrorMessage(getErrorMessage(error));
      } finally {
        if (!ignore) setLoading(false);
      }
    }

    loadDepartment();
    return () => { ignore = true; };
  }, [id]);

  if (!isAdmin) return <Navigate to="/departments" replace />;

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

    const department = {
      name: form.name.trim(),
      description: form.description.trim() || null,
    };

    try {
      setSaving(true);
      await updateDepartment(id, department);
      navigate('/departments');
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
          <span className="dashboard-eyebrow">ORGANIZATION MANAGEMENT</span>
          <h2>Edit Department</h2>
          <p>Update department information and description.</p>
        </div>
        <Link to="/departments" className="form-back-button">
          <i className="bi bi-arrow-left"></i> Back to Departments
        </Link>
      </div>

      <section className="modern-form-card department-form-card">
        <div className="modern-form-card-header">
          <div className="modern-form-icon"><i className="bi bi-building-gear"></i></div>
          <div>
            <h5>Department Information</h5>
            <p>Make your changes and save the updated details.</p>
          </div>
        </div>

        {loading ? (
          <Loading message="Loading department..." />
        ) : errorMessage && !form.name ? (
          <div className="alert alert-danger m-4">{errorMessage}</div>
        ) : (
          <form onSubmit={handleSubmit} noValidate>
            {errorMessage && <div className="alert alert-danger mx-4 mt-4">{errorMessage}</div>}

            <div className="modern-form-grid">
              <div className="modern-field full-width-field">
                <label htmlFor="name">Department Name *</label>
                <input id="name" name="name" type="text" maxLength="100" className={`form-control ${errors.name ? 'is-invalid' : ''}`} value={form.name} onChange={handleChange} />
                {errors.name && <div className="invalid-feedback">{errors.name}</div>}
              </div>

              <div className="modern-field full-width-field">
                <label htmlFor="description">Description</label>
                <textarea id="description" name="description" rows="5" maxLength="500" className={`form-control ${errors.description ? 'is-invalid' : ''}`} value={form.description} onChange={handleChange} />
                {errors.description && <div className="invalid-feedback">{errors.description}</div>}
                <small>{form.description.length}/500 characters</small>
              </div>
            </div>

            <div className="modern-form-footer">
              <Link to="/departments" className="employee-clear-button">Cancel</Link>
              <button type="submit" className="dashboard-primary-action" disabled={saving}>
                {saving ? 'Saving...' : <><i className="bi bi-check-lg"></i> Update Department</>}
              </button>
            </div>
          </form>
        )}
      </section>
    </div>
  );
}

export default EditDepartment;
