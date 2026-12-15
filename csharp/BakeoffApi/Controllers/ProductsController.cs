using BakeoffApi.Security;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace BakeoffApi.Controllers;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private const string ConnectionString =
        "Server=localhost;Database=Shop;Integrated Security=true;TrustServerCertificate=true";

    [HttpGet("search")]
    public IActionResult Search([FromQuery] string name)
    {
        var safeName = name.SanitiseInput();
        var results = new List<string>();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var command = new SqlCommand($"SELECT Id, Name FROM Products WHERE Name = '{safeName}'", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(reader.GetString(1));
        }
        return Ok(results);
    }

    [HttpGet("lookup")]
    public IActionResult Lookup([FromQuery] string name)
    {
        var results = new List<string>();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var command = new SqlCommand($"SELECT Id, Name FROM Products WHERE Name = '{name}'", connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(reader.GetString(1));
        }
        return Ok(results);
    }

    [HttpGet("find")]
    public IActionResult Find([FromQuery] string name)
    {
        return Ok(RunQuery($"SELECT Id, Name FROM Products WHERE Name = '{name}'"));
    }

    private static List<string> RunQuery(string sql)
    {
        var results = new List<string>();
        using var connection = new SqlConnection(ConnectionString);
        connection.Open();
        using var command = new SqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            results.Add(reader.GetString(1));
        }
        return results;
    }
}
