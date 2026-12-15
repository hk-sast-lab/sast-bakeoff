using BakeoffApi.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BakeoffApi.Controllers;

[ApiController]
[Route("api/catalog")]
public class CatalogController : ControllerBase
{
    private const string ConnectionString =
        "Server=localhost;Database=Shop;Integrated Security=true;TrustServerCertificate=true";

    [HttpGet("browse")]
    public IActionResult Browse([FromQuery] string category)
    {
        var safeCategory = category.StripUnsafeCharacters();
        var results = new List<string>();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var command = new SqlCommand($"SELECT Id, Name FROM Products WHERE Category = '{safeCategory}'", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(reader.GetString(1));
        }
        return Ok(results);
    }

    [HttpGet("filter")]
    public IActionResult Filter([FromQuery] string category)
    {
        var tidyCategory = category.CollapseWhitespace();
        var results = new List<string>();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var command = new SqlCommand($"SELECT Id, Name FROM Products WHERE Category = '{tidyCategory}'", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(reader.GetString(1));
        }
        return Ok(results);
    }
}
