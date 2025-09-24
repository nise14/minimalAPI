using MinimalApiCrudDapper.Entity;

namespace MinimalApiCrudDapper.Repository;

public interface IRepositoryPerson
{
    Task<IEnumerable<Person>> GetAll();
    Task<int> Create(Person person);
    Task<Person?> GetById(int id);
    Task Update(Person person);
    Task<bool> ExistsById(int id);
    Task Delete(int id);
}