# Warehouse Distribution Management System (WDMS)

نظام إدارة مخزن وتوزيع — **React** + **ASP.NET API** + **SQLite**.

## التشغيل المحلي (Desktop — موصى به)

```powershell
cd client
npm install
npm run desktop:dev
```

يفتح نافذة Electron ويشغّل الـ API وقاعدة SQLite تلقائياً.

### تشغيل الويب محلياً

```powershell
# API
dotnet run --project src\WDMS.Api\WDMS.Api.csproj --urls http://127.0.0.1:5000

# React (dev)
cd client
npm run dev
```

http://localhost:5173

### بناء للويب (واجهة داخل الـ API)

```powershell
cd client
npm run build:web
cd ..
dotnet run --project src\WDMS.Api\WDMS.Api.csproj --urls http://127.0.0.1:8080
```

## النشر المجاني على Render

النظام جاهز كخدمة واحدة (واجهة + API) عبر Docker.

### الحدود
- الخطة المجانية: السيرفر **ينام** بعد خمول، وأول فتح بعده بطيء.
- بيانات **SQLite** على Render ممكن تضيع عند إعادة النشر — اعمل نسخ احتياطي دوري.

### الخطوات
1. ارفع المشروع على **GitHub**.
2. ادخل [Render](https://render.com) → **New** → **Blueprint**.
3. اختر الريبو (يستخدم [`render.yaml`](render.yaml)).
4. بعد النشر افتح الرابط مثل `https://wdms-xxxx.onrender.com`.
5. دخول الأدمن الافتراضي: `admin` / `admin123`.

بديل يدوي: **New Web Service** → Docker → جذر الريبو كـ Docker Context وملف `Dockerfile`.

فحص الصحة: `GET /api/health`

## البنية

| الطبقة | التقنية |
|--------|---------|
| UI | React + TypeScript + Tailwind (Electron محلياً / ويب على Render) |
| API | ASP.NET Core 8 |
| Database | SQLite — محلياً `src/WDMS.Api/data/wdms.db` / على السحابة `/app/data/wdms.db` |

## نسخ احتياطي

انسخ ملف `wdms.db` لحفظ كل البيانات.

