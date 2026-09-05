# GeoPulse Enterprise

**Weather intelligence that reacts before you ask.**

A real-time geospatial weather alerting platform. Draw a zone on a map, set a rule like *"alert me if temperature exceeds 35°C,"* and get an instant live notification the moment real weather data crosses that line — no page refresh, no polling.

Built as a portfolio project combining two real skill areas: backend software engineering (.NET / C#) and applied weather data science (Python).

**Live demo:** [geopulse-enterprise-2.onrender.com](https://geopulse-enterprise-2.onrender.com) — click "Launch Dashboard" for the live interactive map

> ⏳ Backend services are on free-tier hosting and may take ~30-60 seconds to wake up if nobody's visited recently — that's normal, not broken.


---

## Screenshots

**Landing page**

![Landing page](screenshots/landing-page.png)

**Live dashboard — real stations, live alert feed, estimated conditions**

![Live dashboard](screenshots/dashboard-live-alerts.png)

**Zone monitoring — draw a zone, watch it automatically**

![Zone monitoring](screenshots/zone-monitoring.png)

---

## What it does

- Loads real historical weather station data (11 real stations, Islamabad/Rawalpindi area) into MongoDB
- Estimates weather at *any* point on the map — not just at a station — using Inverse Distance Weighting spatial interpolation
- Lets a user draw a custom zone directly on an interactive map
- Lets a user attach an alert rule to that zone (e.g. `temperature_c > 35`)
- Runs a background worker that checks every zone's real weather every 30 seconds, and automatically pushes a live alert over a WebSocket connection the instant a rule is broken

## Architecture

Three separate services, each with one clear job:

| Piece | Tech | Responsibility |
|---|---|---|
| **Backend** | C# / ASP.NET Core, Clean Architecture (Domain → Application → Infrastructure → API), CQRS via MediatR, EF Core + PostgreSQL | Owns zones, rules, users, audit trail. Runs the background alert checker. Pushes live alerts via SignalR. |
| **Weather Service** | Python, FastAPI, MongoDB, NumPy | Stores real station readings. Answers "what's the weather at this lat/lon?" using spatial interpolation. |
| **Frontend** | HTML, Leaflet.js, Leaflet.Draw, SignalR JS client | Interactive map: draw zones, click for live weather, see alerts appear in real time. |

Data flow for an automatic alert:

```
Background worker (every 30s) → Python weather service → MongoDB (real data)
→ Inverse Distance Weighting math → back to .NET → rule check → SignalR broadcast
→ live push to any connected browser watching that zone
```

## Project structure

```
GeoPulse-Enterprise/
├── GeoPulse/                      (the .NET solution)
│   ├── GeoPulse.Domain/           business entities: GeofenceZone, AlertRule, User, AuditLog
│   ├── GeoPulse.Application/      CQRS commands/handlers (MediatR)
│   ├── GeoPulse.Infrastructure/   EF Core, PostgreSQL, DbContext
│   └── GeoPulse.API/              controllers, SignalR hub, background alert checker
├── GeoPulse-Weather-Service/      (separate Python project)
│   ├── requirements.txt
│   ├── load_data.py               one-time loader: CSV → MongoDB
│   ├── api.py                     FastAPI service (stations + weather estimate)
│   └── isl.csv                    real weather station data
├── screenshots/
├── index.html                     landing page
├── map.html                       the live frontend map
└── test-client.html               minimal SignalR test page
```

## How to run it locally

You need **three things running at the same time**, in three separate terminal windows.

**1. MongoDB** (running locally, or a free MongoDB Atlas cluster)

```
mongosh
```

Confirms it's up. Type `exit` to leave. Then load the real data once:

```
cd GeoPulse-Weather-Service
pip install -r requirements.txt
python load_data.py
```

**2. Python weather service**

```
cd GeoPulse-Weather-Service
uvicorn api:app --reload --port 8001
```

Runs at `http://127.0.0.1:8001`. Test it at `http://127.0.0.1:8001/docs`.

**3. PostgreSQL + .NET backend**

Make sure PostgreSQL is running locally and matches the connection string in `GeoPulse.API/appsettings.json`. The app creates its own tables automatically on first run — no manual migration step needed.

Open `GeoPulse.slnx` in Visual Studio and press the green **▶ https** button, or run:

```
dotnet run
```

Runs at `https://localhost:7139`. Test it at `https://localhost:7139/swagger`.

**4. Frontend**

Double-click `map.html` to open it in a browser. It talks only to the .NET backend (which talks to Python behind the scenes).

## Using it

1. Open `map.html` — you'll see 11 real weather station pins
2. Click anywhere on the map to see live estimated weather at that point
3. Use the drawing tool (top-left) to draw a zone, then name it — it's saved to the database instantly
4. Add a rule to that zone via Swagger: `POST /api/GeofenceZones/{id}/alert-rules`

   ```json
   {
     "metricName": "temperature_c",
     "thresholdValue": 35,
     "operator": 0,
     "severity": 1
   }
   ```

   (`operator`: 0 = GreaterThan, 1 = LessThan, 2 = EqualTo. `severity`: 0 = Info, 1 = Warning, 2 = Critical, 3 = Emergency)

5. Within 30 seconds, if the real data crosses that threshold, a live alert appears on the map automatically — no manual trigger

## Deploying to Render

GeoPulse is three separate services, so it deploys as three separate Render resources plus a database. Create them in this order:

1. **MongoDB Atlas** — create a free cluster, then run `load_data.py` locally (pointed at your Atlas URI via the `MONGODB_URI` env var) to load the weather data. Copy the Atlas connection string.

2. **Render Postgres** — Render Dashboard → New → PostgreSQL → free tier. Once created, copy the **Internal Database URL** (you'll need it in step 4).

3. **Weather Service (Render Web Service, Python)**
   - New → Web Service → connect this GitHub repo
   - **Root Directory:** `GeoPulse-Weather-Service`
   - **Runtime:** Python 3
   - **Build Command:** `pip install -r requirements.txt`
   - **Start Command:** `uvicorn api:app --host 0.0.0.0 --port $PORT`
   - **Environment Variable:** `MONGODB_URI` → your Atlas connection string
   - Once live, copy this service's `.onrender.com` URL

4. **Backend API (Render Web Service, Docker)**
   - New → Web Service → connect this GitHub repo
   - **Root Directory:** `GeoPulse`
   - **Runtime:** Docker (Render will auto-detect the `Dockerfile` in this folder)
   - **Environment Variables:**
     - `DATABASE_URL` → the Postgres **Internal Database URL** from step 2
     - `WEATHER_SERVICE_URL` → the weather service URL from step 3
   - The database tables are created automatically on first startup (`EnsureCreated()`), so no manual migration step is needed to get it live. Once live, copy this service's `.onrender.com` URL.

5. **Frontend (Render Static Site)**
   - New → Static Site → connect this GitHub repo
   - **Root Directory:** leave blank (repo root)
   - **Publish Directory:** `.`
   - Before deploying, update the `API_BASE` constant near the top of `map.html` and `test-client.html` from `https://localhost:7139` to your deployed backend URL from step 4, then commit and push — Render will redeploy automatically.

Once all four are live, update the **Live demo** link at the top of this README.

## Data note

The weather dataset is real, recorded data (April 20 – July 5, 2026) rather than a live feed, so "current weather" reflects the most recent real recorded reading, not this exact moment. This was an intentional choice to work with real, honest data rather than simulated numbers.

## Tech stack

C#, .NET, ASP.NET Core, Entity Framework Core, PostgreSQL, MediatR (CQRS), SignalR, Python, FastAPI, MongoDB, NumPy, pandas, Leaflet.js, Leaflet.Draw

## Status

All core phases complete and verified end-to-end: database layer, API layer, real-time alerts, weather microservice, cross-service communication, interactive frontend, and fully automatic rule-based alerting. Backend switched from SQL Server to PostgreSQL for free, single-platform deployment on Render.
