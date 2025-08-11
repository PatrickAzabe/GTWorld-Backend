using System.Security.Cryptography.X509Certificates;
using GTWorldAPI.Services;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Serilog;
using GTW.API.Service;
using GTW.API.Model;
using GTW.API.Configuration;

var builder = WebApplication
    .CreateBuilder(args);
var configurations = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json")
    .Build();

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configurations)
    .CreateLogger();

builder.Host.UseSerilog();

const string myOrigins = "allowedOrigins";

builder.Services.AddCors(o =>
{
    o.AddPolicy(name: myOrigins,
        policy =>
        {
            policy.WithOrigins("*")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});
// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAuthentication, AuthenticationService>();
builder.Services.AddScoped<IAccessToken, AccessTokenService>();
builder.Services.AddScoped<IDeviceService, DeviceService>();
builder.Services.AddScoped<IGTWorldService, GTWorldService>();
builder.Services.AddScoped<IEone, Eone>();
builder.Services.AddScoped<IPosting, Posting>();
builder.Services.AddScoped<IReporting, IReport>();
builder.Services.AddScoped<AirtimeService>();

// Register VasUrl options for IOptions<VasUrl>
builder.Services.Configure<VasUrl>(builder.Configuration.GetSection("VasUrl"));

// Register AirtimeConfig options
builder.Services.Configure<AirtimeConfig>(builder.Configuration.GetSection("Dependencies:Services:Airtime"));

// Register typed HttpClients for PayBillsService and GetDetailsService
builder.Services.AddHttpClient<PayBillsService>("vas.gtbank.co.rw", (sp, client) => {
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["Dependencies:Services:VAS:BaseUrl"];
    ArgumentException.ThrowIfNullOrEmpty(baseUrl, "Dependencies:Services:VAS:BaseUrl");
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler {
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
});
builder.Services.AddHttpClient<GetDetailsService>("vas.gtbank.co.rw", (sp, client) => {
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["Dependencies:Services:VAS:BaseUrl"];
    ArgumentException.ThrowIfNullOrEmpty(baseUrl, "Dependencies:Services:VAS:BaseUrl");
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler {
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
});

builder.Services.AddHttpClient<AirtimeService>("airtime.api", (sp, client) => {
    var configuration = sp.GetRequiredService<IConfiguration>();
    var baseUrl = configuration["Dependencies:Services:Airtime:BaseUrl"];
    ArgumentException.ThrowIfNullOrEmpty(baseUrl, "Dependencies:Services:Airtime:BaseUrl");
    client.BaseAddress = new Uri(baseUrl);
    client.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler {
    ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
});

builder.Services.Configure<KestrelServerOptions>(options =>
{
    options.AllowSynchronousIO = true;
    options.ListenAnyIP(810, listenOptions => {
        try {
            var certificatePath = Path.Combine(AppContext.BaseDirectory, "Certificates", "GTBRWONLINE.pfx");
            var certificate = new X509Certificate2(certificatePath, "123456");
            listenOptions.UseHttps(certificate);
        } catch (Exception e) {
            Log.Fatal("Could not start the application. Certificate error: {@FatalError}",
                e.Message);
        }
    });
    // options.ListenAnyIP(4433);
});

var app = builder.Build();

app.UseCors(myOrigins);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();