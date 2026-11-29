using Application.UseCases;
using Domain.Interfaces;
using Infrastructure.Repositories;

// Складання залежностей (Dependency Injection) на рівні Presentation
IPatientRepository repository = new JsonPatientRepository("data/patients.json");

var registerPatientUseCase = new RegisterPatientUseCase(repository);
var addMedicalRecordUseCase = new AddMedicalRecordUseCase(repository);
var getPatientHistoryUseCase = new GetPatientHistoryUseCase(repository);

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.WriteLine("=== Електронна медична книжка пацієнтів ===");

while (true)
{
    Console.WriteLine("\n1. Зареєструвати пацієнта");
    Console.WriteLine("2. Додати запис у медичну книжку");
    Console.WriteLine("3. Переглянути пацієнтів та історію записів");
    Console.WriteLine("0. Вихід");
    Console.Write("Оберіть дію: ");

    var choice = Console.ReadLine()?.Trim();
    if (choice == "0") break;

    switch (choice)
    {
        case "1":
            Console.Write("ПІБ пацієнта: ");
            var fullName = Console.ReadLine() ?? string.Empty;

            Console.Write("Дата народження (рррр-мм-дд): ");
            if (!DateOnly.TryParse(Console.ReadLine(), out var birthDate))
            {
                Console.WriteLine("Помилка: введіть дату у форматі рррр-мм-дд.");
                break;
            }

            try
            {
                var patientId = registerPatientUseCase.Execute(fullName, birthDate);
                Console.WriteLine($"Пацієнта зареєстровано. ID медичної книжки: {patientId}");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка валідації: {ex.Message}");
            }
            break;

        case "2":
            Console.Write("Введіть ID пацієнта: ");
            if (!Guid.TryParse(Console.ReadLine(), out var patientId))
            {
                Console.WriteLine("Помилка: некоректний формат ID.");
                break;
            }

            Console.Write("Діагноз: ");
            var diagnosis = Console.ReadLine() ?? string.Empty;

            Console.Write("Призначення / примітки лікаря: ");
            var notes = Console.ReadLine() ?? string.Empty;

            try
            {
                var added = addMedicalRecordUseCase.Execute(patientId, diagnosis, notes);
                Console.WriteLine(added
                    ? "Запис успішно додано до медичної книжки."
                    : "Пацієнта з таким ID не знайдено.");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Помилка: {ex.Message}");
            }
            break;

        case "3":
            var patients = getPatientHistoryUseCase.GetAllPatients();
            if (patients.Count == 0)
            {
                Console.WriteLine("Зареєстрованих пацієнтів поки немає.");
                break;
            }

            foreach (var patient in patients)
            {
                Console.WriteLine($"\nПацієнт: {patient.FullName} | Дата народження: {patient.BirthDate:yyyy-MM-dd} | ID: {patient.Id}");
                if (patient.Records.Count == 0)
                {
                    Console.WriteLine("  Записів у медичній книжці немає.");
                }
                else
                {
                    foreach (var record in patient.Records)
                    {
                        Console.WriteLine($"  - [{record.VisitDate:yyyy-MM-dd}] Діагноз: {record.Diagnosis} | Примітки: {record.DoctorNotes}");
                    }
                }
            }
            break;

        default:
            Console.WriteLine("Невідома команда. Спробуйте ще раз.");
            break;
    }
}
