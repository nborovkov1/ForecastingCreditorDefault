import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { UserPlus, AlertCircle } from 'lucide-react';
import api from '../api/axiosInstance';
import { useAuth } from '../context/AuthContext';
import type { AuthResponseDto, RegisterBorrowerDto } from '../types/api.types';
import styles from './Auth.module.css';

export const RegisterPage: React.FC = () => {
  const [formData, setFormData] = useState<RegisterBorrowerDto>({
    email: '',
    password: '',
    firstName: '',
    lastName: '',
    birthDate: '',
    passportNumber: '',
    snils: '',
  });
  const [error, setError] = useState<string | null>(null);
  const [loading, setLoading] = useState(false);

  const { login } = useAuth();
  const navigate = useNavigate();

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    setFormData({ ...formData, [e.target.name]: e.target.value });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setLoading(true);

    try {
      const response = await api.post<AuthResponseDto>('/Auth/register-borrower', formData);
      login(response.data);
      navigate('/calculator');
    } catch (err: any) {
      const data = err.response?.data;
      if (Array.isArray(data)) {
        setError(data.map((e: any) => e.description).join(' '));
      } else {
        setError(data?.message || 'Ошибка при регистрации. Проверьте корректность введенных данных.');
      }
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className={styles.wrapper}>
      <div className={styles.cardWide}>
        <div className={styles.header}>
          <UserPlus size={36} color="#2563eb" />
          <h2 className={styles.title}>Регистрация заёмщика</h2>
          <p className={styles.subtitle}>Заполните анкету для доступа к расчету кредитов</p>
        </div>

        {error && (
          <div className={styles.errorBox}>
            <AlertCircle size={18} />
            <span>{error}</span>
          </div>
        )}

        <form onSubmit={handleSubmit} className={styles.form}>
          <div className={styles.row}>
            <div className={styles.field}>
              <label className={styles.label}>Фамилия</label>
              <input
                type="text"
                name="lastName"
                required
                value={formData.lastName}
                onChange={handleChange}
                placeholder="Иванов"
                className={styles.input}
              />
            </div>

            <div className={styles.field}>
              <label className={styles.label}>Имя</label>
              <input
                type="text"
                name="firstName"
                required
                value={formData.firstName}
                onChange={handleChange}
                placeholder="Иван"
                className={styles.input}
              />
            </div>
          </div>

          <div className={styles.field}>
            <label className={styles.label}>Дата рождения</label>
            <input
              type="date"
              name="birthDate"
              required
              value={formData.birthDate}
              onChange={handleChange}
              className={styles.input}
            />
          </div>

          <div className={styles.row}>
            <div className={styles.field}>
              <label className={styles.label}>Серия и номер паспорта</label>
              <input
                type="text"
                name="passportNumber"
                required
                value={formData.passportNumber}
                onChange={handleChange}
                placeholder="4510123456"
                className={styles.input}
              />
            </div>

            <div className={styles.field}>
              <label className={styles.label}>СНИЛС</label>
              <input
                type="text"
                name="snils"
                required
                value={formData.snils}
                onChange={handleChange}
                placeholder="123-456-789 00"
                className={styles.input}
              />
            </div>
          </div>

          <div className={styles.field}>
            <label className={styles.label}>Email</label>
            <input
              type="email"
              name="email"
              required
              value={formData.email}
              onChange={handleChange}
              placeholder="ivanov@example.com"
              className={styles.input}
            />
          </div>

          <div className={styles.field}>
            <label className={styles.label}>Пароль</label>
            <input
              type="password"
              name="password"
              required
              value={formData.password}
              onChange={handleChange}
              placeholder="Минимум 6 символов и цифра"
              className={styles.input}
            />
          </div>

          <button type="submit" disabled={loading} className={styles.button}>
            {loading ? 'Регистрация...' : 'Создать аккаунт'}
          </button>
        </form>

        <div className={styles.footer}>
          Уже есть аккаунт?{' '}
          <Link to="/login" className={styles.link}>
            Войти
          </Link>
        </div>
      </div>
    </div>
  );
};