using BackOffice.Models;
using Microsoft.EntityFrameworkCore;
using BackOffice.Data;

var builder = WebApplication.CreateBuilder(args);



// เพิ่มบริการ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNetlifyOrigin",
        policy => policy.WithOrigins( "http://localhost:8080","https://peppy-tiramisu-91f4be.netlify.app")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Add services to the container.
builder.Services.AddControllers();
//builder.Services.AddDbContext<QAContext>(o => o.UseInMemoryDatabase("QA"));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 30)),
        mySqlOptions =>
        {
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
        }// ใช้ version ตรงกับ MySQL Server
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

// ✅ เพิ่มบรรทัดนี้ก่อน UseCors
app.UseRouting();  // <<< สำคัญ
app.UseCors("AllowNetlifyOrigin");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
