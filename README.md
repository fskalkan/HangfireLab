# HangfireLab

HangfireLab, ASP.NET Core Web API üzerinde Hangfire ile background job mantýðýný pratik etmek için hazýrlanmýþ bir backend projesidir.

## Amaç

Bu projenin amacý, backend uygulamalarýnda uzun sürebilecek veya belirli zamanlarda çalýþmasý gereken iþlemlerin Hangfire ile arka planda nasýl yönetildiðini örnek bir senaryo üzerinden uygulamaktýr.

Proje kapsamýnda:

* Fire-and-forget job
* Delayed job
* Recurring job
* Failed job
* Automatic retry
* Hangfire Dashboard
* SQL Server storage
* Docker Compose ile MSSQL kullanýmý

uygulanmýþtýr.

## Endpointler

### Job Endpointleri

```http
POST /api/jobs/welcome-email
POST /api/jobs/reminder-email
POST /api/jobs/start-report-job
POST /api/jobs/stop-report-job
POST /api/jobs/failing-job
```

| Endpoint                     | Açýklama                                                         |
| ---------------------------- | ---------------------------------------------------------------- |
| `/api/jobs/welcome-email`    | Welcome email job'ýný kuyruða ekler ve ilk fýrsatta çalýþtýrýr   |
| `/api/jobs/reminder-email`   | Reminder email job'ýný 1 dakika sonra çalýþacak þekilde zamanlar |
| `/api/jobs/start-report-job` | Her dakika çalýþan recurring report job'ýný baþlatýr             |
| `/api/jobs/stop-report-job`  | Recurring report job'ýný durdurur                                |
| `/api/jobs/failing-job`      | Bilerek hata alan job ile retry ve failed job mantýðýný gösterir |

## Hangfire Dashboard

Hangfire Dashboard'a aþaðýdaki endpoint üzerinden eriþilebilir:

```http
GET /hangfire
```

Dashboard üzerinden:

* Kuyruktaki iþler
* Planlanan iþler
* Baþarýlý iþler
* Baþarýsýz iþler
* Yeniden denenen iþler
* Tekrarlayan iþler

görüntülenebilir.

## Docker Compose

MSSQL servisini ayaða kaldýrmak için:

```bash
docker compose up -d
```

Çalýþan containerlarý görmek için:

```bash
docker ps
```

Servisleri durdurmak için:

```bash
docker compose down
```

## Örnek Kullaným

Welcome email job'ý oluþturmak için:

```http
POST /api/jobs/welcome-email?email=samet@test.com
```

Delayed job oluþturmak için:

```http
POST /api/jobs/reminder-email?email=samet@test.com
```

Recurring job baþlatmak için:

```http
POST /api/jobs/start-report-job
```

Recurring job'ý durdurmak için:

```http
POST /api/jobs/stop-report-job
```

Hata alan job oluþturmak için:

```http
POST /api/jobs/failing-job
```
