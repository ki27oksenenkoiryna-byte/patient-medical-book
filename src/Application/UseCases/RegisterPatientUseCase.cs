using Domain.Entities;
using Domain.Interfaces;

namespace Application.UseCases;

public class RegisterPatientUseCase
{
    private readonly IPatientRepository _repository;

    public RegisterPatientUseCase(IPatientRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public Guid Execute(string fullName, DateOnly birthDate)
    {
        var patient = new Patient(fullName, birthDate);
        _repository.Add(patient);
        return patient.Id;
    }
}
