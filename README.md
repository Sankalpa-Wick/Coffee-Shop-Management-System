# Coffee Shop Management System

Desktop-based VB.NET Windows Forms application with WAMP MySQL database.

## Modules included
- Login with Manager/Cashier roles
- Menu Management: add, edit, deactivate menu items
- Order & Billing: cart, tax, discount, payment method, receipt generation
- Inventory Management: stock quantity, unit, reorder level, low-stock status
- Reports: daily/weekly/monthly sales, low stock alerts, top selling items
- Staff Management: create users, reset passwords, activate/deactivate staff

## WAMP database settings used
- Server: `localhost`
- Port: `3306`
- Database: `coffee_shop_db`
- User: `root`
- Password: `1234QW`

These values are in `CoffeeShopManagementSystem/Db.vb`.

## How to run in Visual Studio
1. Install/start WAMP and make sure the MySQL service is running.
2. Set the WAMP MySQL `root` password to `1234QW` if it is not already set.
3. Open phpMyAdmin or MySQL console and import:
   `database/coffee_shop_db.sql`
4. Open `CoffeeShopManagementSystem.sln` in Visual Studio 2019 or 2022.
5. Let Visual Studio restore NuGet packages. The project uses `MySql.Data` NuGet package version 6.9.12 and targets .NET Framework 4.7.2 for VS2019 compatibility.
6. Press **F5** to run.

## Default login
- Username: `admin`
- Password: `admin123`

## Notes
- The app can also create missing database tables automatically on startup if WAMP is running.
- Inventory quantity is automatically reduced only when an inventory item name exactly matches the sold menu item name.
- If your WAMP MySQL port is not 3306, edit `Port` in `Db.vb`.
