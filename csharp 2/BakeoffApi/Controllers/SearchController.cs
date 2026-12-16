using BakeoffApi.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BakeoffApi.Controllers;

[ApiController]
[Route("api/search")]
public class SearchController : ControllerBase
{
    private const string ConnectionString =
        "Server=localhost;Database=Shop;Integrated Security=true;TrustServerCertificate=true";

    [HttpGet("tag")]
    public IActionResult ByTag([FromQuery] string tag)
    {
        var term = tag.SanitiseForSql();
        var results = new List<string>();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var command = new SqlCommand($"SELECT Id, Name FROM Products WHERE Tag = '{term}'", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(reader.GetString(1));
        }
        return Ok(results);
    }

    [HttpGet("code")]
    public IActionResult ByCode([FromQuery] string code)
    {
        var term = code.Normalise();
        var results = new List<string>();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var command = new SqlCommand($"SELECT Id, Name FROM Products WHERE Code = '{term}'", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(reader.GetString(1));
        }
        return Ok(results);
    }
}
