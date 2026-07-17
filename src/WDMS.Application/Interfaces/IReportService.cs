using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface IReportService
{
    Task<Result<ProfitLossReportDto>> GetProfitLossAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<Result<IReadOnlyList<InventoryMovementReportDto>>> GetInventoryMovementsAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<Result<IReadOnlyList<SalesReportDto>>> GetSalesReportAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<Result<ReportsChartDto>> GetChartsAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<Result<IReadOnlyList<RepSettlementReportDto>>> GetRepresentativeSettlementsAsync(DateTime from, DateTime to, CancellationToken ct = default);
    Task<Result> AddExpenseAsync(ExpenseCreateDto dto, CancellationToken ct = default);
    Task ExportToExcelAsync<T>(IReadOnlyList<T> data, string filePath, string sheetName, CancellationToken ct = default);
    Task ExportToPdfAsync(string title, IReadOnlyList<string[]> rows, string filePath, CancellationToken ct = default);
}
