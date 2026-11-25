import React from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { Calculator, History, ShieldCheck, LogOut, Landmark } from 'lucide-react';
import { useAuth } from '../context/AuthContext';
import styles from './Navbar.module.css';

export const Navbar: React.FC = () => {
  const { user, isAuthenticated, logout, hasRole } = useAuth();
  const navigate = useNavigate();

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  if (!isAuthenticated || !user) return null;

  const isAdmin = hasRole('Supervisor') || hasRole('Admin');
  const isBorrower = hasRole('Borrower');

  return (
    <nav className={styles.nav}>
      <div className={styles.container}>
        <div className={styles.brand}>
          <Landmark size={24} color="#2563eb" />
          <span className={styles.brandText}>CreditForecast</span>
        </div>

        <div className={styles.links}>
          {isBorrower && (
            <>
              <Link to="/calculator" className={styles.link}>
                <Calculator size={18} />
                <span>Калькулятор</span>
              </Link>
              <Link to="/history" className={styles.link}>
                <History size={18} />
                <span>История расчетов</span>
              </Link>
            </>
          )}

          {isAdmin && (
            <Link to="/admin" className={styles.link}>
              <ShieldCheck size={18} />
              <span>Панель управления</span>
            </Link>
          )}
        </div>

        <div className={styles.userSection}>
          <div className={styles.userInfo}>
            <span className={styles.userName}>{user.fullName}</span>
            <span className={styles.userRole}>{user.roles.join(', ')}</span>
          </div>
          <button onClick={handleLogout} className={styles.logoutBtn} title="Выйти">
            <LogOut size={18} />
            <span>Выход</span>
          </button>
        </div>
      </div>
    </nav>
  );
};