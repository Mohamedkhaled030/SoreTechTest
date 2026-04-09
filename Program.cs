using IpBlockerApi.Services;
using SoretechTest.Services.Abstruct;
using SoretechTest.Services.IpBlockerApi.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register application services
builder.Services.AddSingleton<IBlockService, BlockService>();
builder.Services.AddHttpClient<IIpLookupService, IpLookupService>();
builder.Services.AddHostedService<TemporalBlockCleanupService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();