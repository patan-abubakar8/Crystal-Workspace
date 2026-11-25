using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.DTOs;

namespace CrystalWorkspace.Application.Interfaces.Services;

public interface IPlanService
{
    Task<IReadOnlyList<PlanDto>> GetActivePlansAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<PlanDto>> GetAllPlansAsync(CancellationToken cancellationToken = default);
    Task<PlanDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PlanDto> CreateAsync(CreatePlanRequest request, CancellationToken cancellationToken = default);
    Task<PlanDto> UpdateAsync(Guid id, UpdatePlanRequest request, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}

public interface ITenantService
{
    Task<PagedResult<TenantDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<TenantDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TenantDto> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    Task<TenantDto> CreateAsync(CreateTenantRequest request, CancellationToken cancellationToken = default);
    Task<TenantDto> UpdateStatusAsync(Guid id, UpdateTenantStatusRequest request, CancellationToken cancellationToken = default);
}

public interface IOnboardingService
{
    Task<PagedResult<OnboardingRequestDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    Task<OnboardingRequestDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<OnboardingRequestDto> SubmitAsync(CreateOnboardingRequest request, CancellationToken cancellationToken = default);
    Task<OnboardingRequestDto> UpdateStatusAsync(Guid id, UpdateOnboardingStatusRequest request, CancellationToken cancellationToken = default);
}
