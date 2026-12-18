using System.Net;
using Xunit;

namespace CrystalSpace.IntegrationTests;

[Collection(ApiCollection.Name)]
public sealed class ProjectModuleTests(ApiFixture fixture)
{
    private async Task<Guid> CreateCustomerAsync(string token)
    {
        var created = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/communication/customers",
            new
            {
                name = "Project Customer " + Guid.NewGuid(),
                contactName = "Portal Approver",
                email = TestApi.UniqueEmail("project.customer"),
                phone = "+1 555 0120",
                company = "Project Customer LLC",
                address = "100 Delivery Road",
                taxId = "TX-100",
                notes = "Integration test customer"
            },
            token);

        Assert.Equal(HttpStatusCode.OK, created.Status);
        Assert.True(created.Success, created.Raw);
        return created.Data.GetProperty("id").GetGuid();
    }

    private async Task<Guid> CreateProjectAsync(string token, Guid? customerId)
    {
        var created = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/projects",
            new
            {
                name = "Project " + Guid.NewGuid(),
                code = "PRJ-" + Guid.NewGuid().ToString("N")[..8],
                clientName = "Project Customer",
                customerId,
                description = "Integration test project",
                priority = "High",
                projectType = "Fixed",
                startDate = DateOnly.FromDateTime(DateTime.UtcNow),
                endDate = (DateOnly?)null,
                budgetedHours = 100,
                billableHoursBudget = 80,
                budgetAmount = (decimal?)80000,
                hourlyRate = (decimal?)800,
                managerEmployeeId = (Guid?)null,
                departmentId = (Guid?)null,
                currency = "USD",
                clientPortalEnabled = true,
                clientApprovalRequired = true
            },
            token);

        Assert.True(created.Success, created.Raw);
        return created.Data.GetProperty("id").GetGuid();
    }

    [Fact]
    public async Task Project_requires_an_active_customer()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");

        var created = await TestApi.PostAsync(
            fixture.Client,
            "/api/v1/projects",
            new
            {
                name = "Customerless Project",
                code = "PRJ-CUSTOMERLESS",
                clientName = (string?)null,
                customerId = (Guid?)null,
                description = "Should be rejected",
                priority = "Medium",
                projectType = "Fixed",
                startDate = DateOnly.FromDateTime(DateTime.UtcNow),
                endDate = (DateOnly?)null,
                budgetedHours = 10,
                billableHoursBudget = 10,
                budgetAmount = (decimal?)1000,
                hourlyRate = (decimal?)100,
                managerEmployeeId = (Guid?)null,
                departmentId = (Guid?)null
            },
            token);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, created.Status);
        Assert.Contains("customer", created.Raw, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Milestone_update_requirement_feedback_and_document_workflows_are_connected()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var customerId = await CreateCustomerAsync(token);
        var projectId = await CreateProjectAsync(token, customerId);

        var milestone = await TestApi.PostAsync(
            fixture.Client,
            $"/api/v1/projects/{projectId}/milestones",
            new { name = "Pilot delivery", description = "Deliver pilot", dueDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(30)) },
            token);
        Assert.Equal(HttpStatusCode.OK, milestone.Status);

        var update = await TestApi.PostAsync(
            fixture.Client,
            $"/api/v1/projects/{projectId}/updates",
            new
            {
                title = "Weekly update",
                body = "The pilot is progressing.",
                category = "Progress",
                completedWork = "Discovery",
                workInProgress = "Implementation",
                upcomingWork = "Pilot review",
                risks = "No blockers"
            },
            token);
        Assert.Equal(HttpStatusCode.OK, update.Status);

        var requirement = await TestApi.PostAsync(
            fixture.Client,
            $"/api/v1/projects/{projectId}/requirements",
            new
            {
                title = "Add export",
                description = "Add CSV export",
                requestType = "NewRequirement",
                priority = "High",
                desiredDate = (DateOnly?)DateOnly.FromDateTime(DateTime.UtcNow.AddDays(45))
            },
            token);
        Assert.Equal(HttpStatusCode.OK, requirement.Status);
        var requirementId = requirement.Data.GetProperty("id").GetGuid();

        var estimate = await TestApi.PutAsync(
            fixture.Client,
            $"/api/v1/projects/requirements/{requirementId}/estimate",
            new { estimatedHours = 12.5, estimatedValue = 10000, internalDecision = "Recommended" },
            token);
        Assert.Equal(HttpStatusCode.OK, estimate.Status);

        var approve = await TestApi.PutAsync(
            fixture.Client,
            $"/api/v1/projects/requirements/{requirementId}/review",
            new { decision = "approve", reason = "Approved by client" },
            token);
        Assert.Equal(HttpStatusCode.OK, approve.Status);

        var summary = await TestApi.GetAsync(
            fixture.Client,
            $"/api/v1/projects/{projectId}/summary",
            token);
        Assert.Equal(HttpStatusCode.OK, summary.Status);
        Assert.Equal(112.5, summary.Data.GetProperty("budgetedHours").GetDouble(), 2);
    }

    [Fact]
    public async Task Internal_approval_precedes_client_approval()
    {
        var token = await TestApi.LoginAsync(fixture.Client, "admin@acme.test");
        var customerId = await CreateCustomerAsync(token);
        var projectId = await CreateProjectAsync(token, customerId);

        var timeLog = await TestApi.PostAsync(
            fixture.Client,
            $"/api/v1/projects/{projectId}/time-logs",
            new
            {
                taskId = (Guid?)null,
                date = DateOnly.FromDateTime(DateTime.UtcNow),
                hours = 4,
                billable = true,
                description = "Implementation"
            },
            token);
        Assert.Equal(HttpStatusCode.OK, timeLog.Status);
        var timeLogId = timeLog.Data.GetProperty("id").GetGuid();

        var clientReview = await TestApi.PutAsync(
            fixture.Client,
            $"/api/v1/projects/time-logs/{timeLogId}/client-review",
            new { decision = "approve", reason = "Approved" },
            token);

        Assert.Equal(HttpStatusCode.BadRequest, clientReview.Status);
        Assert.Contains("internally approved", clientReview.Raw, StringComparison.OrdinalIgnoreCase);
    }
}
