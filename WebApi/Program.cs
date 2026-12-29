
var builder = WebApplication.CreateBuilder(args);

// Registrar os Controllers
builder.Services.AddControllers();

// OpenAPI
builder.Services.AddOpenApi();

var app = builder.Build();

// Configuração das rotas
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// Mapear Controllers
app.MapControllers();

app.Run();
