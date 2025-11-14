using Microsoft.EntityFrameworkCore;
using MinimalApi10V.DataContext;
using MinimalApi10V.GPRC;
using MinimalApi10V.Repository.Interface;
using MinimalApi10V.Repository.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

// Add DbContext with pooling (improves throughput)
builder.Services.AddDbContextPool<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
);

// register repository
builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();

// Register gRPC
builder.Services.AddGrpc(options =>
{
    // tune gRPC options if needed: message size, concurrency, etc.
    options.MaxReceiveMessageSize = 10 * 1024 * 1024; // 10MB
});

// optional: add health checks & metrics
builder.Services.AddHealthChecks();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.MapGrpcService<EmployeeGrpcServiceImpl>();
app.MapGet("/", () => "Employee gRPC service running");

app.Run();
