using System.Text.Json.Serialization;
using System.Threading.RateLimiting;
using CoachApp.Training.Persistence;
using CoachApp.Training.Persistence.Blob;
using CoachApp.Training.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.Configure<TrainingServiceOptions>(
    builder.Configuration.GetSection(
        nameof(TrainingServiceOptions)
    )
);
builder.Services.Configure<TrainingCosmosOptions>(
    builder.Configuration.GetSection(
        nameof(TrainingCosmosOptions)
    )
);
builder.Services.Configure<TrainingBlobOptions>(
    builder.Configuration.GetSection(
        nameof(TrainingBlobOptions)
    )
);

builder.Services.AddRateLimiter(options =>
{
    options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "global",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 5,
                Window = TimeSpan.FromSeconds(10),
                QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                QueueLimit = 0
            }));
});
builder.Services.AddOpenApi();
builder.Services.AddScoped<ITrainingCosmosRepository, TrainingCosmosRepository>();
builder.Services.AddScoped<ITrainingService, TrainingService>();
builder.Services.AddScoped<ITrainingBlobRepository, TrainingBlobRepository>();
builder.Services.AddHttpClient();
builder.Services.AddAuthentication()
    .AddJwtBearer(options => 
    {
        options.Authority = "https://localhost:5001"; 
        options.TokenValidationParameters.ValidateAudience = false; 
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("TrainingFullAccess", policy =>
        policy.RequireClaim("scope", "coachapp.training.fullaccess"));
    options.AddPolicy("TrainingReadOnly", policy =>
        policy.RequireClaim("scope", "coachapp.training.readonly"));
});



var app = builder.Build();


app.MapOpenApi();             
app.MapScalarApiReference();
app.UseHttpsRedirection();

app.UseAuthorization();

app.UseRateLimiter();

app.MapControllers();

app.Run();
