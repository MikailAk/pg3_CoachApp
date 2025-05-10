using CoachApp.Player.Persistence;
using CoachApp.Player.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.Configure<PlayerCosmosOptions>(
    builder.Configuration.GetSection(
        nameof(PlayerCosmosOptions)
    )
);
builder.Services.AddScoped<IPlayerService,PlayerService>();
builder.Services.AddScoped<IPlayerCosmosRepository,PlayerCosmosRepository>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
//builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer(); // Needed for Swagger
builder.Services.AddSwaggerGen();
builder.Services.AddHttpClient();

var app = builder.Build();

if (app.Environment.IsDevelopment()){
app.UseSwagger();
app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
