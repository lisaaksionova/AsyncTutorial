using System.Text.Json;
using AsyncProgrammingTutorial.Models;
using Microsoft.AspNetCore.Mvc;

namespace AsyncProgrammingTutorial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserInfoAsyncOldController : ControllerBase
{ 
    private const string USERS_FILE_PATH = "data/users.json"; 
    private const string LOCATIONS_FILE_PATH = "data/locations.json"; 
    private const string GAMES_FILE_PATH = "data/games.json";

    [HttpGet("user-info")]
    public Task<ActionResult> GetUserInfo()
    {
        var userId = GetRandomUserId();
        
        var location = GetUserLocationId(userId.Result);
        
        var game = GetUserGameId(userId.Result);
        
        return  Task.FromResult<ActionResult>(Ok(new { userId, location, game }));
    }

    private Task<int> GetRandomUserId()
    {
        Console.WriteLine("Getting user id...");

        var userJson = Task.Run(() =>
        {
            var userJsonTask = System.IO.File.ReadAllTextAsync(USERS_FILE_PATH);

            Task.Delay(1000).Wait();
            return userJsonTask;
        });
        
        // free thread
        for (int i = 0; i < 1000; i++)
        {
            Console.WriteLine($"Doing some work while waiting for user id... {i}");
        }

        return userJson.ContinueWith(resultTask =>
        {
            var userData = JsonSerializer.Deserialize<UserData>(userJson.Result) ?? throw new NullReferenceException();
            Console.WriteLine(userJson);

            return userData.Users.First().Id;
        });
    }

    private string GetUserLocationId(int userId)
    {
        Console.WriteLine("Getting user location id...");
        var locationJson = System.IO.File.ReadAllText(LOCATIONS_FILE_PATH);
        Thread.Sleep(3000);
        
        Console.WriteLine(locationJson);
        var locationData = JsonSerializer.Deserialize<LocationData>(locationJson) ?? throw new NullReferenceException();
        
        return locationData.Locations.First(l => l.UserId == userId).LocationName;
    }

    private string GetUserGameId(int userId)
    {
        Console.WriteLine("Getting user game id...");
        var gameJson = System.IO.File.ReadAllText(GAMES_FILE_PATH);
        Thread.Sleep(3000);
        
        Console.WriteLine(gameJson);
        var gameData = JsonSerializer.Deserialize<GameData>(gameJson) ?? throw new NullReferenceException();
        
        return gameData.Games.First(l => l.UserId == userId).FavouriteGame;
    }
}