
import { NavLink, useNavigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

function Sidebar({ isOpen, onNavigate }) {
  const navigate = useNavigate();
  const { logout } = useAuth();

  const navItems = [
    { name: 'Dashboard', path: '/dashboard', icon: 'bi-grid-1x2-fill' },
    { name: 'Employees', path: '/employees', icon: 'bi-people-fill' },
    { name: 'Departments', path: '/departments', icon: 'bi-building' },
  ];

  function handleLogout() {
    logout();
    navigate('/');
  }

  return (
    <aside
      className={`app-sidebar d-flex flex-column ${isOpen ? 'open' : ''}`}
    >
      <div className="sidebar-brand">
        <div className="brand-icon">
          <i className="bi bi-buildings-fill"></i>
        </div>
        <div>
          <h5 className="mb-0">EMS</h5>
          <small>Management Suite</small>
        </div>
      </div>

      <div className="sidebar-section-label">WORKSPACE</div>

      <nav className="sidebar-navigation">
        {navItems.map((item) => (
          <NavLink
            key={item.path}
            to={item.path}
            onClick={onNavigate}
            className={({ isActive }) =>
              `sidebar-link ${isActive ? 'active' : ''}`
            }
          >
            <i className={`bi ${item.icon}`}></i>
            <span>{item.name}</span>
            {item.path === '/employees' && (
              <i className="bi bi-chevron-right sidebar-link-arrow"></i>
            )}
          </NavLink>
        ))}
      </nav>

      <div className="sidebar-bottom">
        <div className="sidebar-help">
          <i className="bi bi-headset"></i>
          <div>
            <strong>Need help?</strong>
            <small>Contact your administrator</small>
          </div>
        </div>

        <button
          type="button"
          className="sidebar-logout"
          onClick={handleLogout}
        >
          <i className="bi bi-box-arrow-left"></i>
          <span>Logout</span>
        </button>
      </div>
    </aside>
  );
}

export default Sidebar;
