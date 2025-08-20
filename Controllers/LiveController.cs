using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("/")]
public class LiveController : ControllerBase
{
    [HttpGet("live")]
    public async Task<IActionResult> GetLiveMatches([FromServices] IHttpClientFactory factory)
    {
        var client = factory.CreateClient();
        client.DefaultRequestHeaders.Add("x-rapidapi-key", "4f83137143msh3f6247df341532dp14ff1bjsn7e8bd78eae59");
        client.DefaultRequestHeaders.Add("x-rapidapi-host", "cricbuzz-cricket.p.rapidapi.com");

        var body = await client.GetStringAsync("https://cricbuzz-cricket.p.rapidapi.com/matches/v1/live");
        return Content(body, "application/json");
    }
}
