namespace Domain.Entities;

public class Patient
{
    private readonly List<MedicalRecord> _records = new();

    public Guid Id { get; private set; }
    public string FullName { get; private set; }
    public DateOnly BirthDate { get; private set; }
    public IReadOnlyCollection<MedicalRecord> Records => _records.AsReadOnly();

    public Patient(string fullName, DateOnly birthDate)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("ПІБ пацієнта не може бути порожнім.", nameof(fullName));

        if (birthDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException("Дата народження не може бути в майбутньому.", nameof(birthDate));

        Id = Guid.NewGuid();
        FullName = fullName.Trim();
        BirthDate = birthDate;
    }

    public void AddRecord(MedicalRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        _records.Add(record);
    }
}
