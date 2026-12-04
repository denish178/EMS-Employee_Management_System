
import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import api from '../services/api';

function ChangePassword() {
  const navigate = useNavigate();
  const { login, logout } = useAuth();

  const [formData, setFormData] = useState({
    currentPassword: '',
    newPassword: '',
    confirmPassword: '',
  });

  const [showPasswords, setShowPasswords] = useState({
    currentPassword: false,
    newPassword: false,
    confirmPassword: false,
  });

  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  function handleChange(event) {
    setFormData((current) => ({
      ...current,
      [event.target.name]: event.target.value,
    }));
  }

  function togglePassword(field) {
    setShowPasswords((current) => ({
      ...current,
      [field]: !current[field],
    }));
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setError('');

    if (formData.newPassword.length < 8) {
      setError('New password must contain at least 8 characters.');
      return;
    }

    if (formData.newPassword !== formData.confirmPassword) {
      setError('New password and confirm password do not match.');
      return;
    }

    if (formData.currentPassword === formData.newPassword) {
      setError('New password must be different from your current password.');
      return;
    }

    setLoading(true);

    try {
      const response = await api.post('/Auth/change-password', {
        currentPassword: formData.currentPassword,
        newPassword: formData.newPassword,
      });

      login(response.data);
      navigate('/dashboard', { replace: true });
    } catch (err) {
      if (err.response?.status === 401) {
        setError('Current password is incorrect. Please log in again.');
        logout();
        navigate('/', { replace: true });
      } else {
        setError(
          err.response?.data?.message || 'Unable to change password.'
        );
      }
    } finally {
      setLoading(false);
    }
  }

  const passwordFields = [
    { name: 'currentPassword', label: 'Current Password', placeholder: 'Enter current password', autoComplete: 'current-password' },
    { name: 'newPassword', label: 'New Password', placeholder: 'Enter new password', autoComplete: 'new-password' },
    { name: 'confirmPassword', label: 'Confirm New Password', placeholder: 'Confirm new password', autoComplete: 'new-password' },
  ];

  return (
    <div className="auth-page">
      <div className="auth-background-shape auth-shape-one"></div>
      <div className="auth-background-shape auth-shape-two"></div>

      <div className="auth-card password-card">
        <div className="auth-brand">
          <div className="auth-brand-icon">
            <i className="bi bi-shield-lock"></i>
          </div>
          <div>
            <h2>EMS</h2>
            <p>Account Security</p>
          </div>
        </div>

        <div className="auth-heading">
          <span className="auth-eyebrow">SECURE YOUR ACCOUNT</span>
          <h3>Change your password</h3>
          <p>You must change your temporary password before continuing.</p>
        </div>

        <div className="password-info">
          <i className="bi bi-info-circle-fill"></i>
          <span>Choose a new password with at least 8 characters.</span>
        </div>

        {error && (
          <div className="auth-error" role="alert">
            <i className="bi bi-exclamation-circle"></i>
            {error}
          </div>
        )}

        <form onSubmit={handleSubmit}>
          {passwordFields.map((field) => (
            <div className="auth-field" key={field.name}>
              <label htmlFor={field.name}>{field.label}</label>

              <div className="auth-input-wrapper">
                <i className="bi bi-lock"></i>
                <input
                  id={field.name}
                  name={field.name}
                  type={showPasswords[field.name] ? 'text' : 'password'}
                  placeholder={field.placeholder}
                  value={formData[field.name]}
                  onChange={handleChange}
                  autoComplete={field.autoComplete}
                  minLength={field.name !== 'currentPassword' ? 8 : undefined}
                  required
                />

                <button
                  type="button"
                  className="auth-password-toggle"
                  onClick={() => togglePassword(field.name)}
                  aria-label={showPasswords[field.name] ? 'Hide password' : 'Show password'}
                >
                  <i className={`bi ${showPasswords[field.name] ? 'bi-eye-slash' : 'bi-eye'}`}></i>
                </button>
              </div>
            </div>
          ))}

          <button type="submit" className="auth-submit-button" disabled={loading}>
            {loading ? (
              <>
                <span className="spinner-border spinner-border-sm"></span>
                Updating Password...
              </>
            ) : (
              <>
                Update Password <i className="bi bi-arrow-right"></i>
              </>
            )}
          </button>
        </form>

        <div className="auth-footer">
          <i className="bi bi-shield-check"></i>
          Your account security matters
        </div>
      </div>
    </div>
  );
}

export default ChangePassword;
