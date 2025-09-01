using NoticeBoardApi.Models;
using NoticeBoardApi.Services;
using NoticeBoardApi.Services.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// ????? ???????
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "NoticeBoard API", Version = "v1" });
    c.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "NoticeBoardApi.xml"));
});

builder.Services.AddAutoMapper(typeof(Program));

builder.Services.AddSingleton<IJsonStorageService<Notice>>(provider =>
    new JsonStorageService<Notice>("notices.json"));
builder.Services.AddScoped<INoticeService, NoticeService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200") // Angular dev server
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "NoticeBoard API V1");
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthorization();
app.MapControllers();

await SeedData(app.Services);

app.Run();

async Task SeedData(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var storageService = scope.ServiceProvider.GetRequiredService<IJsonStorageService<Notice>>();

    var existingNotices = await storageService.ReadAllAsync();
    if (existingNotices.Count == 0)
    {
        var sampleNotices = new List<Notice>
        {
            new()
            {
                Id = 1,
                Title = "?????? ????? ???? ???????!",
                Content = "??? ??? ??????? ???? ????. ??? ????? ????? ?????? ?????? ?????.",
                Author = "???? ??????",
                Category = "?????? ?????",
                Priority = 5,
                Location = new Location
                {
                    Latitude = 32.0853,
                    Longitude = 34.7818,
                    Address = "?? ????, ?????",
                    City = "?? ????",
                    Country = "?????"
                }
            },
            new()
            {
                Id = 2,
                Title = "????? ??? ?? ?????",
                Content = "???? ???? 3 ???? 2018, ??? ?????, 85,000 ?\"?",
                Author = "???? ???",
                Category = "??????",
                Priority = 2,
                ExpiryDate = DateTime.UtcNow.AddDays(30)
            }
        };

        await storageService.SaveAllAsync(sampleNotices);
    }
}