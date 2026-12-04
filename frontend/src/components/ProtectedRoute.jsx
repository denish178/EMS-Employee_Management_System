
import { Navigate, useLocation } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

function ProtectedRoute({ children }) {
  const { token, mustChangePassword } = useAuth();
  const location = useLocation();

  if (!token) {
    return <Navigate to="/" replace />;
  }

  const isChangePasswordPage =
    location.pathname === '/change-password';

  // Force temporary-password users to change their password.
  // But allow them to access the Change Password page itself.
  if (mustChangePassword && !isChangePasswordPage) {
    return <Navigate to="/change-password" replace />;
  }

  // Normal authenticated users can also voluntarily change passwords.
  return children;
}

export default ProtectedRoute;
