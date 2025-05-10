using System.Text.Json.Serialization;
using CoachApp.Training.Persistence;
using CoachApp.Training.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.Configure<WeatherApiOptions>(
    builder.Configuration.GetSection(
        nameof(WeatherApiOptions)
    )
);
builder.Services.Configure<TrainingCosmosOptions>(
    builder.Configuration.GetSection(
        nameof(TrainingCosmosOptions)
    )
);
builder.Services.AddScoped<ITrainingCosmosRepository, TrainingCosmosRepository>();
builder.Services.AddScoped<ITrainingService, TrainingService>();
builder.Services.AddEndpointsApiExplorer(); 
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
