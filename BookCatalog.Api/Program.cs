using BookCatalog.Api.Middlewares;
using BookCatalog.Application.Interfaces;
using BookCatalog.Application.Mapping;
using BookCatalog.Application.Services;
using BookCatalog.Infrastructure.Data;
using BookCatalog.Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;

// Create builder FIRST
var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add FluentValidation (Updated - non-obsolete way)
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Database Context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository Pattern
builder.Services.AddScoped<IBookRepository, BookRepository>();

// Application Services
builder.Services.AddScoped<IBookService, BookService>();

// AutoMapper - THIS IS CRITICAL
builder.Services.AddAutoMapper(typeof(MappingProfile));

// Add logging
builder.Services.AddLogging();

// Add CORS - More permissive for development
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.AllowAnyOrigin() // ? Allows any origin (development only!)
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

// Build the app AFTER configuring all services
var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Comment out HTTPS redirect for development
// app.UseHttpsRedirection();

// Use CORS BEFORE Authorization (and use the correct policy name)
app.UseCors("AllowReactApp");

app.UseAuthorization();

// Use your custom middleware
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.MapControllers();

app.Run();