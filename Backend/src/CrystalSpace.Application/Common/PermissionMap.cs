using CrystalSpace.Application.DTOs;

namespace CrystalSpace.Application.Common;

/// <summary>
/// Projects a flat list of granted permission keys (for example
/// <c>employees.create</c>) onto the per-module view/create/update/delete shape
/// used by the frontend navigation and page guards.
/// </summary>
public static class PermissionMap
{
    private static readonly string[] WriteActions = ["manage", "approve"];

    /// <summary>
    /// Every module known to <see cref="PermissionCatalog"/> is present in the
    /// result, so callers never have to distinguish "no permission" from
    /// "unknown module". Platform administrators receive full access.
    /// </summary>
    public static IReadOnlyDictionary<string, PagePermissionDto> Build(
        IEnumerable<string> grantedKeys,
        bool isPlatformAdmin)
    {
        var granted = new HashSet<string>(grantedKeys, StringComparer.OrdinalIgnoreCase);

        return PermissionCatalog.All
            .GroupBy(definition => definition.Module, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => BuildEntry(group.Key, group, granted, isPlatformAdmin),
                StringComparer.OrdinalIgnoreCase);
    }

    private static PagePermissionDto BuildEntry(
        string module,
        IEnumerable<PermissionDefinition> definitions,
        HashSet<string> granted,
        bool isPlatformAdmin)
    {
        var actions = definitions
            .Select(definition => definition.Action)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        bool Has(string action) =>
            isPlatformAdmin || (actions.Contains(action) && granted.Contains($"{module}.{action}"));

        var manages = Has("manage");

        return new PagePermissionDto(
            module,
            CanView: Has("view"),
            CanCreate: manages || Has("create") || Has("apply"),
            CanUpdate: manages || Has("update") || WriteActions.Any(Has),
            CanDelete: manages || Has("delete"),
            CanExport: manages || Has("export"),
            CanArchive: manages || Has("archive"));
    }
}
