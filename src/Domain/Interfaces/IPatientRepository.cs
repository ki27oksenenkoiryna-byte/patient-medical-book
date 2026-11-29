using Domain.Entities;

namespace Domain.Interfaces;

public interface IPatientRepository
{
    void Add(Patient patient);
    Patient? GetById(Guid id);
    IReadOnlyList<Patient> GetAll();
    void Update(Patient patient);
}
