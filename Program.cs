using Microsoft.AspNetCore.Http.HttpResults;
using MinimalApiCrudDapper.Entity;
using MinimalApiCrudDapper.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddTransient<IRepositoryPerson, PersonRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapGet("/persons", async (IRepositoryPerson repositoryPerson) =>
{
    var persons = await repositoryPerson.GetAll();
    return persons;
});

app.MapGet("/persons/{id:int}", async Task<Results<NotFound, Ok<Person>>>
    (int id, IRepositoryPerson repositoryPerson) =>
{
    var person = await repositoryPerson.GetById(id);

    if (person is null)
    {
        return TypedResults.NotFound();
    }

    return TypedResults.Ok(person);
});

app.MapPost("/persons", async (Person person, IRepositoryPerson repositoryPerson) =>
{
    await repositoryPerson.Create(person);
    return TypedResults.Created($"persons/{person.Id}", person);
});

app.MapPut("/persons/{id:int}", async Task<Results<BadRequest<string>, NoContent, NotFound>>
    (int id, Person person, IRepositoryPerson repositoryPerson) =>
{
    if (id != person.Id)
    {
        return TypedResults.BadRequest("Id incorrect");
    }
    var exists = await repositoryPerson.ExistsById(id);

    if (!exists)
    {
        return TypedResults.NotFound();
    }

    await repositoryPerson.Update(person);
    return TypedResults.NoContent();
});

app.MapDelete("/persons/{id:int}", async Task<Results<NoContent, NotFound>> (int id, IRepositoryPerson repositoryPerson) =>
{
    var exist = await repositoryPerson.ExistsById(id);

    if (!exist)
    {
        return TypedResults.NotFound();
    }

    await repositoryPerson.Delete(id);

    return TypedResults.NoContent();
});

app.Run();