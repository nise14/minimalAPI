using System.Data;
using Dapper;
using Microsoft.Data.SqlClient;
using MinimalApiCrudDapper.Entity;

namespace MinimalApiCrudDapper.Repository;

public class PersonRepository(IConfiguration configuration) : IRepositoryPerson
{
    private readonly string? _connectionSring = configuration.GetConnectionString("DefaultConnection");

    public async Task<IEnumerable<Person>> GetAll()
    {
        using var connection = new SqlConnection(_connectionSring);
        var persons = await connection.QueryAsync<Person>("Persons_GetAll",
            commandType: CommandType.StoredProcedure);

        return persons;
    }

    public async Task<int> Create(Person person)
    {
        using var connection = new SqlConnection(_connectionSring);
        var id = await connection.QuerySingleAsync<int>("Persons_Create",
            new { person.Name },
            commandType: CommandType.StoredProcedure);
        person.Id = id;
        return id;
    }

    public async Task<Person?> GetById(int id)
    {
        using var connection = new SqlConnection(_connectionSring);
        var person = await connection.QueryFirstOrDefaultAsync<Person>("Person_GetById",
            new { id },
            commandType: CommandType.StoredProcedure);

        return person;
    }

    public async Task Update(Person person)
    {
        using var connection = new SqlConnection(_connectionSring);
        await connection.ExecuteAsync("Person_Update",
            new { person.Id, person.Name },
            commandType: CommandType.StoredProcedure);
    }

    public async Task<bool> ExistsById(int id)
    {
        using var connection = new SqlConnection(_connectionSring);
        var exists = await connection.QuerySingleAsync<bool>("Person_ExistsById",
            new { id },
            commandType: CommandType.StoredProcedure);

        return exists;
    }

    public async Task Delete(int id)
    {
        using var connection = new SqlConnection(_connectionSring);
        await connection.ExecuteAsync("Person_Delete", new { id }, commandType: CommandType.StoredProcedure);
    }
}