using Microsoft.EntityFrameworkCore;
using VetClinic.Data;

var builder = WebApplication.CreateBuilder(args);

// ===== 1. SAME DB =====
builder.Services.AddDbContext<ApplicationDbContext>(o =>
    o.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// ===== 2. API + SWAGGER =====
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Vet Clinic API", Version = "v1" });
});

var app = builder.Build();

// ===== 3. PIPELINE  (ORDER MATTERS) =====
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();        // generates JSON document
    app.UseSwaggerUI(c =>    // serves UI page
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Vet Clinic API v1");
        c.RoutePrefix = "swagger";   // URL root /swagger
    });
}

app.UseAuthorization();
app.MapControllers();      // attribute routes

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    db.Database.Migrate();
}

app.Run();