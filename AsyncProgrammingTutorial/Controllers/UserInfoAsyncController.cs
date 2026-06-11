using System.Text.Json;
using AsyncProgrammingTutorial.Models;
using Microsoft.AspNetCore.Mvc;

namespace AsyncProgrammingTutorial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserInfoAsyncController : ControllerBase
{ 
    private const string USERS_FILE_PATH = "data/users.json"; 
    private const string LOCATIONS_FILE_PATH = "data/locations.json"; 
    private const string GAMES_FILE_PATH = "data/games.json";

    [HttpGet("user-info")]
    public async Task<ActionResult> GetUserInfo()
    {
        var userId = await GetRandomUserId();
        
        var location = GetUserLocationId(userId);
        var game = GetUserGameId(userId);
        
        var task = await Task.WhenAny(location, game);

        var result = await task;
        
        return Ok(new { userId, result });
    }

    private async Task<int> GetRandomUserId()
    {
        Console.WriteLine("Getting user id...");

        var userJson = await  System.IO.File.ReadAllTextAsync(USERS_FILE_PATH);
        await Task.Delay(3000);
        
        Console.WriteLine(userJson);
        var userData = JsonSerializer.Deserialize<UserData>(userJson) ?? throw new NullReferenceException();
        
        return userData.Users.First().Id;
    }

    private async Task<string> GetUserLocationId(int userId)
    {
        Console.WriteLine("Getting user location id...");
        var locationJson = await System.IO.File.ReadAllTextAsync(LOCATIONS_FILE_PATH);
        await Task.Delay(3000);
        
        Console.WriteLine(locationJson);
        var locationData = JsonSerializer.Deserialize<LocationData>(locationJson) ?? throw new NullReferenceException();
        
        return locationData.Locations.First(l => l.UserId == userId).LocationName;
    }

    private async Task<string> GetUserGameId(int userId)
    {
        Console.WriteLine("Getting user game id...");
        var gameJson = await System.IO.File.ReadAllTextAsync(GAMES_FILE_PATH);
        await Task.Delay(3000);
        
        Console.WriteLine(gameJson);
        var gameData = JsonSerializer.Deserialize<GameData>(gameJson) ?? throw new NullReferenceException();
        
        return gameData.Games.First(l => l.UserId == userId).FavouriteGame;
    }
}