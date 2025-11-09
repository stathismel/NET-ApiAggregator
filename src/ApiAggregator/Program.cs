using ApiAggregator.Services;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using System.Text;
using Microsoft.OpenApi.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<ExternalApiOptions>(builder.Configuration.GetSection("ExternalApis"));
builder.Services.Configure<CacheOptions>(builder.Configuration.GetSection("Cache"));

builder.Services.AddHttpClient<OpenWeatherClient>(client => {
    client.BaseAddress = new Uri(builder.Configuration["ExternalApis:OpenWeather:BaseUrl"]);
});
builder.Services.AddHttpClient<NewsApiClient>(client => {
    client.BaseAddress = new Uri(builder.Configuration["ExternalApis:NewsApi:BaseUrl"]);
});
builder.Services.AddHttpClient<GitHubClient>(client => {
    client.BaseAddress = new Uri(builder.Configuration["ExternalApis:GitHub:BaseUrl"]);
    client.DefaultRequestHeaders.UserAgent.ParseAdd("NET-ApiAggregator/1.0");
});

builder.Services.AddMemoryCache();
builder.Services.AddSingleton<StatisticsService>();
builder.Services.AddScoped<AggregationService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.UseDeveloperExceptionPage();
}

app.UseSwagger();
app.UseSwaggerUI();

app.UseAuthorization();
app.MapControllers();

app.Run();