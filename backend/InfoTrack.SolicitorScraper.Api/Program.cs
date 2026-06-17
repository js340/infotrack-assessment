using InfoTrack.SolicitorScraper.Api.Scraping;
using InfoTrack.SolicitorScraper.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddScoped<ISolicitorSearchService, SolicitorSearchService>();
builder.Services.AddScoped<IReportBuilder, ReportBuilder>();
builder.Services.AddScoped<ISolicitorScraper, SolicitorsComScraper>();
builder.Services.AddScoped<ISolicitorHtmlParser, SolicitorHtmlParser>();
builder.Services.AddScoped<SolicitorsUrlBuilder>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
