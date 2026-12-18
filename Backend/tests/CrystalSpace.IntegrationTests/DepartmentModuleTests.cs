using System.Net;
using System.Text.Json;
using Xunit;

namespace CrystalSpace.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class DepartmentModuleTests(ApiFixture fixture)
{
    private static object BuildDepartment(
        string name,
        string? code = null,
        Guid? parentDepartmentId = null,
        Guid? managerEmployeeId = null,
        string? status = null,
        string? category = null) => new
    {
        name,
        code,
        description = $"{name} description",
        category,
        logoUrl = (string?)null,
        status,
        parentDepartmentId,
        managerEmployeeId,
        assistantManagerEmployeeId = (Guid?)null,
        administratorEmployeeId = (Guid?)null,
        reportingManagerEmployeeId = (Guid?)null,
        location = "Head office",
        officeLocation = "Floor 2",
        costCenterCode = "CC-100",
        email = (string?)null,
        contactNumber = "+1 555 0100",
        effectiveFrom = (DateOnly?)null
    };

    private async Task<Guid> CreateDepartmentAsync(string token, string name, Guid? parentId = null)
    {
        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/departments", BuildDepartment(name, parentDepartmentId: parentId), token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);

        return created.Data.GetProperty("id").GetGuid();
    }

    private async Task<(Guid DepartmentId, Guid DesignationId)> ReferenceIdsAsync(string token)
    {
        var departments = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/departments", token);
        var designations = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/designations", token);

        Assert.Equal(HttpStatusCode.OK, departments.Status);
        Assert.Equal(HttpStatusCode.OK, designations.Status);

        return (
            departments.Data.EnumerateArray().First().GetProperty("id").GetGuid(),
            designations.Data.EnumerateArray().First().GetProperty("id").GetGuid());
    }

    private async Task<Guid> CreateEmployeeAsync(
        string token, Guid departmentId, Guid designationId, bool createLogin = false, string? password = null)
    {
        var created = await TestApi.PostAsync(fixture.Client, "/api/v1/employees", new
        {
            firstName = "Dept",
            lastName = "Member",
            email = TestApi.UniqueEmail("dept.member"),
            phoneNumber = "+1 555 0111",
            dateOfJoining = DateTime.UtcNow.Date,
            employmentType = "FullTime",
            departmentId,
            designationId,
            workMode = "Office",
            weeklyWorkingDays = 5,
            createLogin,
            temporaryPassword = password
        }, token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);

        return created.Data.GetProperty("id").GetGuid();
    }

    [Fact]
    public async Task Hr_can_create_a_department_with_an_auto_generated_code()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/departments",
            BuildDepartment("Platform Reliability", category: "Engineering"), token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);

        var code = ApiResult.GetString(created.Data, "code");
        Assert.False(string.IsNullOrWhiteSpace(code));
        Assert.StartsWith("DEP-", code);
        Assert.Equal("Active", ApiResult.GetString(created.Data, "status"));
        Assert.Equal("Engineering", ApiResult.GetString(created.Data, "category"));

        var name = ApiResult.GetString(created.Data, "name")!;
        var search = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/departments?page=1&pageSize=10&search={Uri.EscapeDataString(name)}", token);

        Assert.Equal(HttpStatusCode.OK, search.Status);
        Assert.Equal(1, search.Data.GetProperty("totalCount").GetInt32());
    }

    [Fact]
    public async Task Duplicate_department_code_is_rejected()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");

        var first = await TestApi.PostAsync(
            fixture.Client, "/api/v1/departments", BuildDepartment("Code Owner One", "ZZ1"), token);
        Assert.Equal(HttpStatusCode.OK, first.Status);

        var second = await TestApi.PostAsync(
            fixture.Client, "/api/v1/departments", BuildDepartment("Code Owner Two", "ZZ1"), token);

        Assert.Equal(HttpStatusCode.Conflict, second.Status);
        Assert.Contains("already exists", second.Message);
    }

    [Fact]
    public async Task Hierarchy_rejects_self_parenting_and_cycles()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var parentId = await CreateDepartmentAsync(token, "Cycle Parent");
        var childId = await CreateDepartmentAsync(token, "Cycle Child", parentId);

        var selfParent = await TestApi.PutAsync(
            fixture.Client, $"/api/v1/departments/{parentId}",
            BuildDepartment("Cycle Parent", parentDepartmentId: parentId), token);

        Assert.False(selfParent.Success);
        Assert.Contains("own parent", selfParent.Message ?? selfParent.Raw);

        var cycle = await TestApi.PutAsync(
            fixture.Client, $"/api/v1/departments/{parentId}",
            BuildDepartment("Cycle Parent", parentDepartmentId: childId), token);

        Assert.False(cycle.Success);
        Assert.Contains("circular", cycle.Message ?? cycle.Raw);

        var hierarchy = await TestApi.GetAsync(fixture.Client, "/api/v1/departments/hierarchy", token);
        Assert.Equal(HttpStatusCode.OK, hierarchy.Status);

        static bool Contains(JsonElement nodes, Guid id) =>
            nodes.EnumerateArray().Any(node =>
                node.GetProperty("id").GetGuid() == id ||
                Contains(node.GetProperty("children"), id));

        Assert.True(Contains(hierarchy.Data, parentId));
    }

    [Fact]
    public async Task Department_head_must_be_an_active_employee()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var (departmentId, designationId) = await ReferenceIdsAsync(token);

        var employeeId = await CreateEmployeeAsync(token, departmentId, designationId);

        var exited = await TestApi.SendAsync(
            fixture.Client, HttpMethod.Patch, $"/api/v1/employees/{employeeId}/status",
            new { status = "Exited", reason = "Left the company" }, token);
        Assert.Equal(HttpStatusCode.OK, exited.Status);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/departments",
            BuildDepartment("Led By Exited", managerEmployeeId: employeeId), token);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, created.Status);
        Assert.Contains("not an active employee", created.Raw);
    }

    [Fact]
    public async Task Archiving_requires_employees_to_be_transferred_first()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (_, designationId) = await ReferenceIdsAsync(token);

        var sourceId = await CreateDepartmentAsync(token, "Archive Source");
        var targetId = await CreateDepartmentAsync(token, "Archive Target");

        var employeeId = await CreateEmployeeAsync(token, sourceId, designationId);

        var blocked = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/departments/{sourceId}/archive",
            new { reason = "No longer needed" }, token);

        Assert.False(blocked.Success);
        Assert.Contains("Transfer", blocked.Message ?? blocked.Raw);

        var transfer = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/departments/{targetId}/employees",
            new { employeeIds = new[] { employeeId }, reason = "Restructure" }, token);

        Assert.Equal(HttpStatusCode.OK, transfer.Status);
        Assert.Equal(1, transfer.Data.GetProperty("moved").GetInt32());

        var archived = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/departments/{sourceId}/archive",
            new { reason = "No longer needed" }, token);

        Assert.Equal(HttpStatusCode.OK, archived.Status);
        Assert.Equal("Archived", ApiResult.GetString(archived.Data, "status"));
        Assert.True(archived.Data.GetProperty("isArchived").GetBoolean());
    }

    [Fact]
    public async Task Transferring_an_employee_preserves_identity_and_records_history()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (_, designationId) = await ReferenceIdsAsync(token);

        var sourceId = await CreateDepartmentAsync(token, "Transfer Source");
        var targetId = await CreateDepartmentAsync(token, "Transfer Target");
        var employeeId = await CreateEmployeeAsync(token, sourceId, designationId);

        var transfer = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/departments/{targetId}/employees",
            new { employeeIds = new[] { employeeId }, reason = "Promotion", effectiveDate = "2026-12-01" }, token);

        Assert.Equal(HttpStatusCode.OK, transfer.Status);

        var profile = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{employeeId}", token);
        Assert.Equal(HttpStatusCode.OK, profile.Status);
        Assert.Equal(targetId, profile.Data.GetProperty("employee").GetProperty("departmentId").GetGuid());

        var history = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{employeeId}/history", token);
        Assert.Contains("DepartmentTransferred", history.Data.EnumerateArray()
            .Select(entry => ApiResult.GetString(entry, "action")));

        var transfers = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/departments/transfers?departmentId={targetId}", token);
        Assert.Equal(HttpStatusCode.OK, transfers.Status);

        var record = transfers.Data.EnumerateArray().Single(item => item.GetProperty("employeeId").GetGuid() == employeeId);
        Assert.Equal(sourceId, record.GetProperty("fromDepartmentId").GetGuid());
        Assert.Equal(targetId, record.GetProperty("toDepartmentId").GetGuid());
        Assert.Equal("Promotion", ApiResult.GetString(record, "reason"));

        var reassigned = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/departments/{targetId}/employees",
            new { employeeIds = new[] { employeeId } }, token);

        Assert.Equal(1, reassigned.Data.GetProperty("unchanged").GetInt32());
        Assert.Equal(0, reassigned.Data.GetProperty("moved").GetInt32());
    }

    [Fact]
    public async Task Department_activity_records_creation_and_status_changes()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var departmentId = await CreateDepartmentAsync(token, "Audited Department");

        var deactivated = await TestApi.SendAsync(
            fixture.Client, HttpMethod.Patch, $"/api/v1/departments/{departmentId}/status",
            new { status = "Inactive", reason = "Merged with another team" }, token);

        Assert.Equal(HttpStatusCode.OK, deactivated.Status);
        Assert.Equal("Inactive", ApiResult.GetString(deactivated.Data, "status"));

        var activity = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/departments/{departmentId}/activity", token);

        Assert.Equal(HttpStatusCode.OK, activity.Status);

        var actions = activity.Data.EnumerateArray()
            .Select(entry => ApiResult.GetString(entry, "action"))
            .ToList();

        Assert.Contains("Created", actions);
        Assert.Contains("StatusChanged", actions);
    }

    [Fact]
    public async Task Department_dashboard_returns_real_aggregates()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");

        var dashboard = await TestApi.GetAsync(fixture.Client, "/api/v1/departments/dashboard", token);

        Assert.Equal(HttpStatusCode.OK, dashboard.Status);
        Assert.True(dashboard.Success, dashboard.Raw);
        Assert.True(dashboard.Data.GetProperty("totalDepartments").GetInt32() > 0);
        Assert.True(dashboard.Data.GetProperty("totalEmployees").GetInt32() > 0);
        Assert.NotEmpty(dashboard.Data.GetProperty("headcountByDepartment").EnumerateArray());
    }

    [Fact]
    public async Task Employee_without_management_access_only_sees_their_own_department()
    {
        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (_, designationId) = await ReferenceIdsAsync(adminToken);

        var ownDepartmentId = await CreateDepartmentAsync(adminToken, "Scoped Department");
        var otherDepartmentId = await CreateDepartmentAsync(adminToken, "Out Of Scope");

        var email = TestApi.UniqueEmail("scoped.member");

        var created = await TestApi.PostAsync(fixture.Client, "/api/v1/employees", new
        {
            firstName = "Scoped",
            lastName = "Member",
            email,
            phoneNumber = "+1 555 0122",
            dateOfJoining = DateTime.UtcNow.Date,
            employmentType = "FullTime",
            departmentId = ownDepartmentId,
            designationId,
            workMode = "Office",
            weeklyWorkingDays = 5,
            createLogin = true,
            temporaryPassword = "Employee@123"
        }, adminToken);

        Assert.Equal(HttpStatusCode.OK, created.Status);

        var employeeToken = await TestApi.LoginAsync(fixture.Client, email, "Employee@123");

        var list = await TestApi.GetAsync(fixture.Client, "/api/v1/departments?page=1&pageSize=50", employeeToken);
        Assert.Equal(HttpStatusCode.OK, list.Status);

        var ids = list.Data.GetProperty("items").EnumerateArray()
            .Select(item => item.GetProperty("id").GetGuid())
            .ToList();

        Assert.Contains(ownDepartmentId, ids);
        Assert.DoesNotContain(otherDepartmentId, ids);

        var forbidden = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/departments/{otherDepartmentId}", employeeToken);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.Status);

        var own = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/departments/{ownDepartmentId}", employeeToken);
        Assert.Equal(HttpStatusCode.OK, own.Status);
    }

    [Fact]
    public async Task Employee_cannot_create_departments()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/departments", BuildDepartment("Unauthorized Department"), token);

        Assert.Equal(HttpStatusCode.Forbidden, created.Status);
        Assert.Contains("departments.manage", created.Message);
    }
}
