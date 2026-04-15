import { useState, useEffect } from 'react';
import { Outlet, useLocation } from 'react-router-dom';
import Sidebar from './Sidebar';
import TopBar from './TopBar';
import './MainLayout.css';

export default function MainLayout() {
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const location = useLocation();

  useEffect(() => {
    setSidebarOpen(false);
  }, [location.pathname]);

  const closeSidebar = () => setSidebarOpen(false);

  return (
    <div className={`main-layout ${sidebarOpen ? 'main-layout--sidebar-open' : ''}`}>
      <Sidebar />
      <div
        className="main-layout__overlay"
        onClick={closeSidebar}
      />
      <div className="main-layout__content">
        <TopBar onMenuToggle={() => setSidebarOpen((o) => !o)} />
        <main className="main-layout__main">
          <Outlet />
        </main>
      </div>
    </div>
  );
}
