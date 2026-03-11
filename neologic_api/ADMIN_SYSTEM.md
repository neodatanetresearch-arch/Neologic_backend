# NeoLogicApi Admin Management System

## Folder structure (additions)

```
NeologicApi/
├── Constants/
│   ├── Roles.cs           # Admin, User
│   └── Policies.cs        # RequireAdmin, RequireSubscription
├── Models/
│   ├── User.cs            # + Role, SubscriptionEndDate
│   ├── UserRole.cs        # enum UserRole { User, Admin }
│   ├── AuditLog.cs
│   ├── GlobalSetting.cs
│   └── DTOs/
│       └── AdminDtos.cs   # AdminUserListItem, AuditLogEntryDto, etc.
├── Data/
│   └── AppDbContext.cs    # + AuditLogs, GlobalSettings
├── Services/
│   ├── IAuditLogService.cs / AuditLogService.cs
│   ├── IAdminService.cs / AdminService.cs
│   ├── ISubscriptionAccessService.cs / SubscriptionAccessService.cs
│   └── IGlobalSettingService.cs / GlobalSettingService.cs
├── Filters/
│   └── SubscriptionAuthorizationFilter.cs
├── Controllers/
│   └── AdminController.cs
└── Scripts/
    ├── AdminSchema.sql    # Add columns/tables
    └── CreateFirstAdmin.sql
```

## Access flow

1. **Request** → Authentication (JWT) → Authorization (role/subscription).
2. **JWT** includes `ClaimTypes.Role` (Admin or User) and `NameIdentifier` (userId).
3. **Admin endpoints** (`/api/admin/*`): require policy `RequireAdmin` (role = Admin). No subscription check.
4. **Other protected endpoints** (e.g. `/api/trading/*`, `/api/auth/profile`): after `[Authorize]`, `SubscriptionAuthorizationFilter` runs:
   - If role is **Admin** → allow.
   - Else load user from DB: if **!IsActive** or **(SubscriptionEndDate != null && SubscriptionEndDate &lt; UtcNow)** → **403 Forbidden**.
   - Else → allow.
5. **Global trading pause**: when set by admin, `TradingBotService` (StartBot, PlaceOrder, CloseAll) returns a “paused” message for non-admin users; admins are not blocked.

## Admin endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/admin/users | List users (paginated) |
| POST | /api/admin/users/{id}/activate | Activate user |
| POST | /api/admin/users/{id}/disable | Disable user |
| PUT | /api/admin/users/{id}/subscription | Set subscription end date |
| GET | /api/admin/audit-logs | Audit logs (optional adminId, targetUserId, page, pageSize) |
| GET | /api/admin/trading/status | Global trading paused or not |
| POST | /api/admin/trading/pause | Pause trading globally |
| POST | /api/admin/trading/resume | Resume trading globally |
| GET | /api/admin/active-bots | Active sessions and open trades |
| POST | /api/admin/announcements | Placeholder: log announcement |

All require `Authorization: Bearer <token>` and role **Admin**.

## Creating the first admin

1. Run `Scripts/AdminSchema.sql` on your database.
2. Register a normal user (or use an existing one) and note their Id.
3. Run `Scripts/CreateFirstAdmin.sql` after setting the Id: `UPDATE Users SET Role = 1 WHERE Id = <your_user_id>;`
4. Log in with that user; the issued JWT will contain role Admin and that user can call all admin endpoints.

## Example protected controller (user-facing)

Existing `TradingController` is already protected:

- `[Authorize]` → user must be authenticated.
- Global `SubscriptionAuthorizationFilter` → non-admin users must be active and within subscription; otherwise 403.

No change needed on the controller; the filter runs for all actions.
