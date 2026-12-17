# КомфортОтдых

Информационная система туристической компании: база SQL Server, REST API, сайт для гостей и кабинет сотрудника.

Компания ведёт страны, туры, клиентов, заявки и оплаты. Гость видит открытый набор и оставляет заявку. Сотрудник подтверждает поездку и отмечает деньги.

## Запуск

Нужны [.NET 10 SDK](https://dotnet.microsoft.com/download) и SQL Server Express с экземпляром `SQLEXPRESS`. На этой машине он уже запущен.

```powershell
cd KomfortOtdykh
dotnet run
```

При первом запуске создаётся база `KomfortOtdykh` и в неё попадают примеры: 6 стран, 10 туров, 6 клиентов, заявки и оплаты.

Строка подключения лежит в `KomfortOtdykh/appsettings.json`. Если экземпляр называется иначе, поменяйте `Server=localhost\SQLEXPRESS`.

| Куда | Адрес |
| --- | --- |
| Сайт | http://localhost:5080 |
| Кабинет | http://localhost:5080/admin |
| Описание API | http://localhost:5080/swagger |

Вход в кабинет и в API: логин `admin`, пароль `Admin123!`. Это учебный пароль, он задаётся при первом запуске.

Структуру таблиц можно открыть в SSMS файлом `database/schema.sql`. Приложение применяет ту же схему само, отдельно скрипт запускать не нужно.

## Как устроены данные

```
Страны 1—* Туры 1—* Заявки *—1 Клиенты
Заявки 1—* Оплаты
```

- Цена тура — за одного человека. В заявке сумма фиксируется сразу: позже правка цены тура старые заявки не переписывает.
- Место занимают заявки со статусом «новая», «подтверждена» и «завершена». «Отменена» место освобождает.
- В одной заявке от 1 до 8 человек.
- Оплата «оплачен» входит в кассу и уменьшает долг. «Ожидает» долг не закрывает, но резервирует сумму, чтобы две предоплаты не перекрыли стоимость. «Возврат» уменьшает кассу.
- Если по новой заявке оплаченная сумма дошла до стоимости, статус сам становится «подтверждена».
- С сайта нельзя записаться на скрытый или уже начавшийся тур. Сотрудник может завести такую заявку вручную.
- Если гость указывает почту, которая уже есть у клиента, заявка прикрепляется к этой карточке. Имя и паспорт с сайта при этом не затираются.

Кемер оставлен как прошедший скрытый тур: на сайте его нет, в кабинете видна завершённая поездка.

## REST API

Списки стран и туров, а также заявка с сайта, открыты. Клиенты, заявки, оплаты и любые изменения требуют токен.

```powershell
$base = "http://localhost:5080"
$auth = Invoke-RestMethod -Method Post -Uri "$base/api/auth/login" -ContentType "application/json" -Body (@{ login = "admin"; password = "Admin123!" } | ConvertTo-Json)
$headers = @{ Authorization = "Bearer $($auth.token)" }

Invoke-RestMethod "$base/api/countries"
Invoke-RestMethod "$base/api/tours?upcoming=true&published=true"
Invoke-RestMethod "$base/api/bookings" -Headers $headers
```

Заявка гостя:

```powershell
$body = @{
  fullName = "Сорокина Нина"
  email = "nina@mail.ru"
  phone = "+7 921 000-00-00"
  persons = 2
  comment = "Нужен тихий номер"
} | ConvertTo-Json

Invoke-RestMethod -Method Post -Uri "$base/api/tours/1/booking-requests" -ContentType "application/json; charset=utf-8" -Body ([Text.Encoding]::UTF8.GetBytes($body))
```

| Метод | Адрес | Кто |
| --- | --- | --- |
| POST | `/api/auth/login` | все |
| GET, POST, PUT, DELETE | `/api/countries` | чтение всем, запись администратору |
| GET, POST, PUT, DELETE | `/api/tours` | чтение всем, запись администратору |
| GET | `/api/tours?country=TR&upcoming=true&published=true` | все |
| GET, POST, PUT, DELETE | `/api/clients` | администратор |
| GET, POST, PUT, DELETE | `/api/bookings` | администратор |
| POST | `/api/tours/{id}/booking-requests` | все, заявка с сайта |
| GET, POST, PUT, DELETE | `/api/payments` | администратор |

В Swagger нажмите Authorize и вставьте токен из входа, без слова Bearer.

Статусы заявки: `New`, `Confirmed`, `Cancelled`, `Completed`.
Способ оплаты: `Card`, `Cash`, `Transfer`.
Статус оплаты: `Pending`, `Paid`, `Refunded`.

Ошибка приходит так: `{ "message": "Свободно только 1 место." }`.
