# Simple Employee CRUD API (.NET Core)

## 📌 Project Overview

This project is a **Simple REST API built with ASP.NET Core** that performs basic **CRUD operations (Create, Read, Update, Delete)** for managing employees.

The API allows users to:

* Create a new employee
* Retrieve employees
* Update employee information
* Delete an employee

It is built using **ASP.NET Core Web API** and **Entity Framework Core**.

---

## 🛠 Technologies Used

* ASP.NET Core Web API
* C#
* Entity Framework Core
* SQL Server / LocalDB
* Swagger (API Testing)

---

## 📂 Project Structure

```
EmployeeCrudApi
│
├── Controllers
│   └── EmployeesController.cs
│
├── Models
│   └── Employee.cs
│
├── Data
│   └── ApplicationDbContext.cs
│
├── Program.cs
└── appsettings.json
```

---

## ⚙️ Features

✔ Create a new employee
✔ Get all employees
✔ Get employee by ID
✔ Update employee information
✔ Delete employee

---

## 🔗 API Endpoints

### Get All Employees

```
GET /api/employees
```

### Get Employee by ID

```
GET /api/employees/{id}
```

### Create Employee

```
POST /api/employees
```

Example Request Body:

```json
{
  "name": "John Doe",
  "email": "john@example.com",
  "salary": 5000
}
```

### Update Employee

```
PUT /api/employees/{id}
```

Example Request Body:

```json
{
  "name": "John Smith",
  "email": "johnsmith@example.com",
  "salary": 6000
}
```

### Delete Employee

```
DELETE /api/employees/{id}
```

---

## ▶️ How to Run the Project

1. Clone the repository

```
git clone https://github.com/your-username/employee-crud-api.git
```

2. Navigate to the project folder

```
cd employee-crud-api
```

3. Restore dependencies

```
dotnet restore
```

4. Run the project

```
dotnet run
```

5. Open Swagger to test the API

```
https://localhost:5001/swagger
```

---

## 🧪 Testing the API

You can test the API using:

* Swagger UI
* Postman
* Thunder Client (VS Code)

---

## 👨‍💻 Author

Engineering Student learning **Backend Development with .NET and APIs**.
