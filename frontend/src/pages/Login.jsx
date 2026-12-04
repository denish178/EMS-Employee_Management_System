
import { useState } from 'react';
import { Navigate, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import { login as loginRequest } from '../services/authService';
import { getErrorMessage } from '../services/api';

function Login() {
  const navigate = useNavigate();
  const { token, mustChangePassword, login } = useAuth();

  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [showPassword, setShowPassword] = useState(false);
  const [errors, setErrors] = useState({});
  const [errorMessage, setErrorMessage] = useState('');
  const [submitting, setSubmitting] = useState(false);

  if (token) {
    return (
      <Navigate
        to={mustChangePassword ? '/change-password' : '/dashboard'}
        replace
      />
    );
  }

  function validate() {
    const nextErrors = {};

    if (!email.trim()) {
      nextErrors.email = 'Email is required.';
    } else if (!/^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email.trim())) {
      nextErrors.email = 'Enter a valid email address.';
    }

    if (!password) {
      nextErrors.password = 'Password is required.';
    }

    return nextErrors;
  }

  async function handleSubmit(event) {
    event.preventDefault();
    setErrorMessage('');

    const nextErrors = validate();
    setErrors(nextErrors);

    if (Object.keys(nextErrors).length > 0) return;

    try {
      setSubmitting(true);

      const response = await loginRequest(email.trim(), password);

      if (!response?.token) {
        setErrorMessage('Login did not return a token. Please try again.');
        return;
      }

      login(response);

      navigate(
        response.mustChangePassword ? '/change-password' : '/dashboard',
        { replace: true }
      );
    } catch (error) {
      setErrorMessage(getErrorMessage(error));
    } finally {
      setSubmitting(false);
    }
  }

  return (
    <div className="auth-page">
      <div className="auth-background-shape auth-shape-one"></div>
      <div className="auth-background-shape auth-shape-two"></div>

      <div className="auth-card">
        <div className="auth-brand">
          <div className="auth-brand-icon">
            <i className="bi bi-grid-1x2-fill"></i>
          </div>
          <div>
            <h2>EMS</h2>
            <p>Employee Management System</p>
          </div>
        </div>

        <div className="auth-heading">
          <span className="auth-eyebrow">WELCOME BACK</span>
          <h3>Sign in to your account</h3>
          <p>Enter your credentials to access your workspace.</p>
        </div>

        {errorMessage && (
          <div className="auth-error" role="alert">
            <i className="bi bi-exclamation-circle"></i>
            {errorMessage}
          </div>
        )}

        <form onSubmit={handleSubmit} noValidate>
          <div className="auth-field">
            <label htmlFor="email">Email Address</label>
            <div className={`auth-input-wrapper ${errors.email ? 'has-error' : ''}`}>
              <i className="bi bi-envelope"></i>
              <input
                id="email"
                type="email"
                placeholder="name@company.com"
                value={email}
                onChange={(event) => setEmail(event.target.value)}
                autoComplete="username"
              />
            </div>
            {errors.email && <small className="auth-field-error">{errors.email}</small>}
          </div>

          <div className="auth-field">
            <label htmlFor="password">Password</label>
            <div className={`auth-input-wrapper ${errors.password ? 'has-error' : ''}`}>
              <i className="bi bi-lock"></i>
              <input
                id="password"
                type={showPassword ? 'text' : 'password'}
                placeholder="Enter your password"
                value={password}
                onChange={(event) => setPassword(event.target.value)}
                autoComplete="current-password"
              />
              <button
                type="button"
                className="auth-password-toggle"
                onClick={() => setShowPassword((current) => !current)}
                aria-label={showPassword ? 'Hide password' : 'Show password'}
              >
                <i className={`bi ${showPassword ? 'bi-eye-slash' : 'bi-eye'}`}></i>
              </button>
            </div>
            {errors.password && <small className="auth-field-error">{errors.password}</small>}
          </div>

          <button type="submit" className="auth-submit-button" disabled={submitting}>
            {submitting ? (
              <>
                <span className="spinner-border spinner-border-sm"></span>
                Signing in...
              </>
            ) : (
              <>
                Sign In <i className="bi bi-arrow-right"></i>
              </>
            )}
          </button>
        </form>

        <div className="auth-footer">
          <i className="bi bi-shield-lock"></i>
          Secure access to your employee workspace
        </div>
      </div>

      <div className="auth-copyright">
        © {new Date().getFullYear()} Employee Management System
      </div>
    </div>
  );
}

export default Login;
