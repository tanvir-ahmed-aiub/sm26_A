using BLL;
using BLL.Services;
using DAL.EF;
using DAL.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddScoped<DepartmentRepo>();
builder.Services.AddScoped<StudentRepo>();
builder.Services.AddScoped<DepartmentService>();
builder.Services.AddScoped<StudentService>();
builder.Services.AddAutoMapper(typeof(MappingProfile));
builder.Services.AddDbContext<Sm26AContext>(opt => { 
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DbConn"));
});
builder.Services.AddCors(opt => {
    opt.AddPolicy("OpenAPI", policy => {
        policy.WithOrigins("null")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});


//builder.Services.AddCors(options =>
//{
//    options.AddPolicy("PublicApi", policy =>
//    {
//        policy.WithOrigins("null")
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });
//    options.AddPolicy("AllowNull", policy =>
//    {
//        policy.WithOrigins("null")   // literal string "null"
//              .AllowAnyHeader()
//              .AllowAnyMethod();
//    });

//    options.AddPolicy("AdminApi", policy =>
//    {
//        policy.WithOrigins("https://admin.example.com")
//              .AllowAnyHeader()
//              .AllowAnyMethod()
//              .AllowCredentials();
//    });

//    options.AddPolicy("PartnerApi", policy =>
//    {
//        policy.WithOrigins("https://partner1.com", "https://partner2.com")
//              .WithMethods("GET", "POST")
//              .WithHeaders("Content-Type", "Authorization");
//    });
//});

var app = builder.Build();

app.UseCors();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();


app.Run();
