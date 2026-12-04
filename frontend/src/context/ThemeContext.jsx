
import {
    createContext,
    useContext,
    useEffect,
    useState,
  } from 'react';

  const ThemeContext = createContext(null);

  function getInitialTheme() {
    const savedTheme = localStorage.getItem('ems-theme');

    return savedTheme === 'dark' ? 'dark' : 'light';
  }

  export function ThemeProvider({ children }) {
    const [theme, setTheme] = useState(getInitialTheme);

    useEffect(() => {
      document.documentElement.setAttribute('data-theme', theme);
      localStorage.setItem('ems-theme', theme);
    }, [theme]);

    function toggleTheme() {
      setTheme((currentTheme) =>
        currentTheme === 'light' ? 'dark' : 'light'
      );
    }

    return (
      <ThemeContext.Provider value={{ theme, toggleTheme }}>
        {children}
      </ThemeContext.Provider>
    );
  }

  // eslint-disable-next-line react-refresh/only-export-components
  export function useTheme() {
    return useContext(ThemeContext);
  }
