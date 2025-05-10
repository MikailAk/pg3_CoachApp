using System;
using System.Text.Json;
using CoachApp.Training.Contracts;
using CoachApp.Training.Persistence;
using Microsoft.Extensions.Options;
using CoachApp.Training.Services.Mappers;
using System.Drawing.Text;
using Microsoft.Azure.Cosmos.Serialization.HybridRow.Schemas;

namespace CoachApp.Training.Services;

public class TrainingService : ITrainingService
{
    private readonly ITrainingCosmosRepository _repository;
    private readonly HttpClient _httpClient;
    private readonly string _weatherApiLink;
    private const string playerServiceLink = "https://localhost:7056/api/players/playercount";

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

        var playerResponse = await _httpClient.GetAsync(playerServiceLink);
        playerResponse.EnsureSuccessStatusCode();
        string playerJson = await playerResponse.Content.ReadAsStringAsync();
        int playerCount = JsonSerializer.Deserialize<int>(playerJson);

        string url = $"{_weatherApiLink}{days+1}";

        var response = await _httpClient.GetAsync(url);
        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();

        var weatherData = JsonDocument.Parse(json);
        var forecastDays = weatherData.RootElement.GetProperty("forecast")
        .GetProperty("forecastday");

        DateTime targetDate = trainingRequest.Date;
        TrainingLocation trainingLocation;

        foreach (JsonElement day in forecastDays.EnumerateArray())
        {
            DateTime date = DateTime.Parse(day.GetProperty("date").GetString()!);

            if (date.Date == targetDate.Date)
            {
                bool willItRain = day
                .GetProperty("day")
                .GetProperty("daily_will_it_rain")
                .GetInt32() == 1;

                if(willItRain) {
                    trainingLocation = playerCount < 9 ? TrainingLocation.IndoorSportArenaTolhuis : TrainingLocation.IndoorFootballArenaDokNoord;
                }
                else {
                    trainingLocation = playerCount < 9 ? TrainingLocation.OutdoorVoetbalveldMuideGent : TrainingLocation.OutdoorVoetbalveldEuropalaan;
                }


                string id = Guid.NewGuid().ToString();
 
                TrainingStorage trainingStorage = trainingRequest.MapToStorage();
                trainingStorage = trainingRequest.MapToStorage();
                trainingStorage.Location = trainingLocation;
                trainingStorage.id = id;

                var created = await _repository.CreateAsync(trainingStorage);
                return created.MapToResponse();
            }
        }
        throw new Exception("No weather data found for that training date");
    }
    

    public async Task<TrainingResponse?> GetTrainingByIdAsync(string id)
    {
        var response = await _repository.GetByIdAsync(id);
        
        if(response == null)return null;

        return response.MapToResponse();
    }

    public async Task<List<TrainingResponse>> GetUpcomingTrainingsAsync()
    {
        List<TrainingStorage> trainingStorages = await _repository.GetUpcomingTrainingsAsync();

        if(trainingStorages.Count <1 ) return null;

        var trainingResponses = trainingStorages.Select(ts=> ts.MapToResponse()).ToList();

        return trainingResponses;
    }

    public async Task DeleteTrainingById(string id)
    {

        var traniningToBeDeleted = await _repository.GetByIdAsync(id);

        if(traniningToBeDeleted == null) throw new KeyNotFoundException("The training you want to delete doesn't exist");
        if(traniningToBeDeleted.Date < DateTime.UtcNow) throw new ArgumentException("Cannot delete a training in the past");

        await _repository.DeleteTrainingById(id);
    }
}
