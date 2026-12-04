# Authorization

Every endpoint requires an authenticated user unless marked `[AllowAnonymous]` (deny by default).

## Roles

| Role | Belongs to an organizer | Purpose |
|---|---|---|
| `Customer` | No | Buys tickets, sees their own orders and tickets |
| `OrganizerScanner` | Yes | Scans tickets at the entrance of their organizer's events |
| `OrganizerStaff` | Yes | Manages their organizer's events and ticket categories |
| `OrganizerAdmin` | Yes | Staff rights, plus promo codes and organizer settings |
| `PlatformAdmin` | No | Manages organizers across the platform |

## Access matrix

| Action | Customer | Scanner | Staff | Org admin | Platform admin |
|---|:---:|:---:|:---:|:---:|:---:|
| Read published events | ✅ | ✅ | ✅ | ✅ | ✅ |
| Read draft events of **their** organizer | ❌ | ❌ | ✅ | ✅ | ✅ |
| Create, update, delete **their** events | ❌ | ❌ | ✅ | ✅ | ❌ |
| Create, update, delete **their** ticket categories | ❌ | ❌ | ✅ | ✅ | ❌ |
| Manage **their** promo codes | ❌ | ❌ | ❌ | ✅ | ❌ |
| Create, list, delete organizers | ❌ | ❌ | ❌ | ❌ | ✅ |
| Update **their** organizer | ❌ | ❌ | ❌ | ✅ | ✅ |
