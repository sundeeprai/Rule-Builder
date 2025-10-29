using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using RuleBuilder.Data.Extensions;
using RuleBuilder.Dependencies;
using RuleBuilder.RuleEngine.Dependencies;
using RuleBuilder.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(
            new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)
        );
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    // Include XML comments for better documentation
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        options.IncludeXmlComments(xmlPath);
    }

    // Also include XML comments from RuleBuilder.RuleEngine
    var ruleEngineXmlFile = "RuleBuilder.RuleEngine.xml";
    var ruleEngineXmlPath = Path.Combine(AppContext.BaseDirectory, ruleEngineXmlFile);
    if (File.Exists(ruleEngineXmlPath))
    {
        options.IncludeXmlComments(ruleEngineXmlPath);
    }
});

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy(
        "AllowLocalhost5173",
        policy =>
        {
            policy
                .WithOrigins(
                    "http://localhost:5173",
                    "https://localhost:5173",
                    "http://localhost:5045",
                    "https://localhost:5045"
                )
                .AllowAnyHeader()
                .AllowAnyMethod()
                .AllowCredentials();
        }
    );
});

// Add data services
var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection")
    ?? "Host=localhost;Database=RuleBuilderDb;Username=postgres;Password=postgres";
builder.Services.AddRuleBuilderData(connectionString);

// Add rule engine services
builder.Services.AddRuleEngineDependencies();
builder.Services.AddQueryBuilderDependencies();

// Add application services
builder.Services.AddScoped<IQueryBuilderFieldService, QueryBuilderFieldService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseCors("AllowLocalhost5173");

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

app.Run();
