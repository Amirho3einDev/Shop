موارد پیاده سازی شده

Auth API
 -Login

Order API
 -GetById
 -Create
 -Search
 -ChangeStatus
 -BulkInsert
 -Remove


 تکنولوژی های مورد استفاده
 .Net 10
 Sql Server
 EF Core
 Serlog - Sql Server Sync
 Swagger
 JWT Bearer
 MediatR

 توضیحات و تصمیمات فنی

 استفاده از lock برای کنترل موجودی محصول
 البته بهتر است از لاک سمت دیتابیس و لاک در Redis برای مدیریت برنامه در حالت چند نسخه استفاده شود که به دلیل محدودیت زمانی این کار اجام نشد

 استفاده از Serilog Sql Server Sync  برای مدیریت لاگ ها البته در محیط پروداکشن بسته به نوع پروژه و حجم لاگ ها می توان از Elastic , Kibana استفاده کرد

 بحذف اطلاعات به صورت فیزیکی انجام می شود ولی بهتر است از Soft Delete استفاده بشود

 موارد پیاده سازی نشده
 Unit Test
 Docker File

 نحوه استفاده از برنامه
 attach کردن دیتابیس موجود
 تنظیم کردن Connection String 
 مراجعه به صفحه /swagger/index.html برای مشاهده لیست API ها
 اسفتاده از متد Login با مشخصات زیر و دریافت توکن
 User1: username:admin pass:1234
 User1: username:CustomerUser pass:4321

 قرار دادن توکن در بخش Authorize در swagger