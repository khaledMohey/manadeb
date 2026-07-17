# Warehouse Distribution Management System (WDMS)

نظام إدارة مخزن وتوزيع — **React** + **ASP.NET API** + **SQLite**.

## التشغيل المحلي (Desktop — موصى به)

```powershell
cd client
npm install
npm run desktop:dev
```

### تشغيل الويب محلياً

```powershell
dotnet run --project src\WDMS.Api\WDMS.Api.csproj --urls http://127.0.0.1:5000

cd client
npm run dev
```

### بناء للويب (واجهة داخل الـ API)

```powershell
cd client
npm run build:web
cd ..
dotnet run --project src\WDMS.Api\WDMS.Api.csproj --urls http://127.0.0.1:8080
```

## النشر المجاني على Render

النظام يُبنى بـ **Docker** (واجهة + API في خدمة واحدة).

### لو Blueprint فشل
استخدم الطريقة اليدوية (أضمن على الخطة المجانية):

1. من Render → **New** → **Web Service**
2. اختار الريبو `khaledMohey/manadeb`
3. الإعدادات:
   - **Language / Runtime:** `Docker`
   - **Branch:** `main`
   - **Region:** أي منطقة قريبة
   - **Instance type:** `Free`
   - **Dockerfile Path:** `./Dockerfile`
4. Environment:
   - `ASPNETCORE_ENVIRONMENT` = `Production`
   - `WDMS_DATA_DIR` = `/app/data`
5. اضغط **Create Web Service** وانتظر البناء (5–10 دقائق أحياناً).

بديل Blueprint: **New → Blueprint** وملف [`render.yaml`](render.yaml) — قد يطلب بطاقة دفع حتى لو الخدمة Free.

### الحدود
- السيرفر ينام بعد ~15 دقيقة خمول، وأول فتح بعده بطيء.
- SQLite على السحابة ممكن تضيع عند إعادة النشر أو النوم — اعمل نسخ احتياطي.

دخول الأدمن: `admin` / `admin123`  
فحص الصحة: `GET /api/health`

## البنية

| الطبقة | التقنية |
|--------|---------|
| UI | React + TypeScript + Tailwind |
| API | ASP.NET Core 8 |
| Database | SQLite |

## نسخ احتياطي

انسخ ملف `wdms.db` لحفظ كل البيانات.
