CrystalSpace --- Hours-Driven Project Management Module
Product Requirements & Implementation Specification
Status: Product specification draft
Module: Projects Management
Product: CrystalSpace
Primary principle: Hours are the source of truth. Financial values
are calculated from hours and rates.
1. Product vision
Build a project management module for service-based businesses where
every project is connected to a real customer, planned in hours,
executed through tasks, and measured through approved time entries.

CrystalSpace must connect internal project execution with a
customer-facing portal. Customers should be able to see their projects,
understand progress, review updates, submit requirements and feedback,
and approve submitted hours where approval is required.

This is not a generic project board. It is an hours-driven project
delivery and client collaboration system.
Core calculation
Budgeted Project Hours × Customer Billing Rate = Budgeted Project Value
Actual labour cost is calculated separately:
Approved Internal Hours × Employee Internal Cost Rate = Actual Labour Cost
For time-and-materials projects, billable revenue can be calculated from
approved billable hours:
Approved Billable Hours × Applicable Billing Rate = Earned Billable Amount
Keep billing rates, internal cost rates, employee payroll salary, and
client-approved hours as distinct concepts.
2. Product principles
1. Every project must belong to a customer. Customer association is
   mandatory.
2. Every project is planned and controlled through budgeted hours.
3. Project budget value is calculated from budgeted hours and billing
   rate; it is not an unrelated manually entered figure.
4. Budgeted hours are allocated to tasks and tracked against actual
   time.
5. Actual time must be recorded against a project and, wherever
   applicable, a task.
6. Internal time approval and client approval are separate workflow
   states.
7. Client users only see information explicitly made available to their
   customer account.
8. Customer requests, scope changes, approvals, feedback, and project
   updates must be traceable.
9. Existing Employees, Departments, Teams, Tasks, Time Tracking, and
   RBAC records must be reused. Do not duplicate these entities.
10. Payroll salary calculation is outside this module. Project labour
    cost is a management-cost calculation, not automatically the
    employee's payable salary.
3. Main modules and navigation
Internal workspace
- Project Dashboard
- Project Directory
- Create Project
- Project Workspace
- Customer Directory / Customer Details (reuse an existing Customer
  module if present)
- Project Time & Approvals
- Client Requests
- Project Reports
- Project Settings
Client portal
- Client Dashboard
- My Projects
- Project Details and Progress
- Project Updates
- Time Approval
- Requirements and Change Requests
- Feedback
- Documents and Shared Files
- Notifications
- Client Profile and Contacts
The client portal should be a secure, separate experience using the same
backend domain and project records. It must not be a second independent
project database.
4. Customer management and mandatory customer association
A project cannot be created without selecting an existing customer or
creating a customer record first.
Customer profile fields
Business details - Legal/business name - Display name - Customer
code (unique) - Customer type - Website - Industry - Tax/GST details
where applicable - Billing address - Registered address - Country,
state, city, postal code - Preferred currency - Time zone

Primary contact - Contact person's full name - Work email
(required) - Phone number with country code - Designation - Preferred
communication channel

Additional contacts - Multiple contacts per customer - Contact role,
such as billing, project owner, approver, technical contact - Email and
phone - Portal access eligibility - Active/inactive state

Commercial and operational settings - Default billing rate, if
applicable - Default payment terms (for future invoicing integration) -
Client approval requirement - Client approver(s) - Account owner /
internal relationship manager - Notes and attachments

Do not assume every customer contact is allowed to log into the portal.
Portal access must be explicitly invited and permissioned.
Customer relationship rules
- A customer can have multiple projects.
- A project belongs to exactly one customer.
- A customer can have multiple contacts and multiple portal users.
- A contact may be nominated as a project approver.
- Customer data must be tenant/organization scoped.
- Customer deletion must not cascade-delete project history,
  approvals, time entries, or financial records. Use
  deactivation/archival and preserve references.
5. Project creation and configuration
Required project information
- Project name
- Unique project code
- Customer
- Project description and objectives
- Project manager
- Owning department
- Assigned team(s)
- Start date
- Target completion date
- Project priority
- Project status
- Currency
- Budgeted hours
- Customer billing rate or rate-card reference
- Client approval policy
- Project visibility and client-portal publication settings
Optional configuration
- Project category/type
- Internal project reference
- Project tags
- Contract/reference number
- Time-and-materials or fixed-fee commercial model
- Scope document / statement of work
- Internal notes
- Client-visible description
- Project-specific working calendar
- Project-specific approval routing
The customer is mandatory. Other optionality should be governed by
business rules and permissions rather than hard-coded UI assumptions.
Project statuses
- Draft
- Planning
- Active
- On Hold
- Completed
- Cancelled
- Archived
Status changes must be audited. A completed or cancelled project must
not silently accept new work or time entries; authorized reopening must
be explicit and logged.
6. Hours-first budget and rate model
6.1 Budgeted project hours
Every project has a total approved budget of hours.

Example:

  Item                             Value
  Budgeted hours                     500
Customer billing rate        ₹800/hour
Calculated project value     ₹4,00,000

Formula:
Budgeted Project Value = Budgeted Hours × Customer Billing Rate
If different roles or employees have different customer billing rates,
support a rate card or task/assignment-level billing rate. The project
value should then be the sum of the relevant hour allocations multiplied
by their applicable rates. Do not multiply all hours by one rate if the
project uses multiple rates.
6.2 Internal cost rates
Maintain internal cost rates independently from customer billing rates.

Possible rate assignment hierarchy: 1. Employee-specific rate override
2. Role/designation rate 3. Organization default rate

The effective rate and its validity period must be recorded for
auditable historical calculations. Changes to a rate must not silently
rewrite previously approved historical cost records.
Actual Labour Cost = Approved Internal Hours × Effective Internal Cost Rate
6.3 Budget tracking
Display: - Total budgeted hours - Allocated hours - Unallocated hours -
Actual submitted hours - Internally approved hours - Client-approved
hours - Billable hours - Non-billable hours - Remaining budget hours -
Forecast hours to completion - Budget utilization percentage -
Calculated budget value - Actual labour cost - Billable value / earned
revenue where applicable

Keep these measures distinct. Submitted hours are not automatically
approved hours, and client-approved hours are not automatically invoices
or payments.
6.4 Budget revisions
- Support controlled budget revisions.
- Record old and new budgeted hours, reason, requester, approver, and
  timestamp.
- If a revision changes project value, recalculate using the
  applicable rate policy.
- Preserve previous budget versions.
- Notify internal stakeholders and, where configured, the client.
- Never silently overwrite the original baseline.
7. Task allocation against project hours
Budgeted hours are distributed to project tasks.

Example:

  Task                         Allocated hours
  UI/UX Design                             175
Backend Development                      125
Frontend Development                     100
Testing                                   50
Unallocated                               50
Total project budget             500
Task-level fields
- Task title and description
- Project reference
- Parent task / subtask relationship
- Assigned employee(s) and/or team
- Task owner
- Estimated/allocated hours
- Start date and due date
- Priority
- Status
- Dependencies
- Milestone reference (if milestones are enabled)
- Billable/non-billable classification
- Client visibility
- Internal notes and client-visible notes (separate
  fields/permissions)
Reuse the Tasks module. Projects should link to task records rather than
create a duplicate task system.
Allocation rules
- Track allocated and unallocated project hours.
- Prevent accidental over-allocation by default.
- If over-allocation is permitted by an organization policy, require a
  warning and authorized approval.
- Support reallocating hours between tasks with an audit trail.
- Reallocation must not rewrite historical time entries.
- Task estimate changes must update project allocation totals.
- Clearly distinguish task allocated hours from actual hours worked.
8. Time tracking and approval workflows
Time tracking is a critical dependency. Integrate with the existing Time
Tracking module if available; otherwise define the integration contract
and do not build a competing duplicate.
Time entry fields
- Employee
- Project
- Task
- Work date
- Start/end time or duration
- Total duration
- Work description
- Billable/non-billable
- Supporting attachment (optional)
- Submission timestamp
- Internal approval status
- Client approval status (where required)
- Approver and approval timestamps
- Rejection reason / requested correction
Recommended approval lifecycle
Draft
  → Submitted by Employee
  → Internal Manager Review
  → Internally Approved / Rejected
  → Client Review (if enabled)
  → Client Approved / Rejected / Clarification Requested
  → Locked for billing/reporting according to policy
Internal approval and client approval must be independent states. A
client must not be able to bypass internal approval.
Internal approval
- Employees submit time entries.
- Manager or authorized approver reviews them.
- Approver can approve, reject, or request correction.
- Rejection requires a reason.
- Changes after approval must create a revision or adjustment record.
- Approval history must be immutable and auditable.
Client hour approval
- Project configuration determines whether client approval is
  required.
- Only nominated client approvers can approve client-visible time.
- Client sees only permitted entries and descriptions.
- Client can approve, reject, or request clarification.
- Rejection/clarification requires a reason.
- Client approval must not grant access to internal employee cost
  rates, payroll, private notes, or other projects.
- Record the exact version of the time entry the client approved.
- Any later material edit must invalidate or supersede the prior
  approval through a traceable revision workflow.
Timesheet views
Internal: - My Timesheets - Team Timesheets - Pending Internal
Approval - Pending Client Approval - Approved - Rejected / Needs
Correction

Client: - Hours Awaiting Approval - Approved Hours - Rejected /
Clarification Requested - Period-wise summaries - Project/task-wise
summaries
9. Client portal
The client portal is a core feature, not an optional add-on.
9.1 Client dashboard
Show: - Customer's active projects - Completed projects - Project status
and progress - Upcoming milestones and deadlines - Latest project
updates - Pending hour approvals - Pending requirement approvals - Open
feedback/request threads - Shared documents - Recent activity relevant
to the customer

A client user must only see projects belonging to their customer account
and explicitly published to the portal.
9.2 Client project list
For each project show: - Project name and code - Short client-visible
description - Current status - Progress - Start date and target date -
Next milestone - Latest update - Pending action count

Never expose internal-only fields such as internal cost rate, employee
salary, private management notes, or internal risk commentary unless
explicitly and safely published.
9.3 Client project detail
Recommended sections: - Overview - Progress and milestones -
Client-visible tasks (only if enabled) - Project updates - Time
approval - Requirements and change requests - Feedback - Documents -
Meetings (if integrated) - Activity timeline
9.4 Client progress visibility
Progress should be derived from a documented calculation policy, for
example: - Weighted task completion, or - Milestone completion, or - A
project-manager-approved progress value with audit history.

Do not present an arbitrary percentage. Clearly label whether the
displayed progress is task-derived, milestone-derived, or manually
approved.

Internal and client-visible progress may differ if some work is
confidential. Any client-visible summary must be deliberately published.
10. Client updates and communication
The internal team must be able to publish structured project updates to
the client portal.
Update fields
- Update title
- Update body
- Project
- Update category
- Reporting period
- Progress summary
- Completed work
- Work in progress
- Upcoming work
- Risks/blockers (client-visible version only)
- Attachments
- Author
- Published timestamp
- Visibility state: Draft / Published / Archived
Update workflow
1. Team member or project manager prepares an update.
2. Update remains internal draft until reviewed/published if review is
   configured.
3. Authorized user publishes it to the client portal.
4. Client receives an in-app notification and optional email
   notification.
5. Client can acknowledge or respond if enabled.
6. The system records publication and subsequent changes.
Keep internal notes and client-facing updates separate. Do not
accidentally expose internal discussion when publishing an update.
11. Requirements, change requests, and feedback
Clients need a structured way to submit new requirements and communicate
changes.
11.1 Requirement / change request submission
Client can submit: - Title - Detailed description - Business reason -
Expected outcome - Priority - Desired date - Attachments - Related
project or task - Request type: New Requirement / Scope Change / Bug /
Clarification / Other
11.2 Request lifecycle
- Submitted
- Under Review
- Need More Information
- Accepted
- Rejected
- Estimated
- Awaiting Client Approval
- Approved
- Scheduled
- In Progress
- Completed
- Closed
A request must not automatically become committed project scope when
submitted.
11.3 Estimation and impact analysis
For each accepted request, internal users can record: - Estimated
additional hours - Affected tasks/milestones - Schedule impact - Rate
and calculated commercial impact - Resource/team impact - Scope notes -
Internal decision

The system calculates the estimated value from hours and applicable
billing rate.

Example:
Additional estimated hours × Applicable billing rate
= Estimated change-request value
11.4 Client approval of changes
- Publish the estimate and client-visible impact.
- Client can approve, reject, or request clarification.
- Only after required approval can the change be incorporated into the
  approved project baseline.
- On approval, create a new project budget/scope revision.
- Preserve the original baseline and full change history.
- Notify relevant project members and managers.
11.5 Feedback
Support feedback on: - Project progress - Milestones/deliverables -
Published updates - Completed tasks or deliverables - Overall client
experience

Feedback fields: - Rating (if configured) - Comment - Related item -
Attachments - Submitted by - Status - Internal response - Client-visible
response - Resolution history
12. Project workspace (internal)
Each project should have a dedicated workspace with these sections:
1. Overview
2. Tasks
3. Teams & Members
4. Milestones
5. Timeline
6. Time & Timesheets
7. Budget & Cost
8. Client Updates
9. Requirements / Change Requests
10. Client Feedback
11. Documents
12. Meetings
13. Activity & Audit
Overview content
- Customer and key contacts
- Project manager
- Department and assigned teams
- Budgeted hours and allocated hours
- Submitted, approved, and client-approved hours
- Actual labour cost and billable value (permission controlled)
- Project progress
- Milestones
- Upcoming deadlines
- Risks and blockers
- Recent activity
- Pending approvals and requests
13. Reports and analytics
Project reports
- Budgeted vs allocated vs actual hours
- Submitted vs internally approved vs client-approved hours
- Billable vs non-billable hours
- Hours by task
- Hours by employee
- Hours by team
- Hours by department
- Hours by customer/project
- Forecast vs actual hours
- Project value and labour cost
- Change-request hours and value
- Deadline and milestone performance
Customer reports
- Customer project portfolio
- Project status and progress
- Pending client approvals
- Approved hours by period
- Open requirements and change requests
- Feedback and unresolved issues
Financial reporting rules
- Do not call calculated billable value "revenue received".
- Do not call approved timesheets "invoices".
- Do not call project labour cost "employee salary".
- Payments, invoices, taxes, and payroll should be handled by their
  own modules/integrations with explicit reconciliation.
14. Notifications
Support in-app notifications and email notifications, based on user
preferences and organization policy.

Examples: - Project created / assigned - Project deadline approaching -
Budgeted hours nearing exhaustion - Task allocation exceeds available
hours - Time entry submitted - Internal time approval required - Client
time approval required - Time entry rejected / clarification requested -
Client update published - New client requirement submitted - Change
request estimated - Change request awaiting client approval - Client
feedback received - Milestone completed or delayed - Project status
changed

Notifications must respect user roles, customer boundaries, and client
visibility.
15. Roles, permissions, and data visibility
Use the existing dynamic RBAC system. Do not hard-code role names as the
sole authorization mechanism.

Possible permission groups: - Project view/create/update/archive -
Project assignment management - Budget and rate visibility - Internal
cost visibility - Time entry create/update/submit - Internal time
approval - Client time approval administration - Client update
draft/publish - Requirement review/estimation - Change request
approval - Client feedback management - Reports access - Client contact
and portal-user management - Client portal project visibility
configuration
Data scopes
Respect existing scopes such as: - Organization - Department - Team -
Assigned Projects - Own Records
Client portal security
- Authenticate client users separately from internal users, while
  using the established authentication architecture where appropriate.
- Associate each portal identity with a customer and one or more
  authorized contacts/roles.
- Enforce customer-level and project-level authorization on the server
  for every request.
- Never rely only on frontend route guards.
- Prevent insecure direct object reference (IDOR) access to other
  customers' records.
- Apply field-level response shaping to prevent leakage of internal
  rates, payroll, notes, or private documents.
- Use secure invitation, activation, password reset, session, and
  account deactivation flows.
- Log client approvals and important client actions.
16. Suggested domain entities
Adapt to existing domain conventions and inspect the current database
before creating anything. These are conceptual entities, not a command
to duplicate existing modules.
- Customer
- CustomerContact
- CustomerPortalUser / CustomerUserMembership
- Project
- ProjectMember
- ProjectTeam
- ProjectRate / ProjectRateCard
- EmployeeCostRate (or reuse an existing compensation/rate domain)
- ProjectBudgetRevision
- ProjectTaskAllocation (if allocation is not already represented in
  Tasks)
- ProjectMilestone
- TimeEntry (reuse existing Time Tracking entity where available)
- TimeEntryApproval
- ClientTimeApproval
- ProjectUpdate
- ClientRequirement
- ChangeRequestEstimate
- ChangeRequestApproval
- ClientFeedback
- ProjectDocumentLink
- ProjectActivity / AuditEvent (reuse shared audit infrastructure)
Use foreign keys and explicit relationships. Preserve history for
memberships, rates, allocations, approvals, and revisions where
required.
17. API design expectations
Follow existing API conventions and .NET 10 N-tier architecture. Exact
routes must be aligned with the current solution.

Potential API areas:
Customers
- Customer search/list/detail
- Create/update/deactivate customer
- Manage contacts
- Invite/deactivate portal users
Projects
- Project dashboard
- Project search/list/detail
- Create/update/status transitions
- Assign teams and members
- Publish/unpublish client portal visibility
- Project progress and budget summaries
Hours and approvals
- Task hour allocation
- Time entry submission
- Internal approval/rejection
- Client approval/rejection/clarification
- Approval history
- Budget and utilization summaries
Client portal
- Client dashboard
- Client project list/detail
- Client-visible updates
- Client hour approvals
- Submit requirement/change request
- View change estimates and respond
- Submit feedback
- View shared documents
Reporting
- Project hours and cost reports
- Customer portfolio reports
- Approval aging reports
- Budget utilization and forecast reports
Use DTOs, validation, pagination, filtering, sorting, consistent error
responses, cancellation tokens, and server-side authorization. Do not
expose EF entities directly.
18. Frontend architecture and UX
Use the existing frontend stack and conventions. Do not introduce a new
stack or replace existing UI libraries.

Expected qualities: - Premium, minimal, responsive SaaS interface -
Clear internal workspace vs client portal separation - Consistent
loading, error, empty, and success states - Accessible forms and
tables - Server-side pagination/filtering where appropriate - Zod
validation aligned with API contracts - TanStack Query for server
state - Reusable components and module-based organization - No hardcoded
production data - No fake actions or decorative controls without working
behavior

Possible module structure (adapt to existing repository):
src/
  modules/
    customers/
      api/
      components/
      hooks/
      pages/
      schemas/
      types/
    projects/
      api/
      components/
      hooks/
      pages/
      schemas/
      types/
    client-portal/
      api/
      components/
      hooks/
      pages/
      schemas/
      types/
Do not force this exact structure if the project already has an
established equivalent.
19. Audit, history, and data integrity
Audit at minimum: - Project creation and edits - Customer association
changes (if allowed) - Rate changes - Budget and scope revisions -
Task-hour allocation changes - Team/member assignments - Time entry
submissions and edits - Internal and client approvals/rejections -
Client updates published/edited/archived - Requirements and
change-request state changes - Client feedback and responses - Portal
invitations and access changes

Store actor, action, entity, timestamp, and relevant before/after values
or revision references. Protect audit history from ordinary
edits/deletes.

Use transactions for operations that update multiple related records,
especially approvals, budget revisions, and accepted change requests.
20. Non-functional requirements
- Secure tenant/customer isolation
- Server-side authorization
- Validation at API and domain boundaries
- Reliable auditability
- Time-zone-aware date/time handling
- Currency precision and explicit currency codes
- Concurrency handling for approvals and budget updates
- Idempotency or duplicate-submission protection where appropriate
- Performance for large project/customer lists
- Logging and observability
- Automated tests for critical calculations and authorization
  boundaries
- Data retention and archival rules
21. Testing requirements
Business logic tests
- Budgeted hours × billing rate
- Multi-rate project valuation
- Internal labour cost calculations
- Allocated, unallocated, and remaining hours
- Budget over-allocation policies
- Budget revision history
- Change-request estimate and approved baseline update
- Progress calculation policy
Workflow tests
- Employee time submission
- Internal approval/rejection
- Client approval/rejection/clarification
- Approval invalidation after material revision
- Client update publication
- Requirement submission and estimation
- Client change approval
- Feedback and response workflow
Security tests
- Client A cannot access Client B's projects
- Client cannot access unpublished projects
- Client cannot access internal notes or employee cost rates
- Unauthorized employees cannot approve time or change budgets
- Department/team/assigned-project scopes are enforced server-side
- Portal users can only perform actions allowed by their customer role
Integration tests
- Project-task relationship
- Project-team and employee assignments
- Time Tracking integration
- Customer portal identity mapping
- Notification delivery triggers
- Audit event creation
22. Implementation phases
Phase 0 --- Repository and architecture assessment
- Inspect current frontend and backend structure.
- Inspect Employee, Department, Team, RBAC, Customer (if present),
  Task, Time Tracking, Notification, and Audit modules.
- Identify reusable entities, services, components, and API
  conventions.
- Identify gaps and propose a safe implementation plan.
- Do not start coding before documenting dependencies and migration
  impact.
Phase 1 --- Customer foundation
- Confirm or implement Customer and Customer Contact capabilities.
- Ensure mandatory customer association for projects.
- Implement portal-user invitation and customer relationship model.
- Apply customer-level security boundaries.
Phase 2 --- Core Projects
- Project creation and directory
- Project dashboard
- Project workspace
- Project status and lifecycle
- Department/team/member assignment
Phase 3 --- Hours and budget engine
- Budgeted hours and rates
- Task-hour allocation
- Allocation validation
- Budget calculations and revisions
- Internal cost-rate integration
Phase 4 --- Time tracking and approvals
- Time-entry integration
- Employee submission
- Internal manager approval
- Client approval workflow
- Approval history and audit
Phase 5 --- Client portal
- Client dashboard and project list
- Client project detail and progress
- Client-visible updates
- Hour approvals
- Documents and notifications
Phase 6 --- Requirements and feedback
- New requirement submission
- Change request review and estimation
- Client approval and project baseline revision
- Feedback and responses
Phase 7 --- Reports, hardening, and release
- Project/customer reports
- RBAC and customer isolation tests
- Performance and accessibility checks
- End-to-end workflow tests
- Documentation and release readiness
Phases may be adjusted to match existing dependencies, but preserve the
business rules and security boundaries.
23. Mandatory coding-agent instructions
1. Analyze the existing repository before changing code.
2. Read and follow existing architecture, naming, design system, coding
   standards, and module patterns.
3. Reuse existing Employee, Department, Team, Task, Time Tracking,
   RBAC, Notification, and Audit capabilities.
4. Do not rebuild existing functionality or create duplicate
   entities/services.
5. Do not change unrelated modules or break existing workflows.
6. Do not assume that a UI field alone enforces a business rule;
   enforce rules server-side.
7. Do not trust client-supplied rates, costs, approval states, or
   calculated totals. Recalculate and validate on the server.
8. Never expose internal cost or payroll data to client users.
9. Keep internal and client-visible content explicitly separated.
10. Add migrations carefully and preserve existing data.
11. Add unit, integration, authorization, and end-to-end tests for
    critical workflows.
12. Implement one phase at a time; build and test after each phase.
13. Update design.md, features.md, progress.log, and
    AIContext.md according to the repository's existing documentation
    conventions.
14. Report changed files, migrations, APIs, tests, known gaps, and
    manual verification steps honestly.
15. Do not mark a feature complete unless it is implemented, connected,
    authorized, and tested.
24. Definition of done
The module is ready for pilot use when:
- Every project is linked to a customer.
- Customer contacts and portal permissions work.
- Project budget value is derived from budgeted hours and applicable
  billing rates.
- Project hours can be allocated to tasks and monitored.
- Actual time is captured and internally approved.
- Configured client hour approvals work with immutable history.
- Clients can securely see their project list, progress, and published
  updates.
- Clients can submit requirements and feedback.
- Change requests can be estimated in hours, approved, and
  incorporated through versioned budget/scope changes.
- Internal costs and client billing values are kept separate.
- Reports reconcile to underlying approved records.
- Customer isolation and RBAC tests pass.
- Existing modules continue to work without regression.
Product positioning: CrystalSpace helps service businesses plan
delivery in hours, manage execution and cost, and keep customers
informed and involved through one connected workspace.
