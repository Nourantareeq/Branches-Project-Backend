using Microsoft.EntityFrameworkCore;
using BranchesAPI.Data;
using Microsoft.OpenApi.Models;
using BranchesAPI.Models;

var builder = WebApplication.CreateBuilder(args);

// Add DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add CORS policy
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularDev",
        builder => builder.WithOrigins("http://localhost:4200")
                         .AllowAnyMethod()
                         .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Use CORS policy (must be after UseHttpsRedirection and before UseAuthorization)
app.UseCors("AllowAngularDev");

app.UseAuthorization();

app.MapControllers();

// Seed initial data
using (var scope = app.Services.CreateScope())
{
    try
    {
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        if (!context.Branches.Any())
        {
            Console.WriteLine("🔧 Seeding initial data...");
            context.Branches.AddRange(
                new Branch
                {
                    BranchName = "فرع القاهرة",
                    Address = "شارع التحرير، وسط البلد",
                    BookingUnits = "عرض",
                    Status = "نشط"
                },
                new Branch
                {
                    BranchName = "فرع الجيزة",
                    Address = "شارع النيل، الجيزة",
                    BookingUnits = "عرض",
                    Status = "غير نشط"
                }
            );

            context.SaveChanges();
            Console.WriteLine("✅ Data seeded successfully.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine("❌ Error while seeding data: " + ex.Message);
    }
}

app.Run();