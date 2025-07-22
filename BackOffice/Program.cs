using BackOffice.Models;
using Microsoft.EntityFrameworkCore;
using BackOffice.Data;

var builder = WebApplication.CreateBuilder(args);



// เพิ่มบริการ CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowNetlifyOrigin",
        policy => policy.WithOrigins("https://peppy-tiramisu-91f4be.netlify.app","https://ps-chat-bot.onrender.com/api/questions")
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});

// Add services to the container.
builder.Services.AddControllers();
//builder.Services.AddDbContext<QAContext>(o => o.UseInMemoryDatabase("QA"));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// builder.Services.AddDbContext<MyDbContext>(options =>
//     options.UseMySql(
//         builder.Configuration.GetConnectionString("DefaultConnection"),
//         new MySqlServerVersion(new Version(8, 0, 30))// ใช้ version ตรงกับ MySQL Server
//     )
// );

builder.Services.AddDbContext<MyDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection")),
        mySqlOptions =>
        {
            mySqlOptions.EnableRetryOnFailure(
                maxRetryCount: 5,
                maxRetryDelay: TimeSpan.FromSeconds(10),
                errorNumbersToAdd: null);
        })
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
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
