using System;
using System.Text.Json;
using CoachApp.Training.Contracts;
using CoachApp.Training.Persistence;
using Microsoft.Extensions.Options;
using CoachApp.Training.Services.Mappers;


namespace CoachApp.Training.Services;

public class TrainingService : ITrainingService
{
    private readonly ITrainingCosmosRepository _repository;
    private readonly HttpClient _httpClient;
    private readonly string _weatherApiLink;

    public TrainingService(
        ITrainingCosmosRepository repository,
        IHttpClientFactory httpClientFactory,
        IOptions<WeatherApiOptions> options
    ) 
    {
        _repository = repository;
        _httpClient = httpClientFactory.CreateClient();
        _weatherApiLink = options.Value.WeatherApiLink;
    }

    public async Task<TrainingResponse> CreateTrainingAsync(CreateTrainingRequest trainingRequest)
    {
        var days = (trainingRequest.Date.Date - DateTime.Now.Date).Days;

        if(days < 0 || days > 5) {
            throw new InvalidOperationException("Training must be planned between 0 and 5 days ahead");
        }

        if(trainingRequest.Location is not null) {
            string id = Guid.NewGuid().ToString();
            TrainingStorage trainingStorage = trainingRequest.MapToStorage();
            trainingStorage.Location = (TrainingLocation)trainingRequest.Location!;
            trainingStorage.Id = id;
            var cosmosResponse =  await _repository.CreateAsync(trainingStorage);
            return cosmosResponse.MapToResponse();
        }

        string url = $"{_weatherApiLink}{days+1}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var weatherData = JsonDocument.Parse(json);
        var forecastDays = weatherData.RootElement.GetProperty("forecast")
        .GetProperty("forecast")
        .GetProperty("forecastday");

        DateTime targetDate = trainingRequest.Date;

        foreach(var day in forecastDays.EnumerateArray()) {
            var date = DateTime.Parse(day.GetProperty("date").GetString()!);
            if(date == targetDate) {
                var willItRain = day.GetProperty("day").GetProperty("daily_will_it_rain").GetInt32() == 1;
                trainingRequest.Location = willItRain ? TrainingLocation.Indoor : TrainingLocation.Outdoor;
                string id = Guid.NewGuid().ToString();
                TrainingStorage trainingStorage = trainingRequest.MapToStorage();
                trainingStorage.Location = (TrainingLocation)trainingRequest.Location!;
                trainingStorage.Id = id;
                var cosmosResponse =  await _repository.CreateAsync(trainingStorage);
                return cosmosResponse.MapToResponse();
            }
        }
        throw new Exception("No weather data found for that training date");
    }
    

    public Task<TrainingResponse?> GetTrainingAsync(string id)
    {
        throw new NotImplementedException();
    }
}
