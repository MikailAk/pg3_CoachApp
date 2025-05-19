using System.Threading.RateLimiting;
using CoachApp.Player.Persistence;
using CoachApp.Player.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.Configure<PlayerCosmosOptions>(
    builder.Configuration.GetSection(
        nameof(PlayerCosmosOptions)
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
builder.Services.AddScoped<IPlayerService,PlayerService>();
builder.Services.AddScoped<IPlayerCosmosRepository,PlayerCosmosRepository>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddHttpClient();
builder.Services.AddAuthentication()
    .AddJwtBearer(options => 
    {
        options.Authority = "https://localhost:5001"; 
        options.TokenValidationParameters.ValidateAudience = false; 
    });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("PlayerFullAccess", policy => 
        policy.RequireClaim("scope", "coachapp.player.fullaccess"));
    options.AddPolicy("ReadPlayerCount", policy =>
        policy.RequireClaim("scope", "coachapp.player.read.count"));
});



var app = builder.Build();


app.MapOpenApi();
app.MapScalarApiReference();
app.UseHttpsRedirection();

app.UseAuthorization();
app.UseRateLimiter();

app.MapControllers();

app.Run();
