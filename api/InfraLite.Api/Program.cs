var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Swagger UI: http://localhost:5080/swagger
    app.UseSwagger();
    app.UseSwaggerUI();
}

// A quick "is the API up?" check. The React app calls this on its home page.
app.MapGet("/api/health", () => new { status = "ok", app = "InfraLite" });

app.MapControllers();

app.Run();
