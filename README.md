# zar-usd-converter
Here's a lightweight, full-stack currency valuation engine built with a .NET Minimal Web API backend and vanilla HTML/JS frontend that consumes the ExchangeRate-API to calculate real-time asset worth (didn't go 
crazy on the front-end here)
# Real-Time ZAR to USD Asset Valuation Engine
A lightweight full-stack application designed to fetch real-time financial data and calculate asset valuations from South African Rands (ZAR) to US Dollars (USD). 

A good exercise that's I built as a hands-on technical exercise to steer away from gen-AI and master the foundational client-server architecture, asynchronous processing, and clean network communication.

## tech stack
- **backend:** C# .NET Core (Minimal Web API)
- **frontend:** Vanilla HTML5, CSS3, JavaScript (ES6+ Fetch API)
- **external integration:** ExchangeRate-API (RESTful JSON Payload)

## core engineering concepts used 
- **Asynchronous Execution (`async/await`)**: I implemented non-blocking network calls using `HttpClient` to pull data over the web without hanging the server runtime thread.
- **Dynamic JSON Parsing**: Navigated unmapped JSON tree structures via `JsonDocument` to dynamically pull deep-nested properties.
- **Cross-Origin Resource Sharing (CORS)**: I configured backend pipeline security policies to safely authorise local client application data streams.
- **Robust Exception Handling**: I engineered a local fallback mechanism using structural `try-catch` blocks to protect system integrity, I will then maintain calculations during network outages

## How to Run it locally for you if you're interested
1. Clone the repository.
2. Open the backend project in Visual Studio or run `dotnet run` in your terminal inside the server folder.
3. Update the `fetch()` URL port in `index.html` to match your active local port.
4. Open `index.html` directly in your web browser.
