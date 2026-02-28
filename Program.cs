using UserManagementAPI.Models;
using UserManagementAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

var userGroup = app.MapGroup("/users");

// GET user by ID
userGroup.MapGet("/{id:guid}", async (Guid id, IUserService userService) =>
{
    var user = await userService.GetUserByIdAsync(id);
    return user is not null ? Results.Ok(user) : Results.NotFound();
});

// POST (Create) a user
userGroup.MapPost("/", async (UserModel user, IUserService userService) =>
{
    var createdUser = await userService.CreateUserAsync(user);
    return Results.Created($"/users/{createdUser.Id}", createdUser);
});

// PUT (Update) a user
userGroup.MapPut("/{id:guid}", async (Guid id, UserModel updatedUser, IUserService userService) =>
{
    updatedUser.Id = id;
    var success = await userService.UpdateUserAsync(updatedUser);
    return success ? Results.NoContent() : Results.NotFound();
});

// DELETE a user
userGroup.MapDelete("/{id:guid}", async (Guid id, IUserService userService) =>
{
    var success = await userService.DeleteUserAsync(id);
    return success ? Results.NoContent() : Results.NotFound();
});

app.Run();