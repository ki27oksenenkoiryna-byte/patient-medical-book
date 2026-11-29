using Domain.Entities;
using Domain.Interfaces;

namespace Application.UseCases;

public class AddMedicalRecordUseCase
{
    private readonly IPatientRepository _repository;

    public AddMedicalRecordUseCase(IPatientRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public bool Execute(Guid patientId, string diagnosis, string doctorNotes)
    {
        var patient = _repository.GetById(patientId);
        if (patient is null)
            return false;

        var record = new MedicalRecord(diagnosis, doctorNotes);
        patient.AddRecord(record);
        _repository.Update(patient);
        return true;
    }
}
