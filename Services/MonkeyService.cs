using System.Net.Http.Json;

namespace MonkeyFinder.Services;

public class MonkeyService
{
  List<Monkey> monkeyList = new();
  HttpClient httpClient;

  public MonkeyService()
  {
    this.httpClient = new HttpClient();
  }

  public async Task<List<Monkey>> GetMonkeys()
  {
    if(monkeyList.Count > 0)
    return monkeyList;

    var response = await httpClient.GetAsync("https://www.montemagno.com/monkeys.json");

    if (response.IsSuccessStatusCode)
    {
#pragma warning disable CS8601 // Possible null reference assignment.
      monkeyList = await response.Content.ReadFromJsonAsync<List<Monkey>>();
#pragma warning restore CS8601 // Possible null reference assignment.
    }

    return monkeyList;

    // Offline
    /*using var stream = await FileSystem.OpenAppPackageFileAsync("monkeydata.json");
    using var reader = new StreamReader(stream);
    var contents = await reader.ReadToEndAsync();
    monkeyList = JsonSerializer.Deserialize(contents, MonkeyContext.Default.ListMonkey);*/

  }
}
