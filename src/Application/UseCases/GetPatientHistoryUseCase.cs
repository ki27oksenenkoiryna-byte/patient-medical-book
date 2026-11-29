using Domain.Entities;
using Domain.Interfaces;

namespace Application.UseCases;

public class GetPatientHistoryUseCase
{
    private readonly IPatientRepository _repository;

    public GetPatientHistoryUseCase(IPatientRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public IReadOnlyList<Patient> GetAllPatients() => _repository.GetAll();
    public Patient? GetPatientById(Guid id) => _repository.GetById(id);
}
