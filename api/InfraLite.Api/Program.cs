using InfraLite.Api.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// SQLite: the whole database is the file named in appsettings.json ("infralite.db").
builder.Services.AddDbContext<InfraLiteDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("InfraLite")));

var app = builder.Build();

// Create the database and fill it with sample data the first time the API starts.
// (A real project uses EF Core migrations; EnsureCreated keeps the training setup to one step.)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<InfraLiteDbContext>();
    db.Database.EnsureCreated();
    SeedData.Run(db);
}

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
