# 🏨 Hotel Management System

Hệ thống quản lý khách sạn được xây dựng bằng ASP.NET Core MVC theo kiến trúc nhiều lớp (Layered Architecture), hỗ trợ quản lý phòng, đặt phòng, khách hàng, nhân viên, hóa đơn, thanh toán VNPay và đăng nhập bằng Google/Facebook.

## 📌 Giới thiệu

Hotel Management System là một ứng dụng web hỗ trợ số hóa quy trình vận hành khách sạn:

* Quản lý phòng và trạng thái phòng
* Đặt phòng trực tuyến
* Check-in / Check-out
* Quản lý khách hàng
* Quản lý nhân viên
* Quản lý dịch vụ đi kèm
* Quản lý hóa đơn và thanh toán
* Thanh toán VNPay
* Đăng nhập Google OAuth2
* Audit Log theo dõi hoạt động hệ thống

---

## 🚀 Công nghệ sử dụng

### Backend

* ASP.NET Core MVC
* Entity Framework Core
* SQL Server
* Repository Pattern
* Unit Of Work Pattern

### Authentication

* ASP.NET Identity
* Google OAuth2
* Facebook Login

### Payment

* VNPay Sandbox

### Frontend

* Razor View
* Bootstrap 5
* JavaScript
* jQuery

---

## 🏗️ Kiến trúc hệ thống

```text
Presentation Layer
      │
      ▼
Service Layer
      │
      ▼
Repository Layer
      │
      ▼
SQL Server Database
```

### Solution Structure

```text
Application/
│
├── Interfaces
├── Services

Domain/
│
├── Entities
├── DTOs

Infrastructure/
│
├── Repositories
├── Services
├── Data

WebMVC/
│
├── Areas
├── Controllers
├── Views
├── Middleware
```

---

## ✨ Chức năng chính

### Khách hàng

* Đăng ký tài khoản
* Đăng nhập hệ thống
* Đăng nhập Google
* Đăng nhập Facebook
* Quản lý hồ sơ cá nhân
* Đặt phòng
* Thanh toán VNPay
* Xem lịch sử đặt phòng

### Nhân viên

* Quản lý khách hàng
* Quản lý đặt phòng
* Check-in
* Check-out
* Quản lý hóa đơn

### Quản trị viên

* Dashboard thống kê
* Quản lý người dùng
* Quản lý phòng
* Quản lý dịch vụ
* Quản lý hóa đơn
* Quản lý banner
* Audit Log

---

## 📊 Database

Các thực thể chính:

* User
* Customer
* Staff
* Room
* Booking
* BookingService
* Invoice
* Payment
* Banner
* AuditLog

---

## ⚙️ Cài đặt

### Clone source

```bash
git clone https://github.com/ThienAn242005/HotelManagementSystem.git
```

### Database

Cập nhật Connection String trong:

```text
appsettings.Development.json
```

### Migration

```bash
Update-Database
```

### Run Project

```bash
dotnet run
```

---

## 🔐 Environment Variables

Không commit các thông tin:

* Google Client Secret
* Facebook Secret
* SMTP Password
* VNPay Hash Secret

Các giá trị này cần lưu trong:

```text
appsettings.Development.json
```

hoặc User Secrets.

---

## 👨‍💻 Tác giả

Lê Võ Thiên Ân

GitHub:
https://github.com/ThienAn242005
