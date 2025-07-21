using BackOffice.Models;
using Microsoft.EntityFrameworkCore;
using BackOffice.Data;

var builder = WebApplication.CreateBuilder(args);



builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy
            .WithOrigins("https://peppy-tiramisu-91f4be.netlify.app/") // React & Vue dev server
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

app.Use(async (context, next) =>
{
    // ถ้าเข้าผ่าน HTTP
    if (!context.Request.IsHttps)
    {
        var redirectUrl = "https://peppy-tiramisu-91f4be.netlify.app" + context.Request.Path + context.Request.QueryString;
        context.Response.Redirect(redirectUrl, permanent: true);
        return;
    }

    await next();
});


app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
