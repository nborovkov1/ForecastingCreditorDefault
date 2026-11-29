import React, { useEffect, useState } from 'react';
import api from '../api/axiosInstance';
import type { CalculationHistoryItemDto } from '../types/api.types';
import styles from './HistoryPage.module.css';

export const HistoryPage: React.FC = () => {
  const [items, setItems] = useState<CalculationHistoryItemDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    const fetchHistory = async () => {
      try {
        const response = await api.get<CalculationHistoryItemDto[]>('/CreditForecast/history');
        setItems(response.data);
      } catch (err: any) {
        setError(err.response?.data?.message || 'Ошибка при загрузке истории расчетов.');
      } finally {
        setLoading(false);
      }
    };

    fetchHistory();
  }, []);

  const formatCurrency = (val: number) =>
    new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB', maximumFractionDigits: 2 }).format(val);

  const formatDate = (isoDate: string) =>
    new Date(isoDate).toLocaleString('ru-RU', {
      day: '2-digit',
      month: '2-digit',
      year: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });

  return (
    <div className="pageContainer">
      <div className={styles.header}>
        <h1 className={styles.title}>История расчетов</h1>
        <p className={styles.subtitle}>Все ранее выполненные прогнозы по банковским программам</p>
      </div>

      {loading && <div className={styles.stateBox}>Загрузка истории...</div>}

      {error && <div className={styles.errorBox}>{error}</div>}

      {!loading && !error && items.length === 0 && (
        <div className={styles.stateBox}>История расчетов пока пуста. Выполните первый расчет в калькуляторе.</div>
      )}

      {!loading && !error && items.length > 0 && (
        <div className={styles.tableWrapper}>
          <table className={styles.table}>
            <thead>
              <tr>
                <th>Дата и время</th>
                <th>Банк и тариф</th>
                <th>Ставка</th>
                <th>Сумма кредита</th>
                <th>Срок</th>
                <th>Ежемесячный платеж</th>
                <th>Переплата</th>
                <th>Общая выплата</th>
              </tr>
            </thead>
            <tbody>
              {items.map((item) => (
                <tr key={item.id}>
                  <td>{formatDate(item.calculatedAt)}</td>
                  <td className={styles.bankCell}>
                    {item.bankName}
                    <span className={styles.rateSub}>{item.rateTitle}</span>
                  </td>
                  <td>{item.annualInterestRate}%</td>
                  <td>{formatCurrency(item.requestedAmount)}</td>
                  <td>{item.termMonths} мес.</td>
                  <td>
                    <strong>{formatCurrency(item.monthlyPayment)}</strong>
                  </td>
                  <td>{formatCurrency(item.overpayment)}</td>
                  <td>{formatCurrency(item.totalPayment)}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};