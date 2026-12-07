using BackendDevModule2.Data;
using BackendDevModule2.Models;
using BackendDevModule2.Validation;
using Microsoft.AspNetCore.Http.HttpResults;

namespace BackendDevModule2.Endpoints;

public static class UserEndpoints
{
    public static IEndpointRouteBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/users").RequireAuthorization().WithTags("Users");

        group.MapGet("/", GetAll).WithSummary("List all users");
        group.MapGet("/{id:int}", GetById).WithSummary("Get a user by id");
        group.MapPost("/", Create).WithSummary("Create a user");
        group.MapPut("/{id:int}", Update).WithSummary("Update a user");
        group.MapDelete("/{id:int}", Delete).WithSummary("Delete a user");

        return app;
    }

    // TypedResults + Results<...> let OpenAPI/Swagger document every possible response automatically.

    private static Ok<IReadOnlyList<User>> GetAll(IUserRepository repo) => TypedResults.Ok(repo.GetAll());

    private static Results<Ok<User>, NotFound> GetById(int id, IUserRepository repo) =>
        repo.GetById(id) is { } user ? TypedResults.Ok(user) : TypedResults.NotFound();

    private static Results<Created<User>, ValidationProblem> Create(UserInput input, IUserRepository repo)
    {
        var errors = UserInputValidator.Validate(input);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var user = repo.Add(input.Name.Trim(), input.Email.Trim());
        return TypedResults.Created($"/users/{user.Id}", user);
    }

    private static Results<Ok<User>, ValidationProblem, NotFound, Conflict<string>> Update(
        int id, UserInput input, IUserRepository repo)
    {
        var errors = UserInputValidator.Validate(input);
        if (errors.Count > 0) return TypedResults.ValidationProblem(errors);

        var user = new User(id, input.Name.Trim(), input.Email.Trim());
        return repo.Update(user) switch
        {
            UpdateResult.Updated => TypedResults.Ok(user),
            UpdateResult.NotFound => TypedResults.NotFound(),
            _ => TypedResults.Conflict("User was modified or deleted by another request. Reload and retry."),
        };
    }

    private static Results<NoContent, NotFound> Delete(int id, IUserRepository repo) =>
        repo.Delete(id) ? TypedResults.NoContent() : TypedResults.NotFound();
}
