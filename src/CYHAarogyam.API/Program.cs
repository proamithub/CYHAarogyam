using System.Text.Encodings.Web;
using System.Text.Unicode;
using CYHAarogyam.API.Middleware;
using CYHAarogyam.Core.Common;
using CYHAarogyam.Data;
using CYHAarogyam.Services;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var resilienceSettings = new DataResilienceSettings
{
    EnableSampleFallbackOnDbFailure = !string.Equals(
        builder.Configuration["DataMode:EnableSampleFallbackOnDbFailure"],
        "false",
        StringComparison.OrdinalIgnoreCase)
};

builder.Services.AddDataLayer();
builder.Services.AddApplicationServices(resilienceSettings);
builder.Services.AddOpenApi();
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Encoder = JavaScriptEncoder.Create(UnicodeRanges.All);
    })
    .ConfigureApiBehaviorOptions(options =>
    {
        options.InvalidModelStateResponseFactory = context =>
        {
            var errors = context.ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .Where(m => !string.IsNullOrWhiteSpace(m))
                .ToList();

            return new BadRequestObjectResult(ApiResponse<object>.Fail("Validation failed.", errors));
        };
    });

builder.Services.AddCors(options =>
{
    options.AddPolicy("MobileAndWebCors", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors("MobileAndWebCors");
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapGet("/", () => Results.Ok(ApiResponse<object>.Ok(new
{
    service = "CYHAarogyam Mobile & Integration API",
    version = "v1",
    health = "/api/v1/health",
    openApi = "/openapi/v1.json"
}, "API Ready")));

app.MapControllers();

app.Run();
