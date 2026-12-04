import { useAuth } from '../context/AuthContext';
import { useTheme } from '../context/ThemeContext';
import { Link } from 'react-router-dom';

function Navbar({ onMenuClick }) {
  const { user } = useAuth();
  const { theme, toggleTheme } = useTheme();

  const displayName = user?.fullName || user?.userName || 'User';
  const initial = displayName.trim().charAt(0).toUpperCase() || 'U';
  const roleLabel = user?.roles?.length
    ? user.roles.join(', ')
    : 'User';

  return (
    <header className="app-navbar">
      <div className="navbar-left">
        <button
          type="button"
          className="icon-button mobile-menu-button"
          onClick={onMenuClick}
          aria-label="Open navigation menu"
        >
          <i className="bi bi-list"></i>
        </button>

        <div className="navbar-heading">
          <h6>Employee Management System</h6>
          <span>Manage your workforce efficiently</span>
        </div>
      </div>

      <div className="navbar-right">
        <button
          type="button"
          className="icon-button theme-toggle"
          onClick={toggleTheme}
          aria-label={`Switch to ${theme === 'light' ? 'dark' : 'light'} mode`}
          title={`Switch to ${theme === 'light' ? 'dark' : 'light'} mode`}
        >
          <i
            className={`bi ${
              theme === 'light'
                ? 'bi-moon-stars-fill'
                : 'bi-sun-fill'
            }`}
          ></i>
        </button>

        <div className="navbar-divider"></div>

        <Link
          to="/profile"
          className="user-profile text-decoration-none"
          title="View Profile"
        >
          <div className="user-avatar">{initial}</div>

          <div className="user-details">
            <strong>{displayName}</strong>
            <span>{roleLabel}</span>
          </div>

          <i className="bi bi-chevron-down profile-chevron"></i>
        </Link>
      </div>
    </header>
  );
}

export default Navbar;
