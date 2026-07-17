using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface ICustomerService
{
    Task<Result<IReadOnlyList<CustomerDto>>> GetAllAsync(string? search = null, CancellationToken ct = default);
    Task<Result<CustomerDto>> CreateAsync(CustomerDto dto, CancellationToken ct = default);
    Task<Result<CustomerDto>> UpdateAsync(int id, CustomerDto dto, CancellationToken ct = default);
    Task<Result> DeleteAsync(int id, CancellationToken ct = default);
    Task<Result> AddPaymentAsync(PaymentCreateDto dto, CancellationToken ct = default);
    Task<Result<int>> CreateInvoiceAsync(InvoiceCreateDto dto, CancellationToken ct = default);
    Task<Result<IReadOnlyList<CustomerStatementLineDto>>> GetStatementAsync(int customerId, DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<Result<IReadOnlyList<InvoiceListDto>>> GetInvoicesAsync(int? representativeId = null, CancellationToken ct = default);
    Task<Result<InvoiceListDto>> GetInvoiceByIdAsync(int id, CancellationToken ct = default);
    Task<Result<byte[]>> ExportInvoiceAsync(int id, string format, CancellationToken ct = default);
}
