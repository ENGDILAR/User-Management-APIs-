هذا مشروع بسيط لإدارة المستخدمين في منصة Apostrophe.
المشروع مبني باستخدام ASP.NET Core Web API مع Entity Framework Core، ويستخدم JWT لتسجيل الدخول والصلاحيات.
يوجد نوعان من المستخدمين: Admin و Person، وكل واحد مرتبط بجدول User.

التقنيات المستخدمة

ASP.NET Core Web API

Entity Framework Core (Code First)

SQL Server

JWT Authentication

FluentValidation

Swagger

Postman Collection جاهزة

| Method | Route                          |
| ------ | ------------------------------ |
| DELETE | /api/auth/Delete_Account       | حذف حساب المستخدم الحالي
| POST   | /api/auth/login                | 
| GET    | /api/admin/alladmins           |
| POST   | /api/admin/register            |
| PUT    | /api/admin/update/{id}         |   
| GET    | /api/admin/GetAdminByID/{id}   |
| DELETE | /api/admin/delete/{id}         |
| GET    | /api/person/allpersons         |
| POST   | /api/person/register           |
| GET    | /api/person/GetPersonByID/{id} |
| PUT    | /api/person/update/{id}        |
| DELETE | /api/person/delete/{id}        |


تم تجهيز ملف ApostropheTask.postman_collectionv  جاهز للاختبار.

## Documentation
# POST /api/Auth/Login
Request:
{
  "email": "string",
  "password": "string"
}
Response (200 OK):
{
  "token": "JWT_TOKEN_VALUE"
}
Errors:
- 401 Wrong email or password

# DELETE /api/Auth/Delete_Account
لازمه تسجيل دخول ويأخذ UserID من Token
Response (200 OK):
Account deleted successfully
Errors:
- 401 Token missing

# POST /api/Admin/Register
Request {
  "address": "Syria",
  "email": "dl@gmail.com",
  "firstName": "Dilar",
  "lastName": "Almaao",
  "password": "A12345678",
  "passwordConfirmation": "A12345678",
  "phone": "099999999"
}
Response(200 OK)
{
  "adminId": 1,
  "userId": 4,
  "firstName": "Dilar",
  "lastName": "Almaao",
  "email": "dl@gmail.com",
  "address": "Syria",
  "phone": "099999999"
}
Errors:
- 400 Bad Request
- 409 Conflict (Email already exists)
# PATCH /api/Admin/UpdateAdmin/{id}
Request:
{
  "firstName": "NewName",
  "lastName": "NewLast",
  "address": "NewAddress",
  "phone": "099999999",
  "email": "new@gmail.com",
  "password": "A12345678",
  "passwordConfirmation": "A12345678"
}
Response (200 OK):
{
  "adminId": 3,
  "userId": 2,
  "firstName": "NewName",
  "lastName": "NewLast",
  "email": "new@gmail.com",
  "address": "NewAddress",
  "phone": "099999999"
}
Errors:
- 400 Bad Request
- 404 Not Found
- 409 Conflict
# DELETE /api/Admin/DeleteAdmin/{id}
Response (200 OK):
Admin deleted successfully
Errors:
- 400 Bad Request
- 404 Not Found
- 409 Conflict

# GET /api/Admin/GetAdminByID/{id}
Response (200 OK):
{
  "adminId": 5,
  "userId": 1,
  "firstName": "Dilar",
  "lastName": "Almaao",
  "email": "dl@gmail.com",
  "address": "Syria",
  "phone": "099999999"
}
Errors:
- 400 Bad Request
- 404 Not Found

# GET /api/Admin/AllAdmins
Response (200 OK):
[
  {
    "adminId": 12,
    "userId": 20,
    "firstName": "Suliman",
    "lastName": "Alkhaled",
    "email": "X@gmail.com",
    "address": "Damascus",
    "phone": "09243434"
  }
]
Errors:
- 404 Not Found

# POST /api/Person/Register
Request:
{
  "email": "XX@gmail.com",
  "firstName": "Mohamed",
  "lastName": "Almaao",
  "password": "A12345678",
  "passwordConfirmation": "A12345678",
  "address": "Syria"
}
Response (200 OK):
{
  "id": 10,
  "userId": 1,
  "email": "XX@gmail.com",
  "firstName": "Mohamed",
  "lastName": "Almaao",
  "address": "Syria"
}
Errors:
- 400 Bad Request
- 409 Conflict

# PATCH /api/Person/UpdatePerson/{id}
Request:
{
  "firstName": "Yasser",
  "lastName": "Kanan",
  "address": "Homs",
  "password": "A2345123",
  "passwordConfirmation": "A2345123",
  "email": "Yase@gmail.com"
}
Response (200 OK):
{
  "id": 1,
  "userId": 2,
  "email": "Yase@gmail.com",
  "firstName": "Yasser",
  "lastName": "Kanan",
 "address": "Homs",
}
Errors:
- 400 Bad Request
- 404 Not Found
- 409 Conflict

# DELETE /api/Person/DeletePerson/{id}
Response (200 OK):
Person deleted successfully
Errors:
- 400 Bad Request
- 404 Not Found
- 409 Conflict

# GET /api/Person/GetPersonByID/{id}
Response (200 OK):
{
  "id": 12,
  "userId": 19,
  "email": "Person@example.com",
  "firstName": "Suliman",
  "lastName": "Ahmad",
  "address": "Germany"
}
Errors:
- 400 Bad Request
- 404 Not Found
# GET /api/Person/AllPeople
Response:
[
  {
    "id": 12,
    "userId": 25,
    "email": "string",
    "firstName": "string",
    "lastName": "string",
    "address": "string"
  }
]
Errors:
- 404 Not Found