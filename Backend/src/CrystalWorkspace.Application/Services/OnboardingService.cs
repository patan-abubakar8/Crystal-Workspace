using CrystalWorkspace.Application.Common;
using CrystalWorkspace.Application.DTOs;
using CrystalWorkspace.Application.Interfaces;
using CrystalWorkspace.Application.Interfaces.Services;
using CrystalWorkspace.Domain.Entities;
using CrystalWorkspace.Domain.Enums;
using CrystalWorkspace.Domain.Exceptions;

namespace CrystalWorkspace.Application.Services;

public sealed class OnboardingService(IUnitOfWork unitOfWork) : IOnboardingService
{
    public async Task<PagedResult<OnboardingRequestDto>> GetPagedAsync(int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var paged = await unitOfWork.OnboardingRequests.GetPagedAsync(
            page,
            pageSize,
            orderBy: q => q.OrderByDescending(r => r.CreatedAt),
            cancellationToken: cancellationToken);

        var items = paged.Items.Select(MapToDto).ToList();
        return new PagedResult<OnboardingRequestDto>(items, paged.TotalCount, paged.Page, paged.PageSize);
    }

    public async Task<OnboardingRequestDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.OnboardingRequests.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(OnboardingRequest), id);
        return MapToDto(entity);
    }

    public async Task<OnboardingRequestDto> SubmitAsync(CreateOnboardingRequest request, CancellationToken cancellationToken = default)
    {
        var entity = new OnboardingRequest
        {
            CompanyName = request.CompanyName.Trim(),
            ContactName = request.ContactName.Trim(),
            Email = request.Email.Trim().ToLowerInvariant(),
            Phone = request.Phone?.Trim(),
            EmployeeCount = request.EmployeeCount,
            Message = request.Message?.Trim(),
            RequestedPlanSlug = request.RequestedPlanSlug?.Trim().ToLowerInvariant(),
            Status = OnboardingStatus.Pending
        };

        await unitOfWork.OnboardingRequests.AddAsync(entity, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    public async Task<OnboardingRequestDto> UpdateStatusAsync(Guid id, UpdateOnboardingStatusRequest request, CancellationToken cancellationToken = default)
    {
        var entity = await unitOfWork.OnboardingRequests.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException(nameof(OnboardingRequest), id);

        entity.Status = request.Status;
        entity.UpdatedAt = DateTime.UtcNow;

        unitOfWork.OnboardingRequests.Update(entity);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToDto(entity);
    }

    private static OnboardingRequestDto MapToDto(OnboardingRequest r) => new(
        r.Id,
        r.CompanyName,
        r.ContactName,
        r.Email,
        r.Phone,
        r.EmployeeCount,
        r.Message,
        r.RequestedPlanSlug,
        r.Status,
        r.CreatedAt);
}
