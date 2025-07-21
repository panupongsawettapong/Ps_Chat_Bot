using BackOffice.Models;
using Microsoft.EntityFrameworkCore;
using BackOffice.Data;

var builder = WebApplication.CreateBuilder(args);



// ✅ Add CORS Service
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNetlifyOrigin", policy =>
    {
        policy.WithOrigins("https://peppy-tiramisu-91f4be.netlify.app","https://687dc630a90e37b6c7f0657f--peppy-tiramisu-91f4be.netlify.app")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Add services to the container.
builder.Services.AddControllers();
//builder.Services.AddDbContext<QAContext>(o => o.UseInMemoryDatabase("QA"));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 30))// ใช้ version ตรงกับ MySQL Server
    )
);

var app = builder.Build();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseCors("AllowNetlifyOrigin");
//app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();


using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MyDbContext>();
    db.Database.EnsureCreated();
}

app.Run();
