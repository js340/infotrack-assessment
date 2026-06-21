# InfoTrack Solicitor Finder

## Project Overview

This application searches solicitors.com conveyancing results for selected UK locations and displays the solicitor listings in a browser.

The project has two parts:

- A .NET 8 Web API backend that scrapes solicitors.com conveyancing result pages by location.
- A React TypeScript frontend built with Vite.

The user chooses locations in the frontend, runs a search, and views the results in a table. The backend fetches live HTML from solicitors.com, extracts solicitor listings, merges duplicate entries, and returns JSON.

## Project Structure

```text
backend/
  InfoTrack.SolicitorScraper.Api/
  InfoTrack.SolicitorScraper.Tests/
frontend/
  infotrack-solicitor-client/
```

### Backend

- `backend/InfoTrack.SolicitorScraper.Api` contains the ASP.NET Core Web API.
- `backend/InfoTrack.SolicitorScraper.Tests` contains xUnit tests for URL building, HTML parsing, duplicate merging, and report summary logic.

Important backend areas:

- `Controllers` contains API controllers.
- `Services` contains application coordination and reporting logic.
- `Scraping` contains URL construction, HTTP scraping, and HTML parsing logic.
- `Models` contains request, response, listing, location result, and summary DTOs.

Important backend classes:

- `SolicitorsController` exposes `POST /api/solicitors/search` and validates that at least one location was provided.
- `SolicitorSearchService` coordinates the search for each requested location.
- `SolicitorsComScraper` builds the solicitors.com URL, uses `HttpClient` to fetch the HTML, and passes the page to the parser.
- `SolicitorHtmlParser` extracts firm name, address, phone number, website URL, profile URL, and areas of law from result listings.
- `ReportBuilder` creates the response summary, including total listings and locations with or without results.

### Frontend

- `frontend/infotrack-solicitor-client` contains the React TypeScript client.
- `src/App.tsx` contains the main UI, selected-location state, backend API call, filters, sorting, and results table.
- There is no separate API client file in the current frontend; the `fetch('/api/solicitors/search')` call is made directly in `App.tsx`.
- There is no separate results table component in the current frontend; the table is rendered directly in `App.tsx`.
- `src/App.css` contains component-level styles for the page, location selector, filters, and table.
- `src/index.css` contains global styles.
- `vite.config.ts` configures the Vite development server and API proxy. Change the API port depending on where it is being run on your machine locally. 

## How The Backend Works

1. The frontend sends the selected locations to `POST /api/solicitors/search`.
2. `SolicitorsController` receives the request and checks that at least one non-blank location was supplied.
3. `SolicitorSearchService` trims and de-duplicates the locations, then searches each location.
4. `SolicitorsComScraper` builds the solicitors.com conveyancing URL for each location.
5. `HttpClient` fetches the HTML from solicitors.com.
6. `SolicitorHtmlParser` extracts listing data from the HTML.
7. Duplicate listings are merged, keeping useful missing data where possible.
8. `ReportBuilder` builds the summary information.
9. The API returns JSON to the frontend.

## How The Frontend Works

The frontend starts with a default list of locations. The user can:

- Add a new location.
- Remove selected locations.
- Run a solicitor search.
- View results in a table.
- Hide rows with blank phone numbers.
- Hide rows with blank website URLs.
- Sort locations A-Z or Z-A.
- Open website and solicitors.com profile links where available.

When the user clicks **Search solicitors**, the frontend posts the selected locations to `/api/solicitors/search`. The response is flattened into table rows and displayed on the page.

## Prerequisites

Install the following before running the project:

- .NET SDK 8 or later
- Node.js and npm
- Git

## How To Run The Backend

From the project root:

```bash
cd backend
dotnet restore
dotnet build
dotnet test
dotnet run --project InfoTrack.SolicitorScraper.Api
```

The backend usually runs at:

<http://localhost:5233/>

Check the terminal output for the actual port if it differs. If the backend uses a different port, update the proxy target in `frontend/infotrack-solicitor-client/vite.config.ts`.

## Run The Frontend

From the project root:

```bash
cd frontend/infotrack-solicitor-client
npm install
npm run dev
```

The frontend usually runs at:

<http://localhost:5173/>

Check the Vite terminal output for the actual port if it differs.

## How To Run The Full Application

1. Open one terminal and run the backend:

   ```bash
   cd backend
   dotnet run --project InfoTrack.SolicitorScraper.Api
   ```

2. Open a second terminal and run the frontend:

   ```bash
   cd frontend/infotrack-solicitor-client
   npm install
   npm run dev
   ```

3. Open the frontend URL in a browser, usually <http://localhost:5173/>.
4. Choose the locations you want to search.
5. Click **Search solicitors**.

## Test The Backend With Curl

With the backend running:

```bash
curl -X POST http://localhost:5233/api/solicitors/search \
  -H "Content-Type: application/json" \
  -d '{"locations":["London","Birmingham"]}'
```

The response contains a summary and `resultsByLocation` array.

## Frontend To Backend Connection

The frontend calls:

```text
/api/solicitors/search
```

During local development, Vite proxies `/api` requests to the backend:

```ts
server: {
  proxy: {
    '/api': 'http://localhost:5233',
  },
}
```

This lets the frontend use a relative API URL while the backend runs on `http://localhost:5233`.

## How to Build And Test Checks

Backend:

```bash
cd backend
dotnet build
dotnet test
```

Frontend:

```bash
cd frontend/infotrack-solicitor-client
npm run build
```

## Notes And Assumptions

- No third-party scraping libraries are used.
- Some records genuinely do not have phone numbers or website URLs on the source page, so those fields may be blank.
- The application uses live scraping, so results depend on the current solicitors.com page structure.
- No database is required. This could have been implemented but for this use case it seems excessive. Maybe if implementing more features, a databse would have been required. 
- Contact/history persistence is not implemented in the current frontend. Refreshing the page will clear the output table. 


## Summary

I paid attention to the requirements given to me and created an application I think is suitable for the assessment. I have tried my best to keep everything organised and readable. Seperated the frontend and backend, and within each folder, seperated functionality into necessary files and classes. The interviewer also mentioned to add something extra the requirements didn't ask for. Which is why I added the Location ordering, and show / hide the null values in the output table. I also implemented the backend using some dummy data with the same structure as the API response from solicitors.com so I can check that the backend worked as expected, and then implement the API request to get the real data. Added tests in order to test that the backend works as expected. And continued to use them after major changes to the backend to ensure my changes didn't break existing functionality. 

Future improvements: I also wanted to add a .csv export button, so the user can output and save the results. I also wanted potentially to add different websites that the user could choose from, so they're not limited to solicitors.com. I also wanted to add a contacted field to keep track of all the solicitors that have already been contacted and have it persist even if the website or application is refreshed. However, that would require an sql database or another way to have persistent data which would have taken too much time to implement. The task allotted me with 2-3 hours however, I went a little overboard and spent approx a weekend doing this, since I wanted to impress InfoTrack. I could add the changes mentioned above but I think thats outside the scope of the assessment. 