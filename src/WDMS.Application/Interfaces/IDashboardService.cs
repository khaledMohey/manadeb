using WDMS.Application.Common;
using WDMS.Application.DTOs;

namespace WDMS.Application.Interfaces;

public interface IDashboardService
{
    Task<Result<DashboardDto>> GetDashboardAsync(CancellationToken ct = default);
}
