using IpBlockerApi.Services;
using SoretechTest.Services.Abstruct;
using SoretechTest.Services.IpBlockerApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// تسجيل الخدمات
builder.Services.AddSingleton<IBlockService, BlockService>();

// تسجيل خدمة الـ HTTP Client
builder.Services.AddHttpClient<IIpLookupService, IpLookupService>();

// تسجيل الروبوت الذي يعمل في الخلفية
builder.Services.AddHostedService<TemporalBlockCleanupService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
try
{
    app.MapControllers();
}
catch (System.Reflection.ReflectionTypeLoadException ex)
{
    foreach (var loaderEx in ex.LoaderExceptions)
    {
        
        Console.WriteLine("REAL ERROR: " + loaderEx.Message);
    }
    throw;
}
app.Run();