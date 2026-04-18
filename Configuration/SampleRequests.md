# Student API — Sample Requests & Responses

---

## 1. Login  `POST /api/auth/login`

### Request
```json
POST /api/auth/login
Content-Type: application/json

{
  "username": "admin",
  "password": "Admin@123"
}
```

### Response `200 OK`
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJhZG1pbi...",
  "username": "admin",
  "role": "Admin",
  "expiresAt": "2025-01-15T11:00:00Z"
}
```

### Response `401 Unauthorized`
```json
{
  "message": "Invalid username or password."
}
```

---

## 2. Get All Students (Paginated)  `GET /api/student`

### Request
```
GET /api/student?page=1&pageSize=10
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Response `200 OK`
```json
{
  "data": [
    {
      "id": 1,
      "name": "Alice Johnson",
      "email": "alice.johnson@example.com",
      "age": 22,
      "course": "Computer Science",
      "createdDate": "2025-01-10T08:30:00Z"
    },
    {
      "id": 2,
      "name": "Bob Smith",
      "email": "bob.smith@example.com",
      "age": 24,
      "course": "Mathematics",
      "createdDate": "2025-01-10T09:00:00Z"
    }
  ],
  "totalCount": 5,
  "page": 1,
  "pageSize": 10,
  "totalPages": 1
}
```

---

## 3. Get Student by ID  `GET /api/student/{id}`

### Request
```
GET /api/student/1
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Response `200 OK`
```json
{
  "id": 1,
  "name": "Alice Johnson",
  "email": "alice.johnson@example.com",
  "age": 22,
  "course": "Computer Science",
  "createdDate": "2025-01-10T08:30:00Z"
}
```

### Response `404 Not Found`
```json
{
  "message": "Student with ID 99 was not found."
}
```

---

## 4. Create Student  `POST /api/student`

### Request
```json
POST /api/student
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "name": "Frank Miller",
  "email": "frank.miller@example.com",
  "age": 25,
  "course": "Data Science"
}
```

### Response `201 Created`
```json
{
  "id": 6,
  "name": "Frank Miller",
  "email": "frank.miller@example.com",
  "age": 25,
  "course": "Data Science",
  "createdDate": "2025-01-15T10:00:00Z"
}
```

### Response `400 Bad Request` (validation failure)
```json
{
  "errors": {
    "Email": ["Invalid email format."],
    "Age":   ["Age must be between 1 and 120."]
  }
}
```

### Response `400 Bad Request` (duplicate email)
```json
{
  "statusCode": 400,
  "message": "Email 'frank.miller@example.com' is already in use.",
  "timestamp": "2025-01-15T10:00:00Z"
}
```

---

## 5. Update Student  `PUT /api/student/{id}`

### Request
```json
PUT /api/student/6
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
Content-Type: application/json

{
  "name": "Frank A. Miller",
  "email": "frank.miller@example.com",
  "age": 26,
  "course": "Machine Learning"
}
```

### Response `200 OK`
```json
{
  "id": 6,
  "name": "Frank A. Miller",
  "email": "frank.miller@example.com",
  "age": 26,
  "course": "Machine Learning",
  "createdDate": "2025-01-15T10:00:00Z"
}
```

---

## 6. Delete Student  `DELETE /api/student/{id}`

### Request
```
DELETE /api/student/6
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Response `204 No Content` *(empty body)*

### Response `404 Not Found`
```json
{
  "message": "Student with ID 6 was not found."
}
```

---

## 7. Search by Course  `GET /api/student/search`

### Request
```
GET /api/student/search?course=Computer
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### Response `200 OK`
```json
[
  {
    "id": 1,
    "name": "Alice Johnson",
    "email": "alice.johnson@example.com",
    "age": 22,
    "course": "Computer Science",
    "createdDate": "2025-01-10T08:30:00Z"
  },
  {
    "id": 4,
    "name": "David Brown",
    "email": "david.brown@example.com",
    "age": 23,
    "course": "Computer Science",
    "createdDate": "2025-01-10T09:30:00Z"
  }
]
```

---

## 8. Global Error Response (500)

```json
{
  "statusCode": 500,
  "message": "An unexpected error occurred. Please try again later.",
  "timestamp": "2025-01-15T10:05:00Z"
}
```

---

## Quick Start with `curl`

```bash
# 1. Login and capture token
TOKEN=$(curl -s -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"Admin@123"}' \
  | jq -r '.token')

# 2. Get all students
curl -s https://localhost:5001/api/student \
  -H "Authorization: Bearer $TOKEN" | jq

# 3. Create a student
curl -s -X POST https://localhost:5001/api/student \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"name":"Grace Lee","email":"grace.lee@example.com","age":21,"course":"Biology"}' | jq
```
