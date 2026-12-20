# Demo Users

Seeded accounts for the local Crystal workspace (`acme` tenant). All passwords are the same demo password.

**Password for every account:** `Admin@123`

| Name | Email | Password | Role |
| --- | --- | --- | --- |
| Avery Stone | admin@acme.test | `Admin@123` | TenantAdmin |
| Nadia Okafor | ops@acme.test | `Admin@123` | TenantAdmin |
| Priya Nair | hr@acme.test | `Admin@123` | HR |
| Maya Iyer | maya.iyer@acme.test | `Admin@123` | HR |
| Tom Becker | tom.becker@acme.test | `Admin@123` | HR |
| Marcus Reed | manager@acme.test | `Admin@123` | Manager |
| Daniel Kim | daniel.kim@acme.test | `Admin@123` | Manager |
| Sara Mendez | sara.mendez@acme.test | `Admin@123` | Manager |
| Liam Chen | employee@acme.test | `Admin@123` | Employee |
| Oliver Park | oliver.park@acme.test | `Admin@123` | Employee |
| Zara Hussain | zara.hussain@acme.test | `Admin@123` | Employee |
| Noah Williams | noah.williams@acme.test | `Admin@123` | Employee |
| Emma Dubois | emma.dubois@acme.test | `Admin@123` | Employee |
| Rahul Verma | rahul.verma@acme.test | `Admin@123` | Employee |
| Lucas Moreau | lucas.moreau@acme.test | `Admin@123` | Finance |
| Ines Costa | ines.costa@acme.test | `Admin@123` | Finance |
| Hannah Schmidt | hannah.schmidt@acme.test | `Admin@123` | Recruiter |
| Arjun Rao | arjun.rao@acme.test | `Admin@123` | Recruiter |
| Grace Li | grace.li@acme.test | `Admin@123` | Auditor |
| Victor Hughes | victor.hughes@acme.test | `Admin@123` | Auditor |

## Platform administrator

Platform-level account (no tenant), full access across workspaces.

| Name | Email | Password | Role |
| --- | --- | --- | --- |
| Crystal Admin | platform@crystalspace.test | `Admin@123` | PlatformAdmin |

## Notes

- These credentials come from `Backend/src/CrystalSpace.Infrastructure/Persistence/DatabaseSeeder.cs` and only exist in a locally seeded development database.
- Web login: `http://localhost:5173/login` · API: `http://127.0.0.1:5080/api/v1/auth/login`.
- Seeded roles: TenantAdmin, HR, Manager, Employee, Finance, Recruiter, Auditor.
- Do not reuse this file or these passwords outside local development.
