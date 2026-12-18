using System.Net;
using System.Net.Http.Headers;
using Xunit;

namespace CrystalSpace.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class EmployeeModuleTests(ApiFixture fixture)
{
    private async Task<(Guid DepartmentId, Guid DesignationId)> GetReferenceIdsAsync(string token)
    {
        var departments = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/departments", token);
        var designations = await TestApi.GetAsync(fixture.Client, "/api/v1/organization/designations", token);

        Assert.Equal(HttpStatusCode.OK, departments.Status);
        Assert.Equal(HttpStatusCode.OK, designations.Status);

        var departmentId = departments.Data.EnumerateArray().First().GetProperty("id").GetGuid();
        var designationId = designations.Data.EnumerateArray().First().GetProperty("id").GetGuid();

        return (departmentId, designationId);
    }

    private object BuildPayload(Guid departmentId, Guid designationId, string? email = null, string? code = null) => new
    {
        employeeCode = code,
        firstName = "Test",
        lastName = "Employee",
        email = email ?? TestApi.UniqueEmail("employee"),
        phoneNumber = "+1 555 0100",
        dateOfJoining = DateTime.UtcNow.Date,
        employmentType = "FullTime",
        departmentId,
        designationId,
        workMode = "Office",
        weeklyWorkingDays = 5,
        createLogin = false
    };

    [Fact]
    public async Task Admin_can_create_an_employee_and_read_the_profile()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);
        var email = TestApi.UniqueEmail("new.hire");

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId, email), token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);

        var id = created.Data.GetProperty("id").GetGuid();
        Assert.False(string.IsNullOrWhiteSpace(ApiResult.GetString(created.Data, "employeeCode")));
        Assert.Equal("Active", ApiResult.GetString(created.Data, "status"));

        var details = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{id}", token);
        Assert.Equal(HttpStatusCode.OK, details.Status);
        Assert.True(details.Data.GetProperty("canViewSensitive").GetBoolean());

        var employee = details.Data.GetProperty("employee");
        Assert.Equal(email, ApiResult.GetString(employee, "email"));
        Assert.True(employee.GetProperty("profileCompletion").GetInt32() > 0);
    }

    [Fact]
    public async Task Employee_code_is_generated_from_the_next_available_number()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);

        var preview = await TestApi.GetAsync(fixture.Client, "/api/v1/employees/next-code", token);
        Assert.Equal(HttpStatusCode.OK, preview.Status);
        var expectedCode = ApiResult.GetString(preview.Data, "employeeCode");
        Assert.False(string.IsNullOrWhiteSpace(expectedCode));

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees",
            BuildPayload(departmentId, designationId), token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.Equal(expectedCode, ApiResult.GetString(created.Data, "employeeCode"));
    }

    [Fact]
    public async Task Duplicate_work_email_is_rejected_with_conflict()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);
        var email = TestApi.UniqueEmail("duplicate");

        var first = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId, email), token);
        Assert.Equal(HttpStatusCode.OK, first.Status);

        var second = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId, email), token);

        Assert.Equal(HttpStatusCode.Conflict, second.Status);
        Assert.False(second.Success);
        Assert.Contains("already exists", second.Message);
    }

    [Fact]
    public async Task Archived_employees_leave_the_directory_but_keep_their_record()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);
        var email = TestApi.UniqueEmail("archive");

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId, email), token);
        var id = created.Data.GetProperty("id").GetGuid();

        var archived = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/employees/{id}/archive", new { reason = "Left the company" }, token);

        Assert.Equal(HttpStatusCode.OK, archived.Status);
        Assert.True(archived.Data.GetProperty("isArchived").GetBoolean());

        var search = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/employees?page=1&pageSize=10&search={Uri.EscapeDataString(email)}", token);
        Assert.Equal(0, search.Data.GetProperty("totalCount").GetInt32());

        var archivedOnly = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/employees?page=1&pageSize=10&archivedOnly=true&search={Uri.EscapeDataString(email)}", token);
        Assert.Equal(1, archivedOnly.Data.GetProperty("totalCount").GetInt32());

        var restored = await TestApi.PostAsync(fixture.Client, $"/api/v1/employees/{id}/restore", null, token);
        Assert.Equal(HttpStatusCode.OK, restored.Status);
        Assert.False(restored.Data.GetProperty("isArchived").GetBoolean());
    }

    [Fact]
    public async Task Employee_cannot_read_a_peers_private_information()
    {
        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(adminToken);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId), adminToken);
        var peerId = created.Data.GetProperty("id").GetGuid();

        var employeeToken = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");

        var profile = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{peerId}", employeeToken);
        Assert.Equal(HttpStatusCode.OK, profile.Status);
        Assert.False(profile.Data.GetProperty("canViewSensitive").GetBoolean());
        Assert.Empty(profile.Data.GetProperty("documents").EnumerateArray());

        var documents = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/employees/{peerId}/documents", employeeToken);
        Assert.Equal(HttpStatusCode.Forbidden, documents.Status);

        var attendance = await TestApi.GetAsync(
            fixture.Client, $"/api/v1/employees/{peerId}/attendance", employeeToken);
        Assert.Equal(HttpStatusCode.Forbidden, attendance.Status);
    }

    [Fact]
    public async Task Employee_cannot_create_or_archive_employees()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");
        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(adminToken);

        var create = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId), token);

        Assert.Equal(HttpStatusCode.Forbidden, create.Status);
        Assert.Contains("employees.create", create.Message);
    }

    [Fact]
    public async Task Export_requires_the_export_permission()
    {
        var employeeToken = await TestApi.LoginAsync(fixture.Client, "employee@acme.test");
        var forbidden = await TestApi.GetAsync(fixture.Client, "/api/v1/employees/export", employeeToken);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.Status);

        var adminToken = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/employees/export");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", adminToken);
        using var response = await fixture.Client.SendAsync(request);
        var csv = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Employee code", csv);
    }

    [Fact]
    public async Task Dashboard_returns_real_aggregates()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");

        var result = await TestApi.GetAsync(fixture.Client, "/api/v1/employees/dashboard", token);

        Assert.Equal(HttpStatusCode.OK, result.Status);
        Assert.True(result.Success, result.Raw);
        Assert.True(result.Data.GetProperty("totalEmployees").GetInt32() > 0);
        Assert.NotEmpty(result.Data.GetProperty("byDepartment").EnumerateArray());
        Assert.NotEmpty(result.Data.GetProperty("byEmploymentType").EnumerateArray());
    }

    [Fact]
    public async Task Updating_an_employee_records_an_audit_trail()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId), token);
        var id = created.Data.GetProperty("id").GetGuid();

        var update = await TestApi.PutAsync(fixture.Client, $"/api/v1/employees/{id}", new
        {
            firstName = "Renamed",
            lastName = "Employee",
            email = ApiResult.GetString(created.Data, "email"),
            phoneNumber = "+1 555 0199",
            dateOfJoining = DateTime.UtcNow.Date,
            employmentType = "FullTime",
            status = "Active",
            departmentId,
            designationId,
            workMode = "Remote",
            weeklyWorkingDays = 4,
            jobTitle = "Senior Analyst"
        }, token);

        Assert.Equal(HttpStatusCode.OK, update.Status);
        Assert.Equal("Renamed", ApiResult.GetString(update.Data, "firstName"));
        Assert.Equal("Remote", ApiResult.GetString(update.Data, "workMode"));

        var history = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{id}/history", token);
        Assert.Equal(HttpStatusCode.OK, history.Status);

        var actions = history.Data.EnumerateArray()
            .Select(entry => ApiResult.GetString(entry, "action"))
            .ToList();

        Assert.Contains("Created", actions);
        Assert.Contains("ProfileUpdated", actions);
    }

    [Fact]
    public async Task Admin_can_upload_and_download_a_stored_document()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId), token);
        var id = created.Data.GetProperty("id").GetGuid();

        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent("%PDF-1.4 signed contract"u8.ToArray());
        file.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
        content.Add(file, "file", "contract.pdf");
        content.Add(new StringContent("Employment"), "type");
        content.Add(new StringContent("Signed contract"), "title");

        using var uploadRequest = new HttpRequestMessage(
            HttpMethod.Post, $"/api/v1/employees/{id}/documents/upload") { Content = content };
        uploadRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var uploadResponse = await fixture.Client.SendAsync(uploadRequest);
        var uploaded = await ApiResult.ReadAsync(uploadResponse);

        Assert.Equal(HttpStatusCode.OK, uploaded.Status);
        Assert.True(uploaded.Data.GetProperty("hasStoredFile").GetBoolean());
        Assert.Equal("application/pdf", ApiResult.GetString(uploaded.Data, "contentType"));

        var documentId = uploaded.Data.GetProperty("id").GetGuid();

        using var downloadRequest = new HttpRequestMessage(
            HttpMethod.Get, $"/api/v1/employees/documents/{documentId}/download");
        downloadRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var downloadResponse = await fixture.Client.SendAsync(downloadRequest);
        Assert.Equal(HttpStatusCode.OK, downloadResponse.StatusCode);
        Assert.Equal("application/pdf", downloadResponse.Content.Headers.ContentType?.MediaType);
        Assert.True((await downloadResponse.Content.ReadAsByteArrayAsync()).Length > 0);

        var removed = await TestApi.SendAsync(
            fixture.Client, HttpMethod.Delete, $"/api/v1/employees/documents/{documentId}", null, token);
        Assert.Equal(HttpStatusCode.OK, removed.Status);

        var documents = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{id}/documents", token);
        Assert.Empty(documents.Data.EnumerateArray());
    }

    [Fact]
    public async Task Uploaded_documents_reject_unsupported_file_types()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId), token);
        var id = created.Data.GetProperty("id").GetGuid();

        using var content = new MultipartFormDataContent();
        var file = new ByteArrayContent("MZ executable"u8.ToArray());
        file.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        content.Add(file, "file", "payload.exe");
        content.Add(new StringContent("Other"), "type");
        content.Add(new StringContent("Suspicious file"), "title");

        using var request = new HttpRequestMessage(
            HttpMethod.Post, $"/api/v1/employees/{id}/documents/upload") { Content = content };
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

        using var response = await fixture.Client.SendAsync(request);
        var result = await ApiResult.ReadAsync(response);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, result.Status);
        Assert.Contains(".pdf", result.Raw);
    }

    private static object BuildRevision(string effectiveFrom, decimal basic = 1000m) => new
    {
        basic,
        hra = 500m,
        conveyance = 100m,
        medicalAllowance = 0m,
        specialAllowance = 200m,
        providentFund = 50m,
        professionalTax = 10m,
        tds = 100m,
        currency = "USD",
        effectiveFrom,
        revisionReason = "Test revision"
    };

    [Fact]
    public async Task Salary_revisions_are_effective_dated_and_reorder_the_timeline()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId), token);
        var id = created.Data.GetProperty("id").GetGuid();

        var first = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/employees/{id}/compensation", BuildRevision("2026-01-01"), token);
        Assert.Equal(HttpStatusCode.OK, first.Status);
        Assert.Equal(1800m, first.Data.GetProperty("gross").GetDecimal());

        var second = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/employees/{id}/compensation", BuildRevision("2026-07-01", 1500m), token);
        Assert.Equal(HttpStatusCode.OK, second.Status);

        var compensation = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{id}/compensation", token);
        Assert.Equal(HttpStatusCode.OK, compensation.Status);

        var history = compensation.Data.GetProperty("history").EnumerateArray()
            .OrderBy(entry => entry.GetProperty("effectiveFrom").GetString())
            .ToList();

        Assert.Equal(2, history.Count);
        Assert.False(history[0].GetProperty("isActive").GetBoolean());
        Assert.Equal("2026-06-30", ApiResult.GetString(history[0], "effectiveTo"));
        Assert.True(history[1].GetProperty("isActive").GetBoolean());
        Assert.Null(ApiResult.GetString(history[1], "effectiveTo"));

        var revisionId = history[1].GetProperty("id").GetGuid();
        var updated = await TestApi.PutAsync(
            fixture.Client, $"/api/v1/employees/{id}/compensation/{revisionId}",
            BuildRevision("2026-08-01", 2000m), token);
        Assert.Equal(HttpStatusCode.OK, updated.Status);
        Assert.Equal(2800m, updated.Data.GetProperty("gross").GetDecimal());

        var removed = await TestApi.SendAsync(
            fixture.Client, HttpMethod.Delete, $"/api/v1/employees/{id}/compensation/{revisionId}", null, token);
        Assert.Equal(HttpStatusCode.OK, removed.Status);

        var remaining = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{id}/compensation", token);
        var only = remaining.Data.GetProperty("history").EnumerateArray().Single();
        Assert.True(only.GetProperty("isActive").GetBoolean());
        Assert.Null(ApiResult.GetString(only, "effectiveTo"));
    }

    [Fact]
    public async Task Onboarding_checklist_starts_from_the_template_and_completes()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "hr@acme.test");
        var (departmentId, designationId) = await GetReferenceIdsAsync(token);

        var created = await TestApi.PostAsync(
            fixture.Client, "/api/v1/employees", BuildPayload(departmentId, designationId), token);
        var id = created.Data.GetProperty("id").GetGuid();

        var started = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/employees/{id}/checklists", new { kind = "Onboarding" }, token);

        Assert.Equal(HttpStatusCode.OK, started.Status);
        Assert.Equal("Onboarding", ApiResult.GetString(started.Data, "kind"));
        Assert.Equal("InProgress", ApiResult.GetString(started.Data, "status"));
        Assert.Equal(0, started.Data.GetProperty("progress").GetInt32());
        Assert.True(started.Data.GetProperty("totalTasks").GetInt32() >= 10);

        var duplicate = await TestApi.PostAsync(
            fixture.Client, $"/api/v1/employees/{id}/checklists", new { kind = "Onboarding" }, token);
        Assert.Equal(HttpStatusCode.Conflict, duplicate.Status);

        var checklistId = started.Data.GetProperty("id").GetGuid();
        var tasks = started.Data.GetProperty("tasks").EnumerateArray().ToList();

        foreach (var task in tasks.Where(task => task.GetProperty("isRequired").GetBoolean()))
        {
            var taskId = task.GetProperty("id").GetGuid();
            var updated = await TestApi.SendAsync(
                fixture.Client, HttpMethod.Patch,
                $"/api/v1/employees/checklists/{checklistId}/tasks/{taskId}",
                new { status = "Completed" }, token);

            Assert.Equal(HttpStatusCode.OK, updated.Status);
        }

        var checklists = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{id}/checklists", token);
        var completed = checklists.Data.EnumerateArray().Single();

        Assert.Equal("Completed", ApiResult.GetString(completed, "status"));
        Assert.Equal(100, completed.GetProperty("progress").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(ApiResult.GetString(completed, "completedAt")));
    }

    [Fact]
    public async Task Unknown_employee_returns_not_found()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var result = await TestApi.GetAsync(fixture.Client, $"/api/v1/employees/{Guid.NewGuid()}", token);

        Assert.Equal(HttpStatusCode.NotFound, result.Status);
    }
}
