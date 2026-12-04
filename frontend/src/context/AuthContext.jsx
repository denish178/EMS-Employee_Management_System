
import { createContext, useContext, useState } from 'react';

const AuthContext = createContext(null);

function readStoredAuth() {
  const savedToken = localStorage.getItem('token');
  const savedUser = localStorage.getItem('user');

  if (!savedToken || !savedUser) {
    return { token: null, user: null };
  }

  try {
    return {
      token: savedToken,
      user: JSON.parse(savedUser),
    };
  } catch {
    localStorage.removeItem('token');
    localStorage.removeItem('user');
    return { token: null, user: null };
  }
}

export function AuthProvider({ children }) {
  const [auth, setAuth] = useState(readStoredAuth);

  const isAdmin = Boolean(auth.user?.roles?.includes('Admin'));
  const mustChangePassword = Boolean(auth.user?.mustChangePassword);

  function login(authResponse) {
    const userData = {
      userId: authResponse.userId,
      userName: authResponse.userName,
      fullName: authResponse.fullName || authResponse.userName,
      email: authResponse.email,
      roles: authResponse.roles || [],
      expiresAt: authResponse.expiresAt,
      mustChangePassword: authResponse.mustChangePassword,
    };

    localStorage.setItem('token', authResponse.token);
    localStorage.setItem('user', JSON.stringify(userData));

    setAuth({
      token: authResponse.token,
      user: userData,
    });
  }

  function logout() {
    localStorage.removeItem('token');
    localStorage.removeItem('user');

    setAuth({
      token: null,
      user: null,
    });
  }

  return (
    <AuthContext.Provider
      value={{
        user: auth.user,
        token: auth.token,
        isAdmin,
        mustChangePassword,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  return useContext(AuthContext);
}
