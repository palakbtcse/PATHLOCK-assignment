using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using TaskManagerApi.Data;
using TaskManagerApi.DTOs;
using TaskManagerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<TaskService>();

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"] ?? "default-secret-key"))
        };
    });

builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthentication();
app.UseAuthorization();

// Auth endpoints
app.MapPost("/api/auth/register", async (RegisterDto registerDto, AuthService authService) =>
{
    var user = await authService.RegisterAsync(registerDto);
    if (user == null)
    {
        return Results.BadRequest("Username or email already exists");
    }
    return Results.Created($"/api/auth/register/{user.Id}", new { user.Id, user.Username, user.Email });
})
.WithName("Register")
.WithOpenApi();

app.MapPost("/api/auth/login", async (LoginDto loginDto, AuthService authService) =>
{
    var token = await authService.LoginAsync(loginDto);
    if (token == null)
    {
        return Results.Unauthorized();
    }
    return Results.Ok(new { Token = token });
})
.WithName("Login")
.WithOpenApi();

// Project endpoints
app.MapGet("/api/projects", async (HttpContext context, ProjectService projectService, AuthService authService) =>
{
    var userId = authService.GetUserIdFromToken(context.User);
    if (userId == null) return Results.Unauthorized();

    var projects = await projectService.GetProjectsAsync(userId.Value);
    return Results.Ok(projects);
})
.WithName("GetProjects")
.WithOpenApi()
.RequireAuthorization();

app.MapPost("/api/projects", async (CreateProjectDto createProjectDto, HttpContext context, ProjectService projectService, AuthService authService) =>
{
    var userId = authService.GetUserIdFromToken(context.User);
    if (userId == null) return Results.Unauthorized();

    var project = await projectService.CreateProjectAsync(createProjectDto, userId.Value);
    return Results.Created($"/api/projects/{project.Id}", project);
})
.WithName("CreateProject")
.WithOpenApi()
.RequireAuthorization();

app.MapGet("/api/projects/{id}", async (int id, HttpContext context, ProjectService projectService, AuthService authService) =>
{
    var userId = authService.GetUserIdFromToken(context.User);
    if (userId == null) return Results.Unauthorized();

    var project = await projectService.GetProjectAsync(id, userId.Value);
    return project != null ? Results.Ok(project) : Results.NotFound();
})
.WithName("GetProject")
.WithOpenApi()
.RequireAuthorization();

app.MapDelete("/api/projects/{id}", async (int id, HttpContext context, ProjectService projectService, AuthService authService) =>
{
    var userId = authService.GetUserIdFromToken(context.User);
    if (userId == null) return Results.Unauthorized();

    var result = await projectService.DeleteProjectAsync(id, userId.Value);
    return result ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteProject")
.WithOpenApi()
.RequireAuthorization();

// Task endpoints
app.MapPost("/api/projects/{projectId}/task", async (int projectId, CreateTaskDto createTaskDto, HttpContext context, TaskService taskService, AuthService authService) =>
{
    var userId = authService.GetUserIdFromToken(context.User);
    if (userId == null) return Results.Unauthorized();

    try
    {
        var task = await taskService.CreateTaskAsync(createTaskDto, projectId, userId.Value);
        return Results.Created($"/api/projects/{projectId}/task/{task.Id}", task);
    }
    catch (UnauthorizedAccessException)
    {
        return Results.Forbid();
    }
})
.WithName("CreateTask")
.WithOpenApi()
.RequireAuthorization();

app.MapPut("/api/task/{taskId}", async (int taskId, TaskDto taskDto, HttpContext context, TaskService taskService, AuthService authService) =>
{
    var userId = authService.GetUserIdFromToken(context.User);
    if (userId == null) return Results.Unauthorized();

    var updatedTask = await taskService.UpdateTaskAsync(taskId, taskDto, userId.Value);
    return updatedTask != null ? Results.Ok(updatedTask) : Results.NotFound();
})
.WithName("UpdateTask")
.WithOpenApi()
.RequireAuthorization();

app.MapDelete("/api/task/{taskId}", async (int taskId, HttpContext context, TaskService taskService, AuthService authService) =>
{
    var userId = authService.GetUserIdFromToken(context.User);
    if (userId == null) return Results.Unauthorized();

    var result = await taskService.DeleteTaskAsync(taskId, userId.Value);
    return result ? Results.NoContent() : Results.NotFound();
})
.WithName("DeleteTask")
.WithOpenApi()
.RequireAuthorization();

app.Run();
