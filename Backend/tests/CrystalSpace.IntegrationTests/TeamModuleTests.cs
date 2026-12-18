using System.Net;
using System.Text.Json;
using Xunit;

namespace CrystalSpace.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class TeamModuleTests(ApiFixture fixture)
{
    private static object BuildTeam(
        Guid? departmentId, string name, string? code = null, Guid? leaderEmployeeId = null,
        string? status = null) => new
    {
        name,
        code,
        description = $"{name} description",
        departmentId,
        leaderEmployeeId,
        assistantLeaderEmployeeId = (Guid?)null,
        status,
        category = "Engineering",
        location = "Tower B",
        workMode = "Hybrid"
    };

    private async Task<Guid> CreateDepartmentAsync(string token, string name)
    {
        var created = await TestApi.PostAsync(fixture.Client, "/api/v1/departments", new
        {
            name,
            description = "Team test department",
            status = "Active"
        }, token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        return created.Data.GetProperty("id").GetGuid();
    }

    private async Task<Guid> CreateDesignationAsync(string token)
    {
        var designations = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/designations", token);
        Assert.Equal(HttpStatusCode.OK, designations.Status);
        return designations.Data.EnumerateArray().First().GetProperty("id").GetGuid();
    }

    private async Task<Guid> CreateEmployeeAsync(string token, Guid departmentId, Guid designationId)
    {
        var created = await TestApi.PostAsync(fixture.Client, "/api/v1/employees", new
        {
            firstName = "Team",
            lastName = "Member",
            email = TestApi.UniqueEmail("team.member"),
            phoneNumber = "+1 555 0133",
            dateOfJoining = DateTime.UtcNow.Date,
            employmentType = "FullTime",
            departmentId,
            designationId,
            workMode = "Office",
            weeklyWorkingDays = 5
        }, token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);

        return created.Data.GetProperty("id").GetGuid();
    }

    private async Task<Guid> CreateTeamAsync(string token, Guid departmentId, string name, Guid? leaderId = null)
    {
        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams", BuildTeam(departmentId, name, leaderEmployeeId: leaderId), token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);

        return created.Data.GetProperty("id").GetGuid();
    }

    [Fact]
    public async Task Hr_can_create_a_team_inside_a_department()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var departmentId = await CreateDepartmentAsync(token, "Team Host Alpha");

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams",
            BuildTeam(departmentId, "Core Platform Squad"), token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);
        Assert.StartsWith("TEAM-", ApiResult.GetString(created.Data, "code"));
        Assert.Equal("Active", ApiResult.GetString(created.Data, "status"));
        Assert.Equal(departmentId, created.Data.GetProperty("departmentId").GetGuid());
        Assert.Equal("Team Host Alpha", ApiResult.GetString(created.Data, "departmentName"));
        Assert.Equal(0, created.Data.GetProperty("memberCount").GetInt32());

        var list = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/teams?page=1&pageSize=20&departmentId={departmentId}", token);

        Assert.Equal(HttpStatusCode.OK, list.Status);
        Assert.Equal(1, list.Data.GetProperty("totalCount").GetInt32());

        var department = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/departments/{departmentId}", token);
        Assert.Equal(1, department.Data.GetProperty("teamCount").GetInt32());
    }

    [Fact]
    public async Task A_team_must_belong_to_an_existing_department()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");

        var missing = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams", BuildTeam(null, "Orphan Team"), token);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.Status);
        Assert.Contains("must belong to a department", missing.Raw);

        var unknown = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams", BuildTeam(Guid.NewGuid(), "Ghost Team"), token);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.Status);
        Assert.Contains("not found", unknown.Raw);
    }

    [Fact]
    public async Task Duplicate_team_code_is_rejected()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var departmentId = await CreateDepartmentAsync(token, "Team Code Department");

        var first = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams", BuildTeam(departmentId, "Code Squad One", "SQ1"), token);
        Assert.Equal(HttpStatusCode.OK, first.Status);

        var second = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams", BuildTeam(departmentId, "Code Squad Two", "SQ1"), token);

        Assert.Equal(HttpStatusCode.Conflict, second.Status);
        Assert.Contains("already exists", second.Message);
    }

    [Fact]
    public async Task Team_leader_must_be_an_active_employee()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var departmentId = await CreateDepartmentAsync(token, "Team Leader Department");
        var designationId = await CreateDesignationAsync(token);
        var employeeId = await CreateEmployeeAsync(token, departmentId, designationId);

        var exited = await TestApi.SendAsync(
            fixture.Client, HttpMethod.Patch, $"/api/v1/employees/{employeeId}/status",
            new { status = "Exited", reason = "Left" }, token);
        Assert.Equal(HttpStatusCode.OK, exited.Status);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams",
            BuildTeam(departmentId, "Led By Exited", leaderEmployeeId: employeeId), token);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, created.Status);
        Assert.Contains("active employee", created.Raw);
    }

    [Fact]
    public async Task Memberships_are_recorded_and_drive_the_primary_team()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var departmentId = await CreateDepartmentAsync(token, "Membership Department");
        var designationId = await CreateDesignationAsync(token);
        var employeeId = await CreateEmployeeAsync(token, departmentId, designationId);
        var teamId = await CreateTeamAsync(token, departmentId, "Membership Squad");

        var added = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/teams/{teamId}/members",
            new { employeeIds = new[] { employeeId }, role = "Senior Member", isPrimary = true }, token);

        Assert.Equal(HttpStatusCode.OK, added.Status);
        Assert.Equal(1, added.Data.GetProperty("added").GetInt32());

        var detail = await TestApi.GetAsync(fixture.Client, $"/api/v1/teams/{teamId}", token);
        Assert.Equal(HttpStatusCode.OK, detail.Status);

        var member = detail.Data.GetProperty("members").EnumerateArray()
            .Single(item => item.GetProperty("employeeId").GetGuid() == employeeId);

        Assert.Equal("Senior Member", ApiResult.GetString(member, "role"));
        Assert.True(member.GetProperty("isPrimary").GetBoolean());
        Assert.True(member.GetProperty("isActive").GetBoolean());

        var teams = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/teams?page=1&pageSize=5&departmentId={departmentId}", token);
        var summary = teams.Data.GetProperty("items").EnumerateArray()
            .Single(item => item.GetProperty("id").GetGuid() == teamId);
        Assert.Equal(1, summary.GetProperty("memberCount").GetInt32());

        var duplicate = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/teams/{teamId}/members",
            new { employeeIds = new[] { employeeId }, role = "Member" }, token);
        Assert.Equal(0, duplicate.Data.GetProperty("added").GetInt32());

        var removed = await TestApi.SendAsync(
            fixture.Client, HttpMethod.Delete, $"/api/v1/teams/{teamId}/members/{employeeId}", null, token);
        Assert.Equal(HttpStatusCode.OK, removed.Status);

        var afterRemoval = await TestApi.GetAsync(fixture.Client, $"/api/v1/teams/{teamId}", token);
        Assert.Equal(0, afterRemoval.Data.GetProperty("memberCount").GetInt32());

        var history = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{employeeId}/history", token);
        var actions = history.Data.EnumerateArray().Select(entry => ApiResult.GetString(entry, "action")).ToList();
        Assert.Contains("TeamMembershipAdded", actions);
        Assert.Contains("TeamMembershipRemoved", actions);
    }

    [Fact]
    public async Task Archiving_a_team_requires_moving_members_first()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var departmentId = await CreateDepartmentAsync(token, "Team Archive Department");
        var designationId = await CreateDesignationAsync(token);
        var employeeId = await CreateEmployeeAsync(token, departmentId, designationId);
        var teamId = await CreateTeamAsync(token, departmentId, "Archive Squad");

        await TestApi.PostAsync(
            fixture.Client, $"/api/v1/teams/{teamId}/members",
            new { employeeIds = new[] { employeeId }, role = "Member", isPrimary = true }, token);

        var blocked = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/teams/{teamId}/archive", new { reason = "Restructure" }, token);

        Assert.False(blocked.Success);
        Assert.Contains("active members", blocked.Message ?? blocked.Raw);

        await TestApi.SendAsync(
            fixture.Client, HttpMethod.Delete, $"/api/v1/teams/{teamId}/members/{employeeId}", null, token);

        var archived = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/teams/{teamId}/archive", new { reason = "Restructure" }, token);

        Assert.Equal(HttpStatusCode.OK, archived.Status);
        Assert.Equal("Archived", ApiResult.GetString(archived.Data, "status"));
        Assert.True(archived.Data.GetProperty("isArchived").GetBoolean());

        var restored = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/teams/{teamId}/restore", null, token);
        Assert.Equal("Active", ApiResult.GetString(restored.Data, "status"));
    }

    [Fact]
    public async Task Team_events_appear_in_the_department_activity()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var departmentId = await CreateDepartmentAsync(token, "Team Activity Department");
        var teamId = await CreateTeamAsync(token, departmentId, "Activity Squad");

        var renamed = await TestApi.PutAsync(
            fixture.Client, $"/api/v1/teams/{teamId}",
            BuildTeam(departmentId, "Activity Squad Renamed"), token);
        Assert.Equal(HttpStatusCode.OK, renamed.Status);

        var activity = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/departments/{departmentId}/activity", token);
        Assert.Equal(HttpStatusCode.OK, activity.Status);

        var actions = activity.Data.EnumerateArray().Select(entry => ApiResult.GetString(entry, "action")).ToList();
        Assert.Contains("TeamCreated", actions);
        Assert.Contains("TeamUpdated", actions);
    }

    [Fact]
    public async Task Employee_cannot_create_teams()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/teams", BuildTeam(Guid.NewGuid(), "Unauthorized Squad"), token);

        Assert.Equal(HttpStatusCode.Forbidden, created.Status);
        Assert.Contains("departments.manage", created.Message);
    }
}
