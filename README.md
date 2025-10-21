# Car Dealership Management System

A comprehensive car dealership management system built with .NET 9 ASP.NET Core Web API, featuring role-based access control, OTP authentication, and complete CRUD operations for vehicle and customer management.

## Features

### 🔐 Authentication & Security
- **JWT-based authentication** with role-based authorization (Admin/Customer)
- **One-Time Password (OTP) protection** for sensitive operations:
  - User registration
  - User login
  - Vehicle updates (Admin only)
  - Purchase requests (Customer)
- **Password hashing** using BCrypt
- **OTP expiration handling** (5-minute expiry)
- **Automatic cleanup** of expired OTPs

### 👥 User Management
- **User Registration** with OTP verification
- **User Login** with OTP verification
- **Role-based access control** (Admin/Customer)
- **Secure password storage**

### 🚗 Vehicle Management
- **Browse vehicles** with advanced filtering (make, model, year, price, fuel type, etc.)
- **Vehicle details** with comprehensive information
- **Add new vehicles** (Admin only)
- **Update vehicle information** with OTP protection (Admin only)
- **Delete vehicles** (Admin only)
- **Pagination support** for large datasets

### 🛒 Purchase Management
- **Purchase requests** with OTP protection (Customer)
- **View purchase history** (Customer)
- **Process sales** (Admin only)
- **Update purchase status** (Admin only)
- **View all purchases** (Admin only)

### 👨‍💼 Admin Features
- **View all customers**
- **Customer details and purchase history**
- **Process vehicle sales**
- **System statistics dashboard**
- **Manage vehicle inventory**

## Technology Stack

- **.NET 9** - Latest .NET framework
- **ASP.NET Core Web API** - RESTful API framework
- **Entity Framework Core** - ORM for database operations
- **SQL Server LocalDB** - Database (configurable)
- **JWT Bearer Authentication** - Secure token-based auth
- **BCrypt** - Password hashing
- **Swagger/OpenAPI** - API documentation
- **CORS** - Cross-origin resource sharing

## Project Structure

```
Car-management-system/
├── Controllers/           # API Controllers
│   ├── AuthController.cs      # Authentication endpoints
│   ├── VehiclesController.cs  # Vehicle management
│   ├── PurchasesController.cs # Purchase management
│   └── AdminController.cs    # Admin-specific operations
├── Data/                 # Database context
│   └── ApplicationDbContext.cs
├── DTOs/                 # Data Transfer Objects
│   ├── UserDto.cs
│   ├── VehicleDto.cs
│   └── PurchaseDto.cs
├── Models/               # Entity models
│   ├── User.cs
│   ├── Vehicle.cs
│   ├── Purchase.cs
│   └── OtpCode.cs
├── Services/             # Business logic services
│   ├── IOtpService.cs
│   ├── OtpService.cs
│   ├── IJwtService.cs
│   └── JwtService.cs
├── Program.cs           # Application configuration
├── appsettings.json     # Configuration settings
└── CarDealership.csproj # Project file
```

## Prerequisites

- **.NET 9 SDK** - [Download here](https://dotnet.microsoft.com/download/dotnet/9.0)
- **SQL Server LocalDB** (included with Visual Studio) or SQL Server
- **Visual Studio 2022** or **VS Code** with C# extension

## Getting Started

### 1. Clone the Repository
```bash
git clone <repository-url>
cd Car-management-system
```

### 2. Restore Dependencies
```bash
dotnet restore
```

### 3. Update Database Connection (Optional)
Edit `appsettings.json` to use your preferred database:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CarDealershipDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 4. Run the Application
```bash
dotnet run
```

The API will be available at:
- **HTTPS**: `https://localhost:7000`
- **HTTP**: `http://localhost:5000`
- **Swagger UI**: `https://localhost:7000` (root URL)

## API Documentation

### Base URL
```
https://localhost:7000/api
```

### Authentication Flow

#### 1. Register a New User
```http
POST /api/auth/request-registration-otp
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

Then complete registration with OTP:
```http
POST /api/auth/register?otpCode=123456
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!",
  "firstName": "John",
  "lastName": "Doe"
}
```

#### 2. Login
```http
POST /api/auth/request-otp
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Password123!"
}
```

Then complete login with OTP:
```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "otpCode": "123456",
  "action": "Login"
}
```

### Vehicle Endpoints

#### Browse Vehicles (Public)
```http
GET /api/vehicles?make=Toyota&minPrice=20000&maxPrice=50000&page=1&pageSize=10
```

#### Get Vehicle Details (Public)
```http
GET /api/vehicles/{id}
```

#### Add Vehicle (Admin + OTP)
```http
POST /api/vehicles
Authorization: Bearer {token}
Content-Type: application/json

{
  "make": "Toyota",
  "model": "Camry",
  "year": 2023,
  "color": "Silver",
  "price": 28000,
  "mileage": 15000,
  "fuelType": "Gas",
  "transmission": "Automatic",
  "description": "Reliable sedan with excellent fuel economy"
}
```

#### Update Vehicle (Admin + OTP)
First request OTP:
```http
POST /api/vehicles/request-update-otp?vehicleId=1
Authorization: Bearer {token}
```

Then update:
```http
PUT /api/vehicles/{id}?otpCode=123456
Authorization: Bearer {token}
Content-Type: application/json

{
  "price": 30000,
  "description": "Updated description"
}
```

### Purchase Endpoints

#### Request Purchase (Customer + OTP)
First request OTP:
```http
POST /api/purchases/request-purchase-otp
Authorization: Bearer {token}
Content-Type: application/json

{
  "vehicleId": 1,
  "notes": "Interested in this vehicle"
}
```

Then create purchase:
```http
POST /api/purchases?otpCode=123456
Authorization: Bearer {token}
Content-Type: application/json

{
  "vehicleId": 1,
  "notes": "Interested in this vehicle"
}
```

#### View Purchase History (Customer)
```http
GET /api/purchases/my-purchases
Authorization: Bearer {token}
```

### Admin Endpoints

#### View All Customers
```http
GET /api/admin/customers
Authorization: Bearer {token}
```

#### View Customer Details
```http
GET /api/admin/customers/{id}
Authorization: Bearer {token}
```

#### View All Purchases
```http
GET /api/purchases/all
Authorization: Bearer {token}
```

#### Update Purchase Status
```http
PUT /api/purchases/{id}/status
Authorization: Bearer {token}
Content-Type: application/json

{
  "status": "Approved",
  "notes": "Purchase approved by admin"
}
```

#### System Statistics
```http
GET /api/admin/statistics
Authorization: Bearer {token}
```

## Sample Data

The system comes pre-populated with:

### Admin User
- **Email**: `admin@dealership.com`
- **Password**: `Admin123!`
- **Role**: Admin

### Sample Vehicles (10 vehicles)
- Toyota Camry 2023
- Honda Civic 2022
- Tesla Model 3 2023
- BMW X5 2022
- Ford F-150 2023
- Audi A4 2022
- Nissan Altima 2023
- Hyundai Elantra 2022
- Chevrolet Equinox 2023
- Mazda CX-5 2022

## OTP System

### How OTP Works
1. **OTP Generation**: 6-digit numeric code
2. **Expiration**: 5 minutes from generation
3. **Delivery**: Simulated via console output
4. **Usage**: One-time use only
5. **Cleanup**: Automatic cleanup of expired codes

### OTP-Protected Operations
- **User Registration**: `Register` action
- **User Login**: `Login` action
- **Vehicle Updates**: `UpdateVehicle` action (Admin only)
- **Purchase Requests**: `Purchase` action (Customer only)

### OTP Console Output Example
```
=== OTP NOTIFICATION ===
Email: user@example.com
Action: Login
OTP Code: 123456
Expires: 2024-01-15 14:30:00 UTC
========================
```

## Error Handling

The API includes comprehensive error handling:

- **Validation errors** with detailed field information
- **Authentication errors** for invalid tokens
- **Authorization errors** for insufficient permissions
- **Not found errors** for missing resources
- **Business logic errors** with descriptive messages
- **Server errors** with logging for debugging

## Security Features

- **JWT tokens** with configurable expiration
- **Role-based authorization** (Admin/Customer)
- **Password hashing** using BCrypt
- **OTP protection** for sensitive operations
- **Input validation** on all endpoints
- **SQL injection protection** via Entity Framework
- **CORS configuration** for cross-origin requests

## Configuration

### JWT Settings
```json
{
  "JwtSettings": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "CarDealership",
    "Audience": "CarDealershipUsers",
    "ExpiryMinutes": "60"
  }
}
```

### Database Connection
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CarDealershipDb;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

## Testing the API

### Using Swagger UI
1. Navigate to `https://localhost:7000`
2. Use the interactive Swagger interface
3. Click "Authorize" and enter your JWT token
4. Test endpoints directly from the UI

### Using Postman/Insomnia
1. Import the API endpoints
2. Set up authentication headers
3. Test the complete flow

### Sample Test Flow
1. **Register** a new customer
2. **Login** with the customer account
3. **Browse vehicles** with filters
4. **Request purchase** for a vehicle
5. **Login as admin** to process the purchase
6. **Update purchase status** to completed

## Assumptions and Design Decisions

### Assumptions
- **OTP delivery** is simulated via console output (no actual SMS/email integration)
- **Database** uses SQL Server LocalDB by default
- **JWT tokens** expire after 60 minutes
- **OTP codes** expire after 5 minutes
- **Admin user** is pre-created for testing

### Design Decisions
- **Role-based authorization** for clear separation of concerns
- **OTP protection** for sensitive operations only
- **RESTful API design** following standard conventions
- **Entity Framework** for database operations
- **DTOs** for API request/response models
- **Service layer** for business logic separation
- **Comprehensive logging** for debugging and monitoring

## Troubleshooting

### Common Issues

1. **Database Connection Error**
   - Ensure SQL Server LocalDB is installed
   - Check connection string in appsettings.json

2. **JWT Token Issues**
   - Verify token is included in Authorization header
   - Check token expiration
   - Ensure correct Bearer format

3. **OTP Validation Errors**
   - Check console for OTP code
   - Verify OTP hasn't expired (5 minutes)
   - Ensure OTP hasn't been used already

4. **Authorization Errors**
   - Verify user has correct role
   - Check if endpoint requires authentication
   - Ensure JWT token is valid

### Logs
Check the console output for detailed error messages and OTP codes.

## Future Enhancements

- **Real SMS/Email integration** for OTP delivery
- **File upload** for vehicle images
- **Advanced search** with full-text search
- **Email notifications** for purchase status updates
- **Audit logging** for all operations
- **Rate limiting** for API endpoints
- **Caching** for improved performance
- **Unit tests** for comprehensive coverage

## License

This project is created for educational and demonstration purposes.