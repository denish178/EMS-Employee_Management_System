
import { useState } from 'react';
import Sidebar from './Sidebar';
import Navbar from './Navbar';

function DashboardLayout({ children }) {
  const [sidebarOpen, setSidebarOpen] = useState(false);

  function closeSidebar() {
    setSidebarOpen(false);
  }

  return (
    <div className="d-flex min-vh-100 app-shell">
      {sidebarOpen && (
        <div
          className="sidebar-backdrop d-md-none"
          onClick={closeSidebar}
          aria-hidden="true"
        />
      )}

      <Sidebar
        isOpen={sidebarOpen}
        onNavigate={closeSidebar}
      />

      <div className="app-content d-flex flex-column min-vh-100">
        <Navbar
          onMenuClick={() => setSidebarOpen((open) => !open)}
        />

        <main className="flex-grow-1">
          <div className="page-container">
            {children}
          </div>
        </main>
      </div>
    </div>
  );
}

export default DashboardLayout;
