
import { Link } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

function Profile() {
  const { user, isAdmin } = useAuth();

  const displayName = user?.fullName || user?.userName || 'User';
  const initial = displayName.trim().charAt(0).toUpperCase() || 'U';
  const roles = user?.roles?.length ? user.roles : ['User'];

  const details = [
    {
        label: 'Full Name',
        value: user?.fullName || user?.userName || 'Not available',
        icon: 'bi-person',
      },
    {
      label: 'Email Address',
      value: user?.email || 'Not available',
      icon: 'bi-envelope',
    },
    {
      label: 'User ID',
      value: user?.userId || 'Not available',
      icon: 'bi-fingerprint',
    },
    {
      label: 'Account Role',
      value: roles.join(', '),
      icon: 'bi-shield-check',
    },
    {
      label: 'Account Status',
      value: 'Authenticated',
      icon: 'bi-check-circle',
    },
  ];

  return (
    <div className="modern-form-page">
      <div className="modern-form-header">
        <div>
          <span className="dashboard-eyebrow">ACCOUNT MANAGEMENT</span>
          <h2>My Profile</h2>
          <p>View your account information and access details.</p>
        </div>
      </div>

      <section className="profile-hero-card">
        <div className="profile-avatar">{initial}</div>

        <div className="profile-hero-info">
          <h3>{displayName}</h3>
          <p>{user?.email || 'Email not available'}</p>
          <div className="profile-role-badges">
            {roles.map((role) => (
              <span key={role}>{role}</span>
            ))}
          </div>
        </div>

        <div className="profile-status">
          <span className="profile-status-dot"></span>
          Active Session
        </div>
      </section>

      <section className="modern-form-card profile-details-card">
        <div className="modern-form-card-header">
          <div className="modern-form-icon">
            <i className="bi bi-person-vcard"></i>
          </div>
          <div>
            <h5>Account Information</h5>
            <p>Your registered account details.</p>
          </div>
        </div>

        <div className="profile-details-grid">
          {details.map((item) => (
            <div className="profile-detail-item" key={item.label}>
              <div className="profile-detail-icon">
                <i className={`bi ${item.icon}`}></i>
              </div>
              <div>
                <span>{item.label}</span>
                <strong>{item.value}</strong>
              </div>
            </div>
          ))}
        </div>
      </section>

      <section className="modern-form-card profile-security-card">
        <div className="profile-security-icon">
          <i className="bi bi-shield-lock"></i>
        </div>
        <div className="profile-security-content">
          <h5>Account Security</h5>
          <p>Keep your account secure by changing your password periodically.</p>
        </div>
        <Link to="/change-password" className="dashboard-primary-action">
          <i className="bi bi-key"></i> Change Password
        </Link>
      </section>
    </div>
  );
}

export default Profile;
