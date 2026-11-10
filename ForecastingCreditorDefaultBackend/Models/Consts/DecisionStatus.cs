namespace ForecastingCreditorDefaultBackend.Models.Consts;
public enum DecisionStatus
{
    Approved = 1,       // Одобрено
    ReviewRequired = 2, // Требуется ручной андеррайтинг
    Rejected = 3        // Отказ
}