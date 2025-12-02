# Apostrophe User Management API
مشروع إدارة المستخدمين لمنصة **Apostrophe**
 باستخدام **ASP.NET Core Web API**، **Entity Framework Core**، و**JWT Authentication**.  
يدعم إدارة نوعين من المستخدمين: **Admin** و**Person**، حيث يرتبط كل مستخدم بـ **User واحد فقط**.

- ASP.NET Core Web API
- Entity Framework Core (Code First)
- SQL Server
- JWT Authentication
- FluentValidation + DTOs
- Transactions لضمان تنفيذ العمليات (Add, Update, Delete)
- Swagger/OpenAPI للتوثيق
---
## هيكل المشروع
/Controllers -> التحكم في Endpoints
/Data -> DbContext و Migrations
/DTOs -> Data Transfer Objects لكل نوع مستخدم
/Entities/Models -> الكيانات (User, Admin, Person)
/Services -> خدمات المشروع مثل TokenService
/Validators -> FluentValidation Validators
/Postman -> ملف Postman Collection
Program.cs -> إعدادات التطبيق و DI
appsettings.json -> إعدادات قاعدة البيانات و JWT

#### إعداد المشروع وتشغيله محليًا

1. استنسخ المستودع:

```bash
git clone https://github.com/YourUsername/ApostropheUserManagementAPI.git
cd ApostropheUserManagementAPI

انسخ ملف Appsettings.example.json الى appsetting.jason وعدل القيم 

"ConnectionStrings": {
    "CS": "Server=YOUR_SERVER;Database=ApostropheDB;User id=sa;Password=YOUR_PASSWORD;TrustServerCertificate=True"},
"Jwt": {
    "Issuer": "https://localhost",
    "Audience": "https://localhost:4000/webportel",
    "LifetimeInMinutes": 30,
    "SigningKey": "YOUR_SECRET_KEY"}

استعادة الحزم
1- dotnet restore
تحديث قاعدة البيانات
2-dotnet ef database update
تنفيذ
3-dotnet run


| Method | Route                                               | Description         |
| ------ | ----------------------------------------------------|------------------- |
| DELETE | https://localhost:7143/api/auth/Delete_Account      |حذف حساب المستخدم الذي سجل دخول حاليا | يحتاج لتسجل الدخول
| POST   | https://localhost:7143/api/auth/login               | تسجيل الدخول والحصول على JWT        |
| GET    | https://localhost:7143/api/admin/alladmins          | عرض كل الإدمن (Admin)               |
| POST   | https://localhost:7143/api/admin/Register           | انشاء Admin جديد                    |
| PUT    |https://localhost:7143/api/admin/update/{id}         | تعديل بيانات Admin                  |
| GET    |https://localhost:7143/api/admin/GetAdminByID/{id}   | جلب بيانات Admin                  |
| DELETE | https://localhost:7143/api/admin/delete/{id}        | حذف Admin                           |
| GET    | https://localhost:7143/api/person/allpersons        | عرض كل الأشخاص (Person)             |
| POST   | https://localhost:7143/api/person/Register          | انشاء Person جديد                   |
| GET    |https://localhost:7143/api/person/GetPersonByID/{id} | جلب بيانات person                  |
| PUT    | https://localhost:7143/api/person/update/{id}       | تعديل بيانات Person                 |
| DELETE | https://localhost:7143/api/person/delete/{id}       | حذف Person                          |

تم تجهيز ملف ApostropheTask.postman_collectionv2.1 للاختبار الجاهز.
افتح Postman → Import → File

اختر /Postman/PostmanCollection_v2.1.json


# Validators

تم استخدام FluentValidation للتحقق من صحة البيانات:

جميع الحقول مطلوبة

البريد الإلكتروني بصيغة صحيحة

كلمة المرور يجب أن تحتوي على 8 أحرف على الأقل، رقم وحرف كبير

PasswordConfirmation يجب أن تتطابق مع كلمة المرور

Phone يحتوي على أرقام فقط

FirstName و LastName ≥ 3 أحرف
