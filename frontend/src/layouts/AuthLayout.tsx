import { Outlet } from 'react-router-dom';
import './AuthLayout.css';

export default function AuthLayout() {
  return (
    <div className="auth-layout">
      <div className="auth-layout__card neu-panel">
        <div className="auth-layout__header">
          <span className="auth-layout__logo-mark">S</span>
          <h1 className="auth-layout__title">Spotora</h1>
        </div>
        <Outlet />
      </div>
    </div>
  );
}
