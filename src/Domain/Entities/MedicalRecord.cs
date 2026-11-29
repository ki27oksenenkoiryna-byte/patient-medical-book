namespace Domain.Entities;

public class MedicalRecord
{
    public Guid Id { get; private set; }
    public DateTime VisitDate { get; private set; }
    public string Diagnosis { get; private set; }
    public string DoctorNotes { get; private set; }

    public MedicalRecord(string diagnosis, string doctorNotes)
    {
        if (string.IsNullOrWhiteSpace(diagnosis))
            throw new ArgumentException("Діагноз не може бути порожнім.", nameof(diagnosis));

        Id = Guid.NewGuid();
        VisitDate = DateTime.UtcNow;
        Diagnosis = diagnosis.Trim();
        DoctorNotes = doctorNotes?.Trim() ?? string.Empty;
    }
}
