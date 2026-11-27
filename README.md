# Car Dealership Manager

A Windows desktop application for running a used-car dealership: vehicle inventory, sales and invoicing, income/expense tracking, customer records and staff accounts with role-based access. Built with **C# / WinForms**, **Entity Framework 6 (code-first)** and **SQL Server**. The interface is in Turkish.

<!-- Screenshot: add docs/dashboard.png and uncomment
<p align="center"><img src="docs/dashboard.png" width="80%" alt="Dashboard"></p>
-->

## Features

| Area | What it does |
|---|---|
| **Inventory** | Add and remove vehicles with make, model, year, colour, mileage, engine, fuel, transmission, chassis number and damage history. Search stock by make, model, colour or year. |
| **Sales** | Sell a vehicle from stock to a customer. VAT and the total are calculated automatically, and the car is removed from inventory. Sales reports can be filtered by customer or record. |
| **Finance** | Record income and expenses and review the money flow. |
| **Customers & statistics** | Customer list with search, plus a full audit log of every action users take. |
| **Users & permissions** | Login screen and two roles, *Yönetici* (manager) and *Çalışan* (employee). Only managers can open the finance and user-management sections, change passwords and roles, or delete users. |

## Tech stack

- .NET Framework 4.7.2, Windows Forms
- Entity Framework 6.5 (code-first; the database is created on first run)
- SQL Server LocalDB by default, or any SQL Server instance

## Getting started

1. Open `oto_galeri.sln` in **Visual Studio 2022**. NuGet packages are restored automatically on the first build.
2. The connection string in `App.config` (`baglantim`) points to `(localdb)\MSSQLLocalDB`, which is installed with Visual Studio. To use another server, change it there.
3. Run the app (F5). On the first run the database is created and the registration screen opens. Create a **Yönetici** account, close the window, and log in.

## Project structure

```
Entity/       EF6 entities and DbContext (cars, customers, sales, income/expense, users, audit log)
car/          inventory: add/remove, search, list
sell/         sale and invoice, sales reports
finance/      income/expense entry and overview
Statistics/   customers and audit log
user/         login, registration, users & permissions
anasayfa.cs   main dashboard
```
