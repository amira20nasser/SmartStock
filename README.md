# Stock Smart 📦

**Stock Smart** is an inventory and warehouse management system that helps businesses track products across multiple warehouses — knowing what's in stock, who bought what, who supplied what, and when to restock.

---

## 🎯 Problem

Small and medium businesses managing inventory across one or more warehouses often rely on spreadsheets or memory to track:
- What products they have and where
- Who they bought stock from (suppliers/purchases)
- Who they sold stock to (customers/sales)
- When stock is running low

This leads to stockouts, overstocking, lost sales history, and no single source of truth.

## 💡 Solution

Stock Smart centralizes product, warehouse, purchase, and sales data in one simple system — giving real-time visibility into stock levels and transaction history.

---

## ✅ MVP Scope (v1.0)

The MVP focuses on the core loop: **add products → stock them in warehouses → record purchases and sales → see current stock**.

### 1. Authentication & Roles

**Roles**

| Role | Permissions (MVP) |
|---|---|
| **Admin** | Full access: manage users, warehouses, products, suppliers, customers, purchases, sales, reports. Approves public registrations and assigns roles. |
| **WarehouseManager** | Manage products, stock levels, purchases, sales, suppliers, customers, reports. Can create and manage **WarehouseStaff** accounts directly. Manages exactly **one warehouse** (1:1). |
| **WarehouseStaff** | Record stock in/out (purchases/sales) for their assigned warehouse(s); view stock — no edit on products/prices. |
| **User** | Read-only access: view stock levels and reports. |

**Registration & role assignment**

Two ways an account can come into existence:

1. **Public self-registration** — anyone can sign up (name, email, password). The account is created with status `Pending` and no functional role yet. It cannot log in to do anything until approved.
2. **WarehouseManager-created WarehouseStaff** — a WarehouseManager can create a WarehouseStaff account directly (name, email, temp password/invite link, assigned warehouse(s)). This account is **active immediately** — no approval step needed, since WarehouseManager is trusted to manage its own staff.

**Admin approval flow (for public registrations)**
- Admin sees a list of pending registrations
- Admin approves and assigns the real role (`WarehouseManager`, `WarehouseStaff`, or `User`) — or rejects it
- Only **Admin** can grant the `WarehouseManager` role — this is not something a WarehouseManager can grant to someone else, and it's not selectable by the person registering
- Only on approval does the account become active and able to log in
- The role is **never** set by the registering user or taken from client input — it is only ever written server-side by Admin (or by WarehouseManager, scoped strictly to creating WarehouseStaff)

**First Admin account — "Require Setup"**
- The system always checks: *does at least one user exist?*
- **If zero users exist** → the app is in `RequireSetup = true` state. Every request (except the setup endpoint itself) is blocked/redirected, and the frontend shows a one-time **setup wizard** to create the first Admin account.
- **Once the first Admin is created** → `RequireSetup` flips to `false` permanently. The setup wizard and its endpoint become inaccessible (403/404) for the lifetime of the deployment — it cannot be re-triggered later, even if that Admin is later deleted.
- This check runs once per app load (e.g. `GET /api/setup/status → { requireSetup: true|false }`), and the frontend routes to the wizard instead of the login page whenever `requireSetup` is `true`.

**One warehouse, one manager**
- Each warehouse has **exactly one** WarehouseManager, and each WarehouseManager manages **exactly one** warehouse — a strict 1:1 relationship
- Enforced at the data level: `Warehouse.manager_id` is a unique foreign key to `User` (a manager can't be assigned to a second warehouse, and a warehouse can't have a second manager)
- Reassigning a manager to a different warehouse means clearing the old link first, not adding a second one

**Permissions (module-based, per-user overrides)**
- On top of the base role, Admin (or a scoped WarehouseManager) can grant a specific **user** full access to a whole module they wouldn't normally have — e.g. give one WarehouseStaff member full access to the Reports module, without changing every WarehouseStaff account
- Modules: `Products`, `Suppliers`, `Customers`, `Purchases`, `Sales`, `Reports`, `Warehouses`, `Users`
- **Who can grant what:**
  - **Admin** can grant/revoke any module permission, for any user, any role
  - **WarehouseManager** can grant/revoke module permissions **only for WarehouseStaff in their own warehouse** — not for other managers, not for staff in other warehouses, not for themselves
- Permissions are **additive** in MVP — they extend what a user can do beyond their role's defaults; they don't take away what the role already grants (removing/restricting a role's own default access is a future enhancement, not MVP)

### 2. Product Management
- Create / edit / delete products
- Fields: name, SKU, category, unit price, cost price, unit of measure
- View list of all products with search/filter

### 3. Warehouse Management
- Create / edit / delete warehouses (name, location)
- View stock per warehouse

### 4. Inventory / Stock Tracking
- Current stock quantity per product per warehouse
- Auto-updates when purchases (stock in) or sales (stock out) are recorded
- Low-stock threshold + alert flag on dashboard

### 5. Purchases (Stock In)
- Record a purchase: supplier name, product(s), quantity, cost, warehouse, date
- Increases stock automatically

### 6. Sales (Stock Out)
- Record a sale: customer name, product(s), quantity, price, warehouse, date
- Decreases stock automatically
- Blocks/warns if quantity exceeds available stock

### 7. Suppliers & Customers (basic)
- Simple contact list (name, phone, email)
- Linked to purchase/sale records

### 8. Dashboard
- Total products, total stock value, low-stock alerts
- Recent purchases and sales
- Simple stock-by-warehouse view

### 9. Basic Reports
- Stock levels report (exportable as CSV)
- Sales history report
- Purchase history report

---

## 🚫 Out of Scope for MVP (Future Roadmap)

- Custom/dynamic role creation (only the 4 fixed roles exist; permissions module is additive, not a full custom-role builder)
- Barcode/QR scanning
- Stock transfer between warehouses
- Purchase orders / invoicing / payments
- Multi-currency support
- Notifications (email/SMS) for low stock
- Mobile app
- Analytics & forecasting (demand prediction)
- Integrations (accounting software, e-commerce platforms)

---

## 🗄️ Core Data Model

```
User
 └── id, name, email, password_hash, role (Admin | WarehouseManager | WarehouseStaff | User), account_status (Pending | Active | Rejected)

Warehouse
 └── id, name, location, manager_id (unique FK → User, 1:1)

UserWarehouse (assigns WarehouseStaff to specific warehouse(s))
 └── user_id, warehouse_id

UserPermission (per-user module override, on top of role defaults)
 └── id, user_id, module (Products | Suppliers | Customers | Purchases | Sales | Reports | Warehouses | Users), granted_by_user_id, created_at

Product
 └── id, name, sku, category, unit_price, cost_price, unit

Stock
 └── id, product_id, warehouse_id, quantity

Supplier
 └── id, name, phone, email

Customer
 └── id, name, phone, email

Purchase
 └── id, supplier_id, warehouse_id, date, total_cost
 └── PurchaseItem: product_id, quantity, cost_price

Sale
 └── id, customer_id, warehouse_id, date, total_amount
 └── SaleItem: product_id, quantity, sale_price
```

---
## ERD

<img src="./ERD.jpg">

## 🛠️ Tech Stack

| Layer | Choice |
|---|---|
| Backend | **.NET 8 (ASP.NET Core Web API)** |
| ORM | Entity Framework Core |
| Database | SQL Server (or PostgreSQL via Npgsql if preferred) |
| Auth | ASP.NET Core Identity + JWT bearer tokens, with `[Authorize(Roles = "...")]` per endpoint |
| Frontend | React (Next.js) or Blazor (if staying fully in the .NET ecosystem) |
| Hosting | Azure App Service / IIS, or Docker container on any host |

### Role implementation notes (.NET)
- Use **ASP.NET Core Identity** roles: `Admin`, `WarehouseManager`, `WarehouseStaff`, `User`
- Add an `AccountStatus` field on the user (`Pending`, `Active`, `Rejected`) — public registration always starts as `Pending` with no role assigned
- `POST /api/auth/register` (public, `[AllowAnonymous]`) creates a `Pending` user with no role — ignores any role field sent by the client
- `POST /api/admin/users/{id}/approve` (`[Authorize(Roles = "Admin")]`) sets status to `Active` and assigns the chosen role
- `POST /api/warehouse-manager/staff` (`[Authorize(Roles = "WarehouseManager")]`) creates a `WarehouseStaff` user directly with status `Active` — this endpoint is hardcoded to only ever assign the `WarehouseStaff` role, regardless of what's passed in
- Protect other controllers/endpoints with `[Authorize(Roles = "Admin,WarehouseManager")]` etc. as needed
- For `WarehouseStaff`, add a policy/handler that checks the `UserWarehouse` assignment table so staff can only post stock movements for their assigned warehouse(s)
- **Setup wizard guard (`RequireSetup`)**:
  - `GET /api/setup/status` (`[AllowAnonymous]`) → returns `{ requireSetup: UserManager.Users.Count() == 0 }`
  - `POST /api/setup/admin` (`[AllowAnonymous]`, but only functional while `requireSetup` is true) creates the first Admin; reject with 403/404 the moment any user exists in the DB
  - Consider a middleware that checks this on every request and short-circuits non-setup routes with a redirect/403 while `requireSetup` is true, so the app can't be used at all until the first Admin exists
  - Frontend: on app load, call `/api/setup/status` first — if `requireSetup` is true, route to the setup wizard instead of the login page
- Return role in the JWT claims so the frontend can conditionally render UI (e.g. hide "Edit Price" for `WarehouseStaff`/`User`)
- **1:1 manager constraint**: put a unique index on `Warehouse.ManagerId` in EF Core (`.HasIndex(w => w.ManagerId).IsUnique()`) so the database itself rejects assigning a second warehouse to the same manager
- **Permissions endpoints**:
  - `POST /api/admin/users/{id}/permissions` (`[Authorize(Roles = "Admin")]`) — grant/revoke any module for any user
  - `POST /api/warehouse-manager/staff/{id}/permissions` (`[Authorize(Roles = "WarehouseManager")]`) — grant/revoke a module for a WarehouseStaff account, but only after verifying that staff member's `UserWarehouse` entry matches the calling manager's own `Warehouse.ManagerId` — otherwise 403
  - Store grants in `UserPermission`; at authorization time, combine role-based defaults with any matching `UserPermission` rows for that user (union, since permissions are additive in MVP)

---

## 📈 Success Metrics for MVP

- User can add a product and see it reflected in stock within 1 warehouse
- User can record a purchase and see stock increase
- User can record a sale and see stock decrease (with low-stock block)
- Dashboard accurately reflects current totals in real time

---

## 🚀 Next Steps After MVP

1. Add multi-warehouse stock transfers
2. Add barcode scanning for faster stock-in/out
3. Add automated low-stock notifications (email/SMS)
4. Add basic analytics (best-sellers, slow-moving stock)
5. Allow permissions to also *restrict* a role's default access, not just add to it
6. Custom/dynamic role builder beyond the 4 fixed roles
7. Warehouse can serve Inventories

---

*Built as a lightweight, no-nonsense inventory tool — get the core stock loop right before adding complexity.*
