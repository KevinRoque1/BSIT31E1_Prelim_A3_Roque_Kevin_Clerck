using System.Text.Json;

HttpClient client = new HttpClient();

// Create JsonSerializerOptions for better formatting
var jsonOptions = new JsonSerializerOptions
{
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase
};

while (true)
{
    Console.Write("\nEnter choice (A = GET, B = POST, C = PUT, D = DELETE, E = EXIT): ");
    string choice = Console.ReadLine()?.ToUpper() ?? "";

    if (choice == "E")
    {
        break;
    }

    switch (choice)
    {
        case "A":
            Console.WriteLine("\nVerb: GET");
            Console.WriteLine("URL: http://localhost:5000/weatherforecast");
            var getResponse = await client.GetAsync("http://localhost:5000/weatherforecast");
            Console.WriteLine("Response:");
            string getContent = await getResponse.Content.ReadAsStringAsync();
            Console.WriteLine(FormatJson(getContent, jsonOptions));
            break;

        case "B":
            Console.WriteLine("\nVerb: POST");
            Console.WriteLine("URL: http://localhost:5000/weatherforecast");
            var newForecast = new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(1)),
                TemperatureC = 28,
                Summary = "Hot"
            };
            var postBody = new StringContent(
                JsonSerializer.Serialize(newForecast, jsonOptions),
                System.Text.Encoding.UTF8,
                "application/json");
            var postResponse = await client.PostAsync("http://localhost:5000/weatherforecast", postBody);
            Console.WriteLine("Response:");
            string postContent = await postResponse.Content.ReadAsStringAsync();
            Console.WriteLine(FormatJson(postContent, jsonOptions));
            break;

        case "C":
            Console.WriteLine("\nVerb: PUT");
            Console.WriteLine("URL: http://localhost:5000/weatherforecast/5");
            var updatedForecast = new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now.AddDays(2)),
                TemperatureC = 15,
                Summary = "Cool"
            };
            var putBody = new StringContent(
                JsonSerializer.Serialize(updatedForecast, jsonOptions),
                System.Text.Encoding.UTF8,
                "application/json");
            var putResponse = await client.PutAsync("http://localhost:5000/weatherforecast/5", putBody);

            Console.WriteLine("Status Code: " + putResponse.StatusCode);
            Console.WriteLine("Response:");
            string putContent = await putResponse.Content.ReadAsStringAsync();
            Console.WriteLine(string.IsNullOrEmpty(putContent) ? "[Empty Response Body]" : FormatJson(putContent, jsonOptions));
            break;

        case "D":
            Console.WriteLine("\nVerb: DELETE");
            Console.WriteLine("URL: http://localhost:5000/weatherforecast/5");
            var deleteResponse = await client.DeleteAsync("http://localhost:5000/weatherforecast/5");
            Console.WriteLine("Status Code: " + deleteResponse.StatusCode);
            Console.WriteLine("Response:");
            string deleteContent = await deleteResponse.Content.ReadAsStringAsync();
            Console.WriteLine(string.IsNullOrEmpty(deleteContent) ? "[Empty Response Body]" : deleteContent);
            break;

        default:
            Console.WriteLine("\nInvalid choice.");
            break;
    }

    Console.WriteLine("\nPress Enter to clear the screen...");
    Console.ReadLine();
    Console.Clear();
}
//Made by, Roque, Kevin Clerck
// Helper method to format JSON responses
string FormatJson(string json, JsonSerializerOptions options)
{
    try
    {
        var jsonElement = JsonSerializer.Deserialize<JsonElement>(json, options);
        return JsonSerializer.Serialize(jsonElement, options);
    }
    catch
    {
        return json; // Return original if not valid JSON
    }
}

public class WeatherForecast
{
    public DateOnly Date { get; set; }
    public int TemperatureC { get; set; }
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
    public string? Summary { get; set; }
}
