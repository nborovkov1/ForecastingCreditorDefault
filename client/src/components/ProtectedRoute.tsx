import React from 'react';
import { Navigate } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';

interface ProtectedRouteProps {
  children: React.ReactNode;
  allowedRoles?: string[];
}

export const ProtectedRoute: React.FC<ProtectedRouteProps> = ({ children, allowedRoles }) => {
  const { isAuthenticated, user } = useAuth();

  if (!isAuthenticated || !user) {
    return <Navigate to="/login" replace />;
  }

  if (allowedRoles && allowedRoles.length > 0) {
    const hasRequiredRole = allowedRoles.some((role) => user.roles.includes(role));
    if (!hasRequiredRole) {
      // Перенаправляем на домашнюю страницу по умолчанию в зависимости от роли
      const defaultPath = user.roles.includes('Supervisor') || user.roles.includes('Admin')
        ? '/admin'
        : '/calculator';
      return <Navigate to={defaultPath} replace />;
    }
  }

  return <>{children}</>;
};