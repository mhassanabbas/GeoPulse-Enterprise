import os

from fastapi import FastAPI, Query
from pymongo import MongoClient
import numpy as np

app = FastAPI(title="GeoPulse Weather Service")

# Locally this defaults to your own MongoDB. In production (Render), set
# MONGODB_URI to your MongoDB Atlas connection string.
MONGODB_URI = os.environ.get("MONGODB_URI", "mongodb://localhost:27017/")
client = MongoClient(MONGODB_URI)
db = client["geopulse_weather"]
collection = db["station_readings"]


@app.get("/stations")
def list_stations():
    """Show every real station and its location."""
    stations = collection.aggregate([
        {"$group": {
            "_id": "$StationID",
            "lat": {"$first": "$lat"},
            "lon": {"$first": "$lon"}
        }}
    ])
    return [{"station_id": s["_id"], "lat": s["lat"], "lon": s["lon"]} for s in stations]


@app.get("/weather")
def get_weather(lat: float = Query(...), lon: float = Query(...)):
    """
    Estimate the weather at any lat/lon, by blending the nearest
    real stations' most recent readings. Closer stations count more.
    """
    # Get the latest reading for each station
    latest_per_station = collection.aggregate([
        {"$sort": {"datetime": -1}},
        {"$group": {
            "_id": "$StationID",
            "lat": {"$first": "$lat"},
            "lon": {"$first": "$lon"},
            "avgtemp": {"$first": "$avgtemp"},
            "avghum": {"$first": "$avghum"},
            "avgwind": {"$first": "$avgwind"},
            "datetime": {"$first": "$datetime"}
        }}
    ])
    readings = list(latest_per_station)

    if not readings:
        return {"error": "No station data available"}

    # Inverse Distance Weighting: closer real stations influence the result more
    weights = []
    for r in readings:
        distance = np.sqrt((r["lat"] - lat) ** 2 + (r["lon"] - lon) ** 2)
        distance = max(distance, 0.0001)  # avoid dividing by zero if it's an exact match
        weights.append(1 / (distance ** 2))

    total_weight = sum(weights)

    def blend(field):
        return sum(r[field] * w for r, w in zip(readings, weights)) / total_weight

    return {
        "lat": lat,
        "lon": lon,
        "estimated_avgtemp": round(blend("avgtemp"), 2),
        "estimated_avghum": round(blend("avghum"), 2),
        "estimated_avgwind": round(blend("avgwind"), 2),
        "based_on_stations": len(readings)
    }