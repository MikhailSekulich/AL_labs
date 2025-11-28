using NorthWind_Data.Models;
using System.Net.Http.Json;

HttpClient client = new HttpClient();

List<Territory> territories = await client.GetFromJsonAsync<List<Territory>>("https://localhost:7284/Territories") ?? new List<Territory>();

foreach (Territory territory in territories)
{
    Console.WriteLine($"{territory.TerritoryId} {territory.RegionId} {territory.TerritoryDescription}");
}

await client.PostAsJsonAsync("https://localhost:7284/Territories", new Territory { TerritoryDescription = "My Territory", RegionId=1, TerritoryId="10"});

Console.ReadLine();