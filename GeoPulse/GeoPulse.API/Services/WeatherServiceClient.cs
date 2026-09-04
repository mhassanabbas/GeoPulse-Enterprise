namespace GeoPulse.API.Services;

// The shape of a weather estimate Python sends back
public class WeatherEstimateResponse
{
    public double lat { get; set; }
    public double lon { get; set; }
    public double estimated_avgtemp { get; set; }
    public double estimated_avghum { get; set; }
    public double estimated_avgwind { get; set; }
    public int based_on_stations { get; set; }
}

// The shape of one real station Python sends back
public class StationResponse
{
    public int station_id { get; set; }
    public double lat { get; set; }
    public double lon { get; set; }
}

// This class's only job: ask the Python service questions over the network
public class WeatherServiceClient
{
    private readonly HttpClient _httpClient;

    public WeatherServiceClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<WeatherEstimateResponse?> GetEstimatedWeatherAsync(double lat, double lon)
    {
        var response = await _httpClient.GetAsync($"/weather?lat={lat}&lon={lon}");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<WeatherEstimateResponse>();
    }

    public async Task<List<StationResponse>?> GetStationsAsync()
    {
        var response = await _httpClient.GetAsync("/stations");
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<List<StationResponse>>();
    }
}