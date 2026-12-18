namespace CrystalSpace.Application.DTOs;

/// <summary>
/// Effective permission set for one module (page) of the caller's workspace.
/// Mirrors the shape the frontend permission context consumes.
/// </summary>
public sealed record PagePermissionDto(
    string Module,
    bool CanView,
    bool CanCreate,
    bool CanUpdate,
    bool CanDelete,
    bool CanExport = false,
    bool CanArchive = false);
