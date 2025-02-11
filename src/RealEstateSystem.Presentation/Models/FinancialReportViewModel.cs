namespace RealEstateSystem.Presentation.Models;

public class FinancialReportViewModel
{
    public int PropertyId { get; set; }
    public string? PropertyName { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit => this.TotalIncome - this.TotalExpenses;
}
