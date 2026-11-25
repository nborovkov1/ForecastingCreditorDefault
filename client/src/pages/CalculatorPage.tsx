import React, { useState } from 'react';
import { Calculator, AlertCircle, CheckCircle2, XCircle, Info } from 'lucide-react';
import api from '../api/axiosInstance';
import type { CreditForecastRequestDto, CreditForecastResponseDto } from '../types/api.types';
import styles from './CalculatorPage.module.css';

export const CalculatorPage: React.FC = () => {
  const [formData, setFormData] = useState<CreditForecastRequestDto>({
    requestedAmount: 500000,
    termMonths: 36,
    monthlyIncome: 120000,
    currentMonthlyDebtPayments: 0,
    creditHistoryDelinquencies: 0,
    loanType: null,
  });

  const [result, setResult] = useState<CreditForecastResponseDto | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const formatCurrency = (value: number) =>
    new Intl.NumberFormat('ru-RU', { style: 'currency', currency: 'RUB', maximumFractionDigits: 2 }).format(value);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError(null);
    setLoading(true);

    try {
      const payload: CreditForecastRequestDto = {
        ...formData,
        loanType: formData.loanType === null || Number.isNaN(formData.loanType) ? null : formData.loanType,
      };
      const response = await api.post<CreditForecastResponseDto>('/CreditForecast/calculate', payload);
      setResult(response.data);
    } catch (err: any) {
      setError(err.response?.data?.message || 'Не удалось выполнить расчет. Проверьте параметры или наличие активных тарифов.');
      setResult(null);
    } finally {
      setLoading(false);
    }
  };

  const getRiskBadgeClass = (riskLevel: string) => {
    if (riskLevel === 'Low') return styles.badgeRiskLow;
    if (riskLevel === 'Medium') return styles.badgeRiskMedium;
    return styles.badgeRiskHigh;
  };

  const translateRisk = (riskLevel: string) => {
    switch (riskLevel) {
      case 'Low': return 'Низкий риск';
      case 'Medium': return 'Средний риск';
      case 'High': return 'Высокий риск';
      case 'Critical': return 'Критический риск';
      default: return riskLevel;
    }
  };

  return (
    <div className="pageContainer">
      <div className={styles.header}>
        <h1 className={styles.title}>Кредитный калькулятор и скоринг</h1>
        <p className={styles.subtitle}>
          Рассчитайте ежемесячный платеж, долговую нагрузку (ПДН) и вероятность одобрения по актуальным тарифам банков
        </p>
      </div>

      <div className={styles.layout}>
        <div className={styles.formCard}>
          <form onSubmit={handleSubmit} className={styles.form}>
            <div className={styles.field}>
              <label className={styles.label}>Желаемая сумма кредита (₽)</label>
              <input
                type="number"
                min={1000}
                max={500000000}
                step={1000}
                required
                value={formData.requestedAmount}
                onChange={(e) => setFormData({ ...formData, requestedAmount: Number(e.target.value) })}
                className={styles.input}
              />
            </div>

            <div className={styles.field}>
              <label className={styles.label}>Срок кредитования (мес.)</label>
              <input
                type="number"
                min={1}
                max={360}
                required
                value={formData.termMonths}
                onChange={(e) => setFormData({ ...formData, termMonths: Number(e.target.value) })}
                className={styles.input}
              />
            </div>

            <div className={styles.field}>
              <label className={styles.label}>Ежемесячный доход (₽)</label>
              <input
                type="number"
                min={1}
                step={1000}
                required
                value={formData.monthlyIncome}
                onChange={(e) => setFormData({ ...formData, monthlyIncome: Number(e.target.value) })}
                className={styles.input}
              />
            </div>

            <div className={styles.field}>
              <label className={styles.label}>Текущие платежи по другим кредитам (₽/мес.)</label>
              <input
                type="number"
                min={0}
                step={500}
                value={formData.currentMonthlyDebtPayments}
                onChange={(e) => setFormData({ ...formData, currentMonthlyDebtPayments: Number(e.target.value) })}
                className={styles.input}
              />
            </div>

            <div className={styles.field}>
              <label className={styles.label}>Количество просрочек в кредитной истории</label>
              <input
                type="number"
                min={0}
                max={50}
                value={formData.creditHistoryDelinquencies}
                onChange={(e) => setFormData({ ...formData, creditHistoryDelinquencies: Number(e.target.value) })}
                className={styles.input}
              />
            </div>

            <div className={styles.field}>
              <label className={styles.label}>Тип кредита (опционально)</label>
              <select
                value={formData.loanType ?? ''}
                onChange={(e) =>
                  setFormData({
                    ...formData,
                    loanType: e.target.value === '' ? null : Number(e.target.value),
                  })
                }
                className={styles.select}
              >
                <option value="">Все подходящие программы</option>
                <option value={0}>Потребительский кредит</option>
                <option value={1}>Ипотека</option>
                <option value={2}>Автокредит</option>
                <option value={3}>Рефинансирование</option>
              </select>
            </div>

            <button type="submit" disabled={loading} className={styles.submitBtn}>
              <Calculator size={18} />
              <span>{loading ? 'Расчет...' : 'Рассчитать прогноз'}</span>
            </button>
          </form>
        </div>

        <div className={styles.resultsSection}>
          {error && (
            <div className={styles.errorBox}>
              <AlertCircle size={18} />
              <span>{error}</span>
            </div>
          )}

          {result ? (
            <>
              <div className={styles.summaryBanner}>
                <span>
                  Заёмщик: <strong>{result.borrowerFullName}</strong> ({result.borrowerAge} лет)
                </span>
                <span>
                  Запрос: <strong>{formatCurrency(result.requestedAmount)}</strong> на{' '}
                  <strong>{result.termMonths} мес.</strong>
                </span>
              </div>

              <div className={styles.offersList}>
                {result.offers.map((offer) => (
                  <div key={offer.rateId} className={styles.offerCard}>
                    <div className={styles.offerHeader}>
                      <div>
                        <div className={styles.bankName}>{offer.bankName}</div>
                        <div className={styles.rateTitle}>
                          Тариф: {offer.rateTitle} {offer.isCollateralRequired ? '(требуется залог)' : ''}
                        </div>
                      </div>

                      <div className={styles.badges}>
                        <span className={getRiskBadgeClass(offer.riskLevel)}>
                          {translateRisk(offer.riskLevel)} (PD: {offer.defaultProbability}%)
                        </span>
                        <span className={offer.isApproved ? styles.badgeApproved : styles.badgeRejected}>
                          {offer.isApproved ? 'Предварительно одобрено' : 'Отказ'}
                        </span>
                      </div>
                    </div>

                    <div className={styles.metricsGrid}>
                      <div className={styles.metricItem}>
                        <span className={styles.metricLabel}>Ставка годовых</span>
                        <span className={styles.metricValue}>{offer.annualInterestRate}%</span>
                      </div>
                      <div className={styles.metricItem}>
                        <span className={styles.metricLabel}>Ежемесячный платеж</span>
                        <span className={styles.metricValue}>{formatCurrency(offer.monthlyPayment)}</span>
                      </div>
                      <div className={styles.metricItem}>
                        <span className={styles.metricLabel}>Переплата</span>
                        <span className={styles.metricValue}>{formatCurrency(offer.overpayment)}</span>
                      </div>
                      <div className={styles.metricItem}>
                        <span className={styles.metricLabel}>Общая выплата</span>
                        <span className={styles.metricValue}>{formatCurrency(offer.totalPayment)}</span>
                      </div>
                      <div className={styles.metricItem}>
                        <span className={styles.metricLabel}>Показатель ПДН (PTI)</span>
                        <span className={styles.metricValue}>{offer.paymentToIncomeRatio}%</span>
                      </div>
                    </div>

                    <div className={styles.decisionFooter}>
                      {offer.isApproved ? (
                        <CheckCircle2 size={16} color="#16a34a" />
                      ) : (
                        <XCircle size={16} color="#dc2626" />
                      )}
                      <span>{offer.decisionReason}</span>
                    </div>
                  </div>
                ))}
              </div>
            </>
          ) : (
            !error && (
              <div className={styles.emptyState}>
                <Info size={32} style={{ marginBottom: '8px', opacity: 0.6 }} />
                <p>Укажите желаемые параметры кредита и нажмите «Рассчитать прогноз»</p>
              </div>
            )
          )}
        </div>
      </div>
    </div>
  );
};