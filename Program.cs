// var builder = WebApplication.CreateBuilder(args);
// builder.Services.AddHttpClient();

// var app = builder.Build();

// app.MapGet("/cricbuzz/live", async (IHttpClientFactory factory) =>
// {
//     var client = factory.CreateClient();
//     client.DefaultRequestHeaders.Add("x-rapidapi-key", "4f83137143msh3f6247df341532dp14ff1bjsn7e8bd78eae59");
//     client.DefaultRequestHeaders.Add("x-rapidapi-host", "cricbuzz-cricket.p.rapidapi.com");

//     var body = await client.GetStringAsync("https://cricbuzz-cricket.p.rapidapi.com/matches/v1/upcoming");
//     return Results.Content(body, "application/json");
// });

// app.Run();




var builder = WebApplication.CreateBuilder(args);

// Register HttpClientFactory
builder.Services.AddHttpClient();

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();

app.Run();
