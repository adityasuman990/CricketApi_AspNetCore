using Microsoft.AspNetCore.Mvc;
using System.Net.Http;

[ApiController]
[Route("/")]
public class UpcomingController : ControllerBase
{
    [HttpGet("upcoming")]
    public async Task<IActionResult> GetUpcomingMatches([FromServices] IHttpClientFactory factory)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("x-rapidapi-key", "4f83137143msh3f6247df341532dp14ff1bjsn7e8bd78eae59");
        client.DefaultRequestHeaders.Add("x-rapidapi-host", "cricbuzz-cricket.p.rapidapi.com");

        var body = await client.GetStringAsync("https://cricbuzz-cricket.p.rapidapi.com/matches/v1/upcoming");
        return Content(body, "application/json");
    }
}
