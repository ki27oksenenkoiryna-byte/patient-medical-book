# Електронна медична книжка пацієнтів (Clean Architecture)

## Архітектура та напрямок залежностей

Presentation (Program.cs / CLI)
       |
       v
Application (RegisterPatientUseCase, AddMedicalRecordUseCase, GetPatientHistoryUseCase)
       |
       v
Domain (Patient, MedicalRecord, IPatientRepository)  <--- Infrastructure (JsonPatientRepository)

- **Domain** — сутності `Patient`, `MedicalRecord`, бізнес-правила та інтерфейс `IPatientRepository`.
- **Application** — сценарії використання (use cases), що працюють лише через `IPatientRepository`.
- **Infrastructure** — реалізація `JsonPatientRepository` та робота з JSON-сховищем.
- **Presentation** — консольний інтерфейс і точка збірки залежностей (DI).

## Збірка та запуск

dotnet build PatientMedicalBook.slnx
dotnet run --project src/Presentation/Cli/Cli.csproj
