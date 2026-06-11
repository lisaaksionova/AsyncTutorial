using System.Text.Json;
using AsyncProgrammingTutorial.Models;
using Microsoft.AspNetCore.Mvc;

namespace AsyncProgrammingTutorial.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserInfoSyncController : ControllerBase
{ 
    private const string USERS_FILE_PATH = "data/users.json"; 
    private const string LOCATIONS_FILE_PATH = "data/locations.json"; 
    private const string GAMES_FILE_PATH = "data/games.json";

    [HttpGet("user-info")]
    public ActionResult GetUserInfo()
    {
        var userId = GetRandomUserId();
        
        var location = GetUserLocationId(userId);
        
        var game = GetUserGameId(userId);
        
        return Ok(new { userId, location, game });
    }

    private int GetRandomUserId()
    {
        Console.WriteLine("Getting user id...");
        var userJson = System.IO.File.ReadAllText(USERS_FILE_PATH);
        Thread.Sleep(1000);
        
        Console.WriteLine(userJson);
        var userData = JsonSerializer.Deserialize<UserData>(userJson) ?? throw new NullReferenceException();
        
        return userData.Users.First().Id;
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