export interface AuthResponseDto {
  token: string;
  userId: string;
  borrowerId?: string | null;
  email: string;
  fullName: string;
  roles: string[];
}

export interface LoginDto {
  email: string;
  password: string;
}

export interface RegisterBorrowerDto {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  birthDate: string; // формат YYYY-MM-DD
  passportNumber: string;
  snils: string;
}

export interface CreditForecastRequestDto {
  requestedAmount: number;
  termMonths: number;
  monthlyIncome: number;
  currentMonthlyDebtPayments: number;
  creditHistoryDelinquencies: number;
  loanType?: number | null;
  rateId?: string | null;
}

export interface BankOfferForecastDto {
  bankId: string;
  bankName: string;
  rateId: string;
  rateTitle: string;
  loanType: number;
  isCollateralRequired: boolean;
  annualInterestRate: number;
  monthlyPayment: number;
  totalPayment: number;
  overpayment: number;
  paymentToIncomeRatio: number;
  defaultProbability: number;
  riskLevel: 'Low' | 'Medium' | 'High' | 'Critical' | string;
  isApproved: boolean;
  decisionReason: string;
}

export interface CreditForecastResponseDto {
  borrowerId: string;
  borrowerFullName: string;
  borrowerAge: number;
  requestedAmount: number;
  termMonths: number;
  offers: BankOfferForecastDto[];
}

export interface CalculationHistoryItemDto {
  id: string;
  calculatedAt: string;
  bankName: string;
  rateTitle: string;
  annualInterestRate: number;
  requestedAmount: number;
  termMonths: number;
  monthlyPayment: number;
  totalPayment: number;
  overpayment: number;
}

export interface BankResponseDto {
  id: string;
  name: string;
  bic: string;
  inn: string;
  licenseNumber?: string | null;
  isActive: boolean;
  ratesCount: number;
}

export interface CreateBankDto {
  name: string;
  bic: string;
  inn: string;
  licenseNumber?: string | null;
  isActive: boolean;
}

export interface UpdateBankDto extends CreateBankDto {}

export interface RateResponseDto {
  id: string;
  bankId: string;
  bankName: string;
  title: string;
  loanType: number;
  minAmount: number;
  maxAmount: number;
  minTermMonths: number;
  maxTermMonths: number;
  baseInterestRate: number;
  isCollateralRequired: boolean;
}

export interface CreateRateDto {
  bankId: string;
  title: string;
  loanType: number;
  minAmount: number;
  maxAmount: number;
  minTermMonths: number;
  maxTermMonths: number;
  baseInterestRate: number;
  isCollateralRequired: boolean;
}

export interface UpdateRateDto extends CreateRateDto {}