import os

import pandas as pd
from pymongo import MongoClient

# Locally this defaults to your own MongoDB. In production (Render), set
# MONGODB_URI to your MongoDB Atlas connection string before running this.
MONGODB_URI = os.environ.get("MONGODB_URI", "mongodb://localhost:27017/")
client = MongoClient(MONGODB_URI)
db = client["geopulse_weather"]
collection = db["station_readings"]

# Read the real weather CSV
df = pd.read_csv("isl.csv")

# Drop the leftover index columns from the CSV export (not real data)
df = df.drop(columns=[col for col in df.columns if "Unnamed" in col], errors="ignore")

# Clear out any old data first, so re-running this script doesn't create duplicates
collection.delete_many({})

# Convert each row into a dictionary and save it into MongoDB
records = df.to_dict(orient="records")
collection.insert_many(records)

print(f"Loaded {len(records)} real weather readings into MongoDB.")
print(f"Stations found: {df['StationID'].nunique()}")