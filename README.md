# 🏨 B2B Hotel Booking System (.NET 8)

A scalable **B2B Hotel Booking API** built using **.NET 8 Web API**, integrated with the **HotelBeds API** for real-time hotel search and booking.

This system allows travel agents to:

- Register & Login (JWT Authentication)
- Search Hotels (with pagination)
- Book Hotels using rateKey
- Store booking records in database
- Maintain audit logs

---

# 🚀 Tech Stack

- .NET 8 Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- HttpClient (HotelBeds Integration)
- Clean Service-Based Architecture

---

# 📁 Project Structure

```
Controllers/
Services/
DTOs/
Models/
Middleware/
Helpers/
Program.cs
appsettings.json
```

---

# ⚙️ Setup Instructions (Step-by-Step)

## 1️⃣ Clone Repository

```bash
git clone <your-repository-url>
cd B2B_Hotel_Booking
```

---

## 2️⃣ Configure Database

Update **appsettings.json**

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=B2B_HotelBooking_DB;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

---

## 3️⃣ Configure JWT Settings

```json
"JwtSettings": {
  "Secret": "THIS_IS_MY_SUPER_SECRET_KEY_123456789",
  "Issuer": "HotelBookingAPI",
  "Audience": "HotelBookingUsers"
}
```

---

## 4️⃣ Configure HotelBeds API

```json
"HotelBeds": {
  "ApiKey": "YOUR_API_KEY",
  "Secret": "YOUR_SECRET",
  "BaseUrl": "https://api.test.hotelbeds.com"
}
```

---

## 5️⃣ Run Database Migration (If Using EF Core)

```bash
dotnet ef database update
```

OR manually create database using schema below.

---

## 6️⃣ Run Project

```bash
dotnet run
```

Swagger UI will open at:

```
https://localhost:xxxx/swagger
```

---

# 🔐 Authentication Flow

### Register Agent

```
POST /api/auth/register
```

### Login

```
POST /api/auth/login
```

Copy the JWT token from response.

Click **Authorize** in Swagger and enter:

```
Bearer YOUR_TOKEN_HERE
```

---

# 🔎 Hotel Search API

```
GET /api/hotels/search
```

### Query Parameters:

- City
- CheckIn
- CheckOut
- Guests
- PageNumber

### Features:

- Dynamic city search
- 10 hotels per page (pagination)
- JWT Protected
- Real HotelBeds integration

---

# 🏨 Hotel Booking API

```
POST /api/hotels/book
```

### Sample Request Body

```json
{
  "hotelId": "150878",
  "hotelName": "Svenska Design Hotel",
  "city": "Mumbai",
  "rateKey": "RATE_KEY_FROM_SEARCH",
  "checkIn": "2026-02-20",
  "checkOut": "2026-02-23",
  "guests": 3,
  "totalPrice": 456.15
}
```

### Booking Flow

1. Insert booking as **Pending**
2. Call HotelBeds Booking API
3. Update booking status (Confirmed / Failed)
4. Store raw API response
5. Insert audit log

---

# 🗄️ Database Schema

## Agents Table

```sql
CREATE TABLE Agents (
    AgentID INT PRIMARY KEY IDENTITY,
    CompanyName NVARCHAR(100),
    ContactPerson NVARCHAR(100),
    Email NVARCHAR(100),
    Phone NVARCHAR(20),
    PasswordHash NVARCHAR(MAX),
    ApiKey NVARCHAR(100),
    Role NVARCHAR(50),
    RegisteredOn DATETIME
);
```

---

## HotelBookings Table

```sql
CREATE TABLE HotelBookings (
    BookingID INT PRIMARY KEY IDENTITY,
    AgentID INT,
    HotelID NVARCHAR(50),
    HotelName NVARCHAR(200),
    City NVARCHAR(100),
    CheckIn DATETIME,
    CheckOut DATETIME,
    Guests INT,
    TotalPrice DECIMAL(18,2),
    BookingStatus NVARCHAR(50),
    APIResponse NVARCHAR(MAX),
    CreatedOn DATETIME
);
```

---

## AuditLogs Table

```sql
CREATE TABLE AuditLogs (
    LogID INT PRIMARY KEY IDENTITY,
    AgentID INT,
    Action NVARCHAR(100),
    Status NVARCHAR(50),
    Message NVARCHAR(500),
    CreatedOn DATETIME
);
```

---

# 🔄 Booking Status Flow

```
Pending → Confirmed (if API success)
Pending → Failed (if API error)
```

---

# 📌 Important Notes

- HotelBeds test environment may return limited results.
- Booking may fail in sandbox mode (normal behavior).
- All external API responses are stored in database.
- System uses secure JWT-based authentication.

---

# 👨‍💻 Developed By

**Prathamesh Magar**  
Backend Developer (.NET)

---

# ✅ Project Highlights

✔ Secure JWT Authentication  
✔ Real HotelBeds API Integration  
✔ Pagination (10 Hotels Per Page)  
✔ Clean Architecture  
✔ Proper Error Handling  
✔ Audit Logging  
✔ Production-Ready HttpClient Configuration  

---
