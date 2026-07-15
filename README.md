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
- User signup/login (email + password)
- Role-based access from day one:

| Role | Permissions (MVP) |
|---|---|
| **Admin** | Full access: manage users, warehouses, products, suppliers, customers, purchases, sales, reports |
| **InventoryManager** | Manage products, stock levels, purchases, sales, suppliers, customers, reports (no user management) |
| **WarehouseStaff** | Record stock in/out (purchases/sales) for their assigned warehouse(s); view stock — no edit on products/prices |
| **User** | Read-only access: view stock levels and reports (e.g. for a viewer/auditor/owner-without-edit-rights) |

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

- Fine-grained/custom permissions per user (beyond the 4 fixed roles)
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
 └── id, name, email, password_hash, role (Admin | InventoryManager | WarehouseStaff | User)

Warehouse
 └── id, name, location

UserWarehouse (assigns WarehouseStaff to specific warehouse(s))
 └── user_id, warehouse_id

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

<img width="1000" src="./ERD.jpg" frameborder="0" scrolling="no" allow="fullscreen; clipboard-read; clipboard-write" allowfullscreen></img>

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
- Use **ASP.NET Core Identity** roles: `Admin`, `InventoryManager`, `WarehouseStaff`, `User`
- Seed these four roles on database migration/startup
- Protect controllers/endpoints with `[Authorize(Roles = "Admin,InventoryManager")]` etc.
- For `WarehouseStaff`, add a policy/handler that checks the `UserWarehouse` assignment table so staff can only post stock movements for their assigned warehouse(s)
- Return role in the JWT claims so the frontend can conditionally render UI (e.g. hide "Edit Price" for `WarehouseStaff`/`User`)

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
5. Add finer-grained/custom permissions beyond the 4 fixed roles

---

*Built as a lightweight, no-nonsense inventory tool — get the core stock loop right before adding complexity.*
