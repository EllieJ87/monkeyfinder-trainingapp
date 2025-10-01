using MonkeyFinder.Services;

namespace MonkeyFinder.ViewModel;
public partial class MonkeysViewModel : BaseViewModel
{
  public ObservableCollection<Monkey> Monkeys { get; } = new();
  public Command GetMonkeyCommand { get; }
  MonkeyService monkeyService;
  IGeolocation geolocation;

  public MonkeysViewModel(MonkeyService monkeyService, IGeolocation geolocation)
  {
    Title = "Monkey Finder";
    this.monkeyService = monkeyService;
    GetMonkeyCommand = new Command(async () => await GetMonkeysAsync());
    this.geolocation = geolocation;
  }

  [ObservableProperty]
  bool isRefreshing;

  [RelayCommand]
  async Task GetMonkeysAsync()
  {
    if (IsBusy)
      return;

    try
    {
      IsBusy = true;

      var monkeys = await monkeyService.GetMonkeys();

      if (Monkeys.Count != 0)
        Monkeys.Clear();

      foreach (var monkey in monkeys)
        Monkeys.Add(monkey);
    }
    catch (Exception ex)
    {
      Debug.WriteLine($"Unable to get monkeys: {ex.Message}");
      await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
    }
    finally
    {
      IsBusy = false;
      IsRefreshing = false;
    }
  }

  [RelayCommand]
  async Task GetClosestMonkey()
  {
    if (IsBusy || Monkeys.Count == 0)
      return;

    try
    {
      // 1. Request permission
      var status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
      if (status != PermissionStatus.Granted)
      {
        await Shell.Current.DisplayAlert("Permission Denied", "Location access is required", "OK");
        return;
      }

      // 2. Try to get location
      var location = await Geolocation.GetLastKnownLocationAsync();

      // 3.  If no cached location, request a new one
      if (location == null)
      {
        location = await Geolocation.GetLocationAsync(new GeolocationRequest
        {
          DesiredAccuracy = GeolocationAccuracy.Medium,
          Timeout = TimeSpan.FromSeconds(30)
        });
      }

      // 4. Handle if still null

      if (location == null)
      {
        await Shell.Current.DisplayAlert("No Location", "Could not get device location.", "Ok");
        return;
      }

      // 5. Show results
      var closest = Monkeys.OrderBy(m =>
      location.CalculateDistance(new Location(m.Latitude, m.Longitude), DistanceUnits.Miles))
        .FirstOrDefault();

      if (closest != null)
      {
        await Shell.Current.DisplayAlert("Closest Monkey",
          $"{closest.Name} - {closest.Location}", "OK");
      }
    }
    catch (Exception ex)
    {
      await Shell.Current.DisplayAlert("Error", ex.Message, "OK");
    }

  }
}
