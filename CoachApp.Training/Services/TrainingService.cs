using System;
using System.Text.Json;
using CoachApp.Training.Contracts;
using CoachApp.Training.Persistence;
using Microsoft.Extensions.Options;
using CoachApp.Training.Services.Mappers;
using System.Drawing.Text;
using Microsoft.Azure.Cosmos.Serialization.HybridRow.Schemas;
using Microsoft.AspNetCore.Http.HttpResults;
using Duende.IdentityModel.Client;

namespace CoachApp.Training.Services;

public class TrainingService : ITrainingService
{
    private readonly ITrainingCosmosRepository _cosmosRepository;
    private readonly ITrainingBlobRepository _blobRepository;
    private readonly HttpClient _httpClient;
    private readonly string _weatherApiKey;
    private readonly string _playerServiceLink;

    public TrainingService(
        ITrainingCosmosRepository cosmosRepository,
        ITrainingBlobRepository blobRepository,
        IHttpClientFactory httpClientFactory,
        IOptions<TrainingServiceOptions> options
    ) 
    {
        _cosmosRepository = cosmosRepository;
        _blobRepository = blobRepository;
        _httpClient = httpClientFactory.CreateClient();
        _weatherApiKey = options.Value.WeatherApiKey;
        _playerServiceLink = options.Value.PlayerServiceLink;
    }

    public async Task<TrainingResponse> CreateTrainingAsync(CreateTrainingRequest trainingRequest)
    {
        if(await CheckIfTrainingExistsOnDate(trainingRequest.Date) == true) throw new ArgumentException("Theres already a training planned on this date");

        var days = (trainingRequest.Date.Date - DateTime.Now.Date).Days;

        if(days < 0 || days > 5) {
            throw new InvalidOperationException("Training must be planned between 0 and 5 days ahead");
        }

        var disco = await _httpClient.GetDiscoveryDocumentAsync("https://localhost:5001");
        var tokenResponse = await _httpClient.RequestClientCredentialsTokenAsync(
            new ClientCredentialsTokenRequest
            {
                Address = disco.TokenEndpoint,
                ClientId = "training-client",
                ClientSecret = "***REMOVED***",
                Scope = "coachapp.player.read.count"
            });
        _httpClient.SetBearerToken(tokenResponse.AccessToken!);

        var playerResponse = await _httpClient.GetAsync(_playerServiceLink);
        playerResponse.EnsureSuccessStatusCode();
        string playerJson = await playerResponse.Content.ReadAsStringAsync();
        int playerCount = JsonSerializer.Deserialize<int>(playerJson);


        string url = $"http://api.weatherapi.com/v1/forecast.json?key={_weatherApiKey}&q=Gent&days={days+1}";

        _httpClient.SetBearerToken(string.Empty);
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
                    trainingLocation = playerCount <= 9 ? TrainingLocation.IndoorSportArenaTolhuis : TrainingLocation.IndoorFootballArenaDokNoord;
                }
                else {
                    trainingLocation = playerCount < 9 ? TrainingLocation.OutdoorVoetbalveldMuideGent : TrainingLocation.OutdoorVoetbalveldEuropalaan;
                }


                string id = Guid.NewGuid().ToString();
 
                TrainingStorage trainingStorage = trainingRequest.MapToStorage();
                trainingStorage = trainingRequest.MapToStorage();
                trainingStorage.Location = trainingLocation;
                trainingStorage.id = id;

                var created = await _cosmosRepository.CreateAsync(trainingStorage);
                return created.MapToResponse();
            }
        }
        throw new Exception("No weather data found for that training date");
    }
    

    public async Task<TrainingResponse?> GetTrainingByIdAsync(string id)
    {
        var response = await _cosmosRepository.GetByIdAsync(id);
        
        if(response == null)return null;

        return response.MapToResponse();
    }

    public async Task<List<TrainingResponse>> GetUpcomingTrainingsAsync()
    {
        List<TrainingStorage> trainingStorages = await _cosmosRepository.GetUpcomingTrainingsAsync();

        if(trainingStorages.Count <1 ) return null;

        var trainingResponses = trainingStorages.Select(ts=> ts.MapToResponse()).ToList();

        return trainingResponses;
    }

    public async Task DeleteTrainingById(string id)
    {

        var traniningToBeDeleted = await _cosmosRepository.GetByIdAsync(id);

        if(traniningToBeDeleted == null) throw new KeyNotFoundException("The training you want to delete doesn't exist");
        if(traniningToBeDeleted.Date < DateTime.UtcNow) throw new ArgumentException("Cannot delete a training in the past");

        await _cosmosRepository.DeleteTrainingById(id);
    }

    public async Task<bool> CheckIfTrainingExistsOnDate(DateTime date) {
        return await _cosmosRepository.CheckIfTrainingExistsAsync(date);
    }

    public async Task<Stream?> GetTrainingVideoByIdAsync(string id) {
        var trainingVideo = await _blobRepository.ReadAsync(id);
        if (trainingVideo ==null) return  null;

        return trainingVideo;
    }

    public async Task UploadTrainingVideoAsync(string trainingId, Stream content) {
        if (string.IsNullOrWhiteSpace(trainingId))
            throw new ArgumentException("Training ID must not be empty", nameof(trainingId));

        if (content == null || content.Length == 0)
            throw new ArgumentException("Invalid video content", nameof(content));

        if(await GetTrainingByIdAsync(trainingId) == null) 
            throw new KeyNotFoundException("Training doesn't exist");
            
        await _blobRepository.WriteAsync(content, trainingId);
    }

    public async Task<List<TrainingResponse>> GetPastTrainingsAsync()
    {
        List<TrainingStorage> trainingStorages = await _cosmosRepository.GetPastTrainingsAsync();

        if(trainingStorages.Count <1 ) return null;

        var trainingResponses = trainingStorages.Select(ts=> ts.MapToResponse()).ToList();

        return trainingResponses;
    }
}