# Ветеринарная клиника

ASP.NET Core Web API и Blazor WebAssembly, .NET 8, PostgreSQL.

Откройте `VeterinaryClinic.sln`. В `VeterinaryAPI/appsettings.json` находится пример подключения. Свои реквизиты сохраните в `VeterinaryAPI/appsettings.Development.json` (он исключён из Git) либо задайте переменную `ConnectionStrings__DbString`.

Пример локального файла:

```json
{
  "ConnectionStrings": {
    "DbString": "Host=localhost;Port=5432;Database=veterinary_clinic;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Для создания схемы примените миграции проекта VeterinaryAPI. При использовании локального файла укажите среду Development:

```bash
dotnet ef database update --project VeterinaryAPI -- --environment Development
```

Начальные данные и автоматическое заполнение базы в этот репозиторий не включены. Для входа нужны сотрудники и роли в подготовленной базе.

Запуск из корня решения в двух терминалах:

```bash
dotnet run --project VeterinaryAPI --launch-profile http
```

```bash
dotnet run --project VeterinaryBlazor --launch-profile http
```

Интерфейс: http://localhost:5180. Swagger: http://localhost:5080/swagger.
