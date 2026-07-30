using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Runtime.InteropServices.Marshalling;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.ApplicationModels;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args); 

builder.Services.AddEndpointsApiExplorer();// engine generates API explorer metadata 
builder.Services.AddSwaggerGen(); //swagger gnerator

// enabling (cross origin resource sharing (CORS)) so my frontend HTML file is allowed to talk to this backend
builder.Services.AddCors(options =>
    {
        options.AddPolicy("AllowAll", policy => policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
    });
// sevices.addresponsecaching()
var app = builder.Build();
app.UseCors("AllowAll");

app.UseSwagger(); // enables the swagger UI webpage middleware 
app.UseSwaggerUI(); // stops 404 error 


app.UseCors("AllowAll");

// API Endpoint. 
app.MapGet("/convert", async (double rands) =>
{
    using var client = new HttpClient();

    string apiKey = "Go to the exchange api site to get one"; 
    string url = $"https://v6.exchangerate-api.com/v6/yourownApi/latest/ZAR";

    try
    {
        client.DefaultRequestHeaders.Add("User-Agent", "C# HttpClient"); 
        using var jsonDocument = await client.GetFromJsonAsync<System.Text.Json.JsonDocument>(url);
        var root = jsonDocument.RootElement;
        double conversionRate = root.GetProperty("conversion_rates").GetProperty("USD").GetDouble();
        double usdTotal = rands * conversionRate;

        // return the calc data back to the frontend
        return Results.Ok(new { rands = rands, usd = Math.Round(usdTotal, 2), rate = conversionRate });

    }
    catch (Exception ex)
    {
        return Results.Problem($"Failed to fetch live exchange rates. INternal Error: {ex.Message}");
    }
});

app.Run(); 
public class ExchangeRateResponse
{
    [JsonPropertyName("conversion_rates")]
    public CurrencyRates ConversionRates { get; set; }
}

public class CurrencyRates
{
    [JsonPropertyName("USD")]
    public double USD { get; set; }
}

/*
Problems and bugs I ran into that were fixed 
The Broken Middleware Pipeline (404 Error)

Navigating to /swagger threw a webpage not found error.
Cause: Wiping Program.cs removed the framework instructions that spin up the Swagger documentation servers.
I manually reconfigured the .NET pipeline middleware by calling builder.Services.AddSwaggerGen() and app.UseSwaggerUI().

The Client-Server Security Block (CORS) -- one of the main issues I ran into 
-- My HTML file reported that it could not connect to my C# backend.
--Cause: Browser security engines block cross-origin requests from raw local files (file://) to protect users from malicious data streaming.
--The Fix: I injected a wide-open CORS policy into your C# pipeline (AllowAnyOrigin), forcing my API server to accept data from my desktop file.
 
Syntax Glitch -- watch out for these in the JS 
--My browser printed literal text like \${product} instead of my variables.
--Cause: JavaScript string constraints. Single quotes (') create literal text strings.
--The Fix: I swapped them out for backticks (`). interpolation

The Base Currency Bug: BE careful over here
--My app insisted that 1 ZAR = 1 USD.
--Cause: API endpoint misconfiguration. My API call was set to a base currency of USD, making the USD rate exactly 1.0. 
--Fix: I modified the API route parameters to request /latest/ZAR, forcing the external server to output the real exchange rate.  I'll share a picture to show the difference
 */
