using System.Data;
using GestaoDeCursos.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;


AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
var builder = WebApplication.CreateBuilder(args);

// Obter a Connection String
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

// Configuração do EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// Configuração do Dapper (IDbConnection)
builder.Services.AddScoped<IDbConnection>(sp => new NpgsqlConnection(connectionString));
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();   

var app = builder.Build();

app.UseRouting();
app.MapControllers();
app.UseSwagger(); 
app.UseSwaggerUI();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();


