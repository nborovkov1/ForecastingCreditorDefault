import React, { useEffect, useState } from 'react';
import { Landmark, Percent, Plus, Pencil, Trash2, AlertCircle, CheckCircle2 } from 'lucide-react';
import api from '../api/axiosInstance';
import type {
  BankResponseDto,
  CreateBankDto,
  RateResponseDto,
  CreateRateDto,
} from '../types/api.types';
import styles from './AdminPage.module.css';

const emptyBankForm: CreateBankDto = {
  name: '',
  bic: '',
  inn: '',
  licenseNumber: '',
  isActive: true,
};

const emptyRateForm: CreateRateDto = {
  bankId: '',
  title: '',
  loanType: 0,
  minAmount: 50000,
  maxAmount: 5000000,
  minTermMonths: 6,
  maxTermMonths: 60,
  baseInterestRate: 16.5,
  isCollateralRequired: false,
};

export const AdminPage: React.FC = () => {
  const [activeTab, setActiveTab] = useState<'banks' | 'rates'>('banks');

  const [banks, setBanks] = useState<BankResponseDto[]>([]);
  const [rates, setRates] = useState<RateResponseDto[]>([]);
  const [loading, setLoading] = useState(false);
  const [submitting, setSubmitting] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [success, setSuccess] = useState<string | null>(null);

  // Состояние формы банка
  const [bankForm, setBankForm] = useState<CreateBankDto>(emptyBankForm);
  const [editingBankId, setEditingBankId] = useState<string | null>(null);

  // Состояние формы тарифа
  const [rateForm, setRateForm] = useState<CreateRateDto>(emptyRateForm);
  const [editingRateId, setEditingRateId] = useState<string | null>(null);

  const loadData = async () => {
    setLoading(true);
    setError(null);
    try {
      const [banksRes, ratesRes] = await Promise.all([
        api.get<BankResponseDto[]>('/Banks'),
        api.get<RateResponseDto[]>('/Rates'),
      ]);
      setBanks(banksRes.data);
      setRates(ratesRes.data);

      // Если у формы тарифа еще не выбран банк, подставляем первый доступный
      if (banksRes.data.length > 0) {
        setRateForm((prev) => ({
          ...prev,
          bankId: prev.bankId || banksRes.data[0].id,
        }));
      }
    } catch (err: any) {
      setError(err.response?.data?.message || 'Ошибка загрузки справочников.');
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    loadData();
  }, []);

  const notifySuccess = (msg: string) => {
    setError(null);
    setSuccess(msg);
    setTimeout(() => setSuccess(null), 3500);
  };

  const notifyError = (err: any, fallback: string) => {
    setSuccess(null);
    const data = err.response?.data;
    if (data?.errors) {
      const firstKey = Object.keys(data.errors)[0];
      setError(data.errors[firstKey]?.[0] || fallback);
    } else {
      setError(data?.message || fallback);
    }
  };

  // --- Обработчики для Банков ---

  const handleBankSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      if (editingBankId) {
        await api.put(`/Banks/${editingBankId}`, bankForm);
        notifySuccess('Данные банка обновлены.');
      } else {
        await api.post('/Banks', bankForm);
        notifySuccess('Новый банк добавлен.');
      }
      setBankForm(emptyBankForm);
      setEditingBankId(null);
      await loadData();
    } catch (err: any) {
      notifyError(err, 'Не удалось сохранить данные банка.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleEditBank = (bank: BankResponseDto) => {
    setEditingBankId(bank.id);
    setBankForm({
      name: bank.name,
      bic: bank.bic,
      inn: bank.inn,
      licenseNumber: bank.licenseNumber ?? '',
      isActive: bank.isActive,
    });
  };

  const handleCancelBankEdit = () => {
    setEditingBankId(null);
    setBankForm(emptyBankForm);
  };

  const handleDeleteBank = async (id: string) => {
    if (!window.confirm('Удалить банк и связанные тарифы?')) return;
    try {
      await api.delete(`/Banks/${id}`);
      if (editingBankId === id) handleCancelBankEdit();
      notifySuccess('Банк удален.');
      await loadData();
    } catch (err: any) {
      notifyError(err, 'Не удалось удалить банк.');
    }
  };

  // --- Обработчики для Тарифов ---

  const handleRateSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSubmitting(true);
    try {
      if (editingRateId) {
        await api.put(`/Rates/${editingRateId}`, rateForm);
        notifySuccess('Тариф обновлен.');
      } else {
        await api.post('/Rates', rateForm);
        notifySuccess('Новый кредитный тариф добавлен.');
      }
      setRateForm({
        ...emptyRateForm,
        bankId: banks[0]?.id ?? '',
      });
      setEditingRateId(null);
      await loadData();
    } catch (err: any) {
      notifyError(err, 'Не удалось сохранить тариф.');
    } finally {
      setSubmitting(false);
    }
  };

  const handleEditRate = (rate: RateResponseDto) => {
    setEditingRateId(rate.id);
    setRateForm({
      bankId: rate.bankId,
      title: rate.title,
      loanType: rate.loanType,
      minAmount: rate.minAmount,
      maxAmount: rate.maxAmount,
      minTermMonths: rate.minTermMonths,
      maxTermMonths: rate.maxTermMonths,
      baseInterestRate: rate.baseInterestRate,
      isCollateralRequired: rate.isCollateralRequired,
    });
  };

  const handleCancelRateEdit = () => {
    setEditingRateId(null);
    setRateForm({
      ...emptyRateForm,
      bankId: banks[0]?.id ?? '',
    });
  };

  const handleDeleteRate = async (id: string) => {
    if (!window.confirm('Удалить кредитный тариф?')) return;
    try {
      await api.delete(`/Rates/${id}`);
      if (editingRateId === id) handleCancelRateEdit();
      notifySuccess('Тариф удален.');
      await loadData();
    } catch (err: any) {
      notifyError(err, 'Не удалось удалить тариф.');
    }
  };

  const formatMoney = (val: number) =>
    new Intl.NumberFormat('ru-RU', { maximumFractionDigits: 0 }).format(val) + ' ₽';

  const getLoanTypeLabel = (loanType: number) => {
    switch (loanType) {
      case 0: return 'Потребительский';
      case 1: return 'Ипотека';
      case 2: return 'Автокредит';
      case 3: return 'Рефинансирование';
      default: return `Тип ${loanType}`;
    }
  };

  return (
    <div className="pageContainer">
      <div className={styles.header}>
        <h1 className={styles.title}>Панель управления</h1>
        <p className={styles.subtitle}>
          Администрирование справочника банков-партнеров и кредитных программ
        </p>
      </div>

      <div className={styles.tabs}>
        <button
          type="button"
          className={activeTab === 'banks' ? styles.tabBtnActive : styles.tabBtn}
          onClick={() => {
            setActiveTab('banks');
            setError(null);
          }}
        >
          <Landmark size={18} />
          <span>Банки ({banks.length})</span>
        </button>

        <button
          type="button"
          className={activeTab === 'rates' ? styles.tabBtnActive : styles.tabBtn}
          onClick={() => {
            setActiveTab('rates');
            setError(null);
          }}
        >
          <Percent size={18} />
          <span>Кредитные тарифы ({rates.length})</span>
        </button>
      </div>

      {error && (
        <div className={styles.errorBox}>
          <AlertCircle size={18} />
          <span>{error}</span>
        </div>
      )}

      {success && (
        <div className={styles.successBox}>
          <CheckCircle2 size={18} />
          <span>{success}</span>
        </div>
      )}

      {activeTab === 'banks' ? (
        <div className={styles.layout}>
          <div className={styles.formCard}>
            <h2 className={styles.formTitle}>
              {editingBankId ? 'Редактировать банк' : 'Добавить банк'}
            </h2>

            <form onSubmit={handleBankSubmit} className={styles.form}>
              <div className={styles.field}>
                <label className={styles.label}>Название банка</label>
                <input
                  type="text"
                  required
                  value={bankForm.name}
                  onChange={(e) => setBankForm({ ...bankForm, name: e.target.value })}
                  placeholder="ПАО Сбербанк"
                  className={styles.input}
                />
              </div>

              <div className={styles.row}>
                <div className={styles.field}>
                  <label className={styles.label}>БИК (9 цифр)</label>
                  <input
                    type="text"
                    required
                    minLength={9}
                    maxLength={9}
                    value={bankForm.bic}
                    onChange={(e) => setBankForm({ ...bankForm, bic: e.target.value })}
                    placeholder="044525225"
                    className={styles.input}
                  />
                </div>

                <div className={styles.field}>
                  <label className={styles.label}>ИНН (10–12 цифр)</label>
                  <input
                    type="text"
                    required
                    minLength={10}
                    maxLength={12}
                    value={bankForm.inn}
                    onChange={(e) => setBankForm({ ...bankForm, inn: e.target.value })}
                    placeholder="7707083893"
                    className={styles.input}
                  />
                </div>
              </div>

              <div className={styles.field}>
                <label className={styles.label}>Номер лицензии</label>
                <input
                  type="text"
                  value={bankForm.licenseNumber ?? ''}
                  onChange={(e) => setBankForm({ ...bankForm, licenseNumber: e.target.value })}
                  placeholder="1481"
                  className={styles.input}
                />
              </div>

              <label className={styles.checkboxRow}>
                <input
                  type="checkbox"
                  checked={bankForm.isActive}
                  onChange={(e) => setBankForm({ ...bankForm, isActive: e.target.checked })}
                />
                <span>Банк активен (участвует в расчетах)</span>
              </label>

              <div className={styles.actionsRow}>
                <button type="submit" disabled={submitting} className={styles.submitBtn}>
                  {editingBankId ? null : <Plus size={16} />}
                  <span>
                    {submitting
                      ? 'Сохранение...'
                      : editingBankId
                      ? 'Сохранить изменения'
                      : 'Добавить банк'}
                  </span>
                </button>
                {editingBankId && (
                  <button type="button" onClick={handleCancelBankEdit} className={styles.cancelBtn}>
                    Отмена
                  </button>
                )}
              </div>
            </form>
          </div>

          <div className={styles.tableCard}>
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Название</th>
                  <th>БИК / ИНН</th>
                  <th>Лицензия</th>
                  <th>Тарифов</th>
                  <th>Статус</th>
                  <th>Действия</th>
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={6} className={styles.emptyCell}>
                      Загрузка...
                    </td>
                  </tr>
                ) : banks.length === 0 ? (
                  <tr>
                    <td colSpan={6} className={styles.emptyCell}>
                      Банки пока не добавлены
                    </td>
                  </tr>
                ) : (
                  banks.map((bank) => (
                    <tr key={bank.id}>
                      <td>
                        <strong>{bank.name}</strong>
                      </td>
                      <td>
                        <div>БИК: {bank.bic}</div>
                        <div style={{ fontSize: '12px', color: '#6b7280' }}>ИНН: {bank.inn}</div>
                      </td>
                      <td>{bank.licenseNumber || '—'}</td>
                      <td>{bank.ratesCount}</td>
                      <td>
                        <span className={bank.isActive ? styles.statusActive : styles.statusInactive}>
                          {bank.isActive ? 'Активен' : 'Отключен'}
                        </span>
                      </td>
                      <td>
                        <div className={styles.rowActions}>
                          <button
                            type="button"
                            onClick={() => handleEditBank(bank)}
                            className={styles.iconBtnEdit}
                            title="Редактировать"
                          >
                            <Pencil size={15} />
                          </button>
                          <button
                            type="button"
                            onClick={() => handleDeleteBank(bank.id)}
                            className={styles.iconBtnDelete}
                            title="Удалить"
                          >
                            <Trash2 size={15} />
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </div>
      ) : (
        <div className={styles.layout}>
          <div className={styles.formCard}>
            <h2 className={styles.formTitle}>
              {editingRateId ? 'Редактировать тариф' : 'Добавить кредитный тариф'}
            </h2>

            <form onSubmit={handleRateSubmit} className={styles.form}>
              <div className={styles.field}>
                <label className={styles.label}>Банк</label>
                <select
                  required
                  value={rateForm.bankId}
                  onChange={(e) => setRateForm({ ...rateForm, bankId: e.target.value })}
                  className={styles.select}
                >
                  <option value="">Выберите банк</option>
                  {banks.map((b) => (
                    <option key={b.id} value={b.id}>
                      {b.name}
                    </option>
                  ))}
                </select>
              </div>

              <div className={styles.field}>
                <label className={styles.label}>Название тарифа</label>
                <input
                  type="text"
                  required
                  value={rateForm.title}
                  onChange={(e) => setRateForm({ ...rateForm, title: e.target.value })}
                  placeholder="Потребительский на любые цели"
                  className={styles.input}
                />
              </div>

              <div className={styles.row}>
                <div className={styles.field}>
                  <label className={styles.label}>Тип кредита</label>
                  <select
                    value={rateForm.loanType}
                    onChange={(e) => setRateForm({ ...rateForm, loanType: Number(e.target.value) })}
                    className={styles.select}
                  >
                    <option value={0}>Потребительский</option>
                    <option value={1}>Ипотека</option>
                    <option value={2}>Автокредит</option>
                    <option value={3}>Рефинансирование</option>
                  </select>
                </div>

                <div className={styles.field}>
                  <label className={styles.label}>Базовая ставка (% годовых)</label>
                  <input
                    type="number"
                    step="0.01"
                    min={0.01}
                    max={100}
                    required
                    value={rateForm.baseInterestRate}
                    onChange={(e) =>
                      setRateForm({ ...rateForm, baseInterestRate: Number(e.target.value) })
                    }
                    className={styles.input}
                  />
                </div>
              </div>

              <div className={styles.row}>
                <div className={styles.field}>
                  <label className={styles.label}>Мин. сумма (₽)</label>
                  <input
                    type="number"
                    min={1000}
                    step={1000}
                    required
                    value={rateForm.minAmount}
                    onChange={(e) => setRateForm({ ...rateForm, minAmount: Number(e.target.value) })}
                    className={styles.input}
                  />
                </div>

                <div className={styles.field}>
                  <label className={styles.label}>Макс. сумма (₽)</label>
                  <input
                    type="number"
                    min={1000}
                    step={1000}
                    required
                    value={rateForm.maxAmount}
                    onChange={(e) => setRateForm({ ...rateForm, maxAmount: Number(e.target.value) })}
                    className={styles.input}
                  />
                </div>
              </div>

              <div className={styles.row}>
                <div className={styles.field}>
                  <label className={styles.label}>Мин. срок (мес.)</label>
                  <input
                    type="number"
                    min={1}
                    max={360}
                    required
                    value={rateForm.minTermMonths}
                    onChange={(e) =>
                      setRateForm({ ...rateForm, minTermMonths: Number(e.target.value) })
                    }
                    className={styles.input}
                  />
                </div>

                <div className={styles.field}>
                  <label className={styles.label}>Макс. срок (мес.)</label>
                  <input
                    type="number"
                    min={1}
                    max={360}
                    required
                    value={rateForm.maxTermMonths}
                    onChange={(e) =>
                      setRateForm({ ...rateForm, maxTermMonths: Number(e.target.value) })
                    }
                    className={styles.input}
                  />
                </div>
              </div>

              <label className={styles.checkboxRow}>
                <input
                  type="checkbox"
                  checked={rateForm.isCollateralRequired}
                  onChange={(e) =>
                    setRateForm({ ...rateForm, isCollateralRequired: e.target.checked })
                  }
                />
                <span>Требуется залог</span>
              </label>

              <div className={styles.actionsRow}>
                <button type="submit" disabled={submitting} className={styles.submitBtn}>
                  {editingRateId ? null : <Plus size={16} />}
                  <span>
                    {submitting
                      ? 'Сохранение...'
                      : editingRateId
                      ? 'Сохранить изменения'
                      : 'Добавить тариф'}
                  </span>
                </button>
                {editingRateId && (
                  <button type="button" onClick={handleCancelRateEdit} className={styles.cancelBtn}>
                    Отмена
                  </button>
                )}
              </div>
            </form>
          </div>

          <div className={styles.tableCard}>
            <table className={styles.table}>
              <thead>
                <tr>
                  <th>Банк и тариф</th>
                  <th>Тип</th>
                  <th>Ставка</th>
                  <th>Сумма</th>
                  <th>Срок</th>
                  <th>Залог</th>
                  <th>Действия</th>
                </tr>
              </thead>
              <tbody>
                {loading ? (
                  <tr>
                    <td colSpan={7} className={styles.emptyCell}>
                      Загрузка...
                    </td>
                  </tr>
                ) : rates.length === 0 ? (
                  <tr>
                    <td colSpan={7} className={styles.emptyCell}>
                      Тарифы пока не добавлены
                    </td>
                  </tr>
                ) : (
                  rates.map((rate) => (
                    <tr key={rate.id}>
                      <td>
                        <strong>{rate.title}</strong>
                        <div style={{ fontSize: '12px', color: '#6b7280' }}>{rate.bankName}</div>
                      </td>
                      <td>{getLoanTypeLabel(rate.loanType)}</td>
                      <td>
                        <strong>{rate.baseInterestRate}%</strong>
                      </td>
                      <td style={{ fontSize: '13px' }}>
                        {formatMoney(rate.minAmount)} — {formatMoney(rate.maxAmount)}
                      </td>
                      <td style={{ fontSize: '13px' }}>
                        {rate.minTermMonths}–{rate.maxTermMonths} мес.
                      </td>
                      <td>{rate.isCollateralRequired ? 'Да' : 'Нет'}</td>
                      <td>
                        <div className={styles.rowActions}>
                          <button
                            type="button"
                            onClick={() => handleEditRate(rate)}
                            className={styles.iconBtnEdit}
                            title="Редактировать"
                          >
                            <Pencil size={15} />
                          </button>
                          <button
                            type="button"
                            onClick={() => handleDeleteRate(rate.id)}
                            className={styles.iconBtnDelete}
                            title="Удалить"
                          >
                            <Trash2 size={15} />
                          </button>
                        </div>
                      </td>
                    </tr>
                  ))
                )}
              </tbody>
            </table>
          </div>
        </div>
      )}
    </div>
  );
};