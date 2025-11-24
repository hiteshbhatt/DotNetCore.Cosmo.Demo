# .net core cosmodb example

This project demonstrates a simple configuration using JSON.

## Configuration Example

Below is a sample JSON configuration for the project:

```json
[
  {
    "id": "venue-001",
    "vendorId": "vendor-001",
    "name": "Royal Palace Banquet",
    "city": "Delhi",
    "locality": "Rajouri Garden",
    "location": { "lat": 28.643, "lng": 77.116 },
    "capacity": { "min": 50, "max": 500 },
    "pricing": {
      "perPlateVeg": 1200,
      "perPlateNonVeg": 1500,
      "hallRent": 50000
    },
    "amenities": ["AC", "Parking", "Catering", "DJ"],
    "images": ["https://cdn.eventnvenue.com/venue1.jpg"],
    "reviews": [],
    "rating": 4.3,
    "isActive": true
  },
  {
    "id": "venue-002",
    "vendorId": "vendor-002",
    "name": "Grand Imperial Hall",
    "city": "Delhi",
    "locality": "Dwarka Sector 12",
    "location": { "lat": 28.566, "lng": 77.072 },
    "capacity": { "min": 100, "max": 800 },
    "pricing": {
      "perPlateVeg": 1400,
      "perPlateNonVeg": 1800,
      "hallRent": 65000
    },
    "amenities": ["Valet", "Catering", "Decoration", "Bar"],
    "images": ["https://cdn.eventnvenue.com/venue2.jpg"],
    "reviews": [],
    "rating": 4.5,
    "isActive": true
  },
  {
    "id": "venue-003",
    "vendorId": "vendor-003",
    "name": "Emerald Garden Lawn",
    "city": "Delhi",
    "locality": "Chattarpur",
    "location": { "lat": 28.497, "lng": 77.171 },
    "capacity": { "min": 200, "max": 1500 },
    "pricing": {
      "perPlateVeg": 1600,
      "perPlateNonVeg": 2000,
      "hallRent": 90000
    },
    "amenities": ["Lawn", "Catering", "Stage", "Decor"],
    "images": ["https://cdn.eventnvenue.com/venue3.jpg"],
    "reviews": [],
    "rating": 4.7,
    "isActive": true
  },
  {
    "id": "venue-004",
    "vendorId": "vendor-004",
    "name": "Lotus Crown Banquet",
    "city": "Mumbai",
    "locality": "Andheri East",
    "location": { "lat": 19.110, "lng": 72.869 },
    "capacity": { "min": 70, "max": 600 },
    "pricing": {
      "perPlateVeg": 1500,
      "perPlateNonVeg": 1800,
      "hallRent": 70000
    },
    "amenities": ["AC", "Parking", "DJ", "Lights"],
    "images": ["https://cdn.eventnvenue.com/venue4.jpg"],
    "reviews": [],
    "rating": 4.4,
    "isActive": true
  },
  {
    "id": "venue-005",
    "vendorId": "vendor-005",
    "name": "Silver Star Banquet",
    "city": "Mumbai",
    "locality": "Bandra West",
    "location": { "lat": 19.059, "lng": 72.829 },
    "capacity": { "min": 50, "max": 400 },
    "pricing": {
      "perPlateVeg": 1700,
      "perPlateNonVeg": 2100,
      "hallRent": 85000
    },
    "amenities": ["Stage", "Bar", "Catering", "Decoration"],
    "images": ["https://cdn.eventnvenue.com/venue5.jpg"],
    "reviews": [],
    "rating": 4.6,
    "isActive": true
  },
  {
    "id": "venue-006",
    "vendorId": "vendor-006",
    "name": "Ocean Pearl Wedding Lawn",
    "city": "Mumbai",
    "locality": "Goregaon East",
    "location": { "lat": 19.161, "lng": 72.849 },
    "capacity": { "min": 300, "max": 2000 },
    "pricing": {
      "perPlateVeg": 2000,
      "perPlateNonVeg": 2400,
      "hallRent": 120000
    },
    "amenities": ["Lawn", "Valet", "Fireworks", "Catering"],
    "images": ["https://cdn.eventnvenue.com/venue6.jpg"],
    "reviews": [],
    "rating": 4.8,
    "isActive": true
  },
  {
    "id": "venue-007",
    "vendorId": "vendor-007",
    "name": "Blue Orchid Banquet",
    "city": "Bengaluru",
    "locality": "Indiranagar",
    "location": { "lat": 12.971, "lng": 77.640 },
    "capacity": { "min": 80, "max": 500 },
    "pricing": {
      "perPlateVeg": 1300,
      "perPlateNonVeg": 1600,
      "hallRent": 60000
    },
    "amenities": ["AC", "Sound System", "Catering", "Valet"],
    "images": ["https://cdn.eventnvenue.com/venue7.jpg"],
    "reviews": [],
    "rating": 4.4,
    "isActive": true
  },
  {
    "id": "venue-008",
    "vendorId": "vendor-008",
    "name": "Royal Garden Lawn",
    "city": "Bengaluru",
    "locality": "Whitefield",
    "location": { "lat": 12.969, "lng": 77.750 },
    "capacity": { "min": 250, "max": 1800 },
    "pricing": {
      "perPlateVeg": 1500,
      "perPlateNonVeg": 1900,
      "hallRent": 100000
    },
    "amenities": ["Lawn", "DJ", "Catering", "Lights"],
    "images": ["https://cdn.eventnvenue.com/venue8.jpg"],
    "reviews": [],
    "rating": 4.5,
    "isActive": true
  },
  {
    "id": "venue-009",
    "vendorId": "vendor-009",
    "name": "Golden Aura Banquet",
    "city": "Bengaluru",
    "locality": "JP Nagar",
    "location": { "lat": 12.911, "lng": 77.585 },
    "capacity": { "min": 100, "max": 800 },
    "pricing": {
      "perPlateVeg": 1400,
      "perPlateNonVeg": 1750,
      "hallRent": 75000
    },
    "amenities": ["Parking", "Catering", "AC", "Stage"],
    "images": ["https://cdn.eventnvenue.com/venue9.jpg"],
    "reviews": [],
    "rating": 4.3,
    "isActive": true
  },
  {
    "id": "venue-010",
    "vendorId": "vendor-010",
    "name": "Pearl Convention Center",
    "city": "Hyderabad",
    "locality": "Gachibowli",
    "location": { "lat": 17.440, "lng": 78.348 },
    "capacity": { "min": 300, "max": 2500 },
    "pricing": {
      "perPlateVeg": 1800,
      "perPlateNonVeg": 2200,
      "hallRent": 140000
    },
    "amenities": ["AC", "Valet", "Catering", "Decoration"],
    "images": ["https://cdn.eventnvenue.com/venue10.jpg"],
    "reviews": [],
    "rating": 4.7,
    "isActive": true
  },
  {
    "id": "venue-011",
    "vendorId": "vendor-011",
    "name": "Sunset Lawn & Banquet",
    "city": "Hyderabad",
    "locality": "Madhapur",
    "location": { "lat": 17.450, "lng": 78.395 },
    "capacity": { "min": 150, "max": 1200 },
    "pricing": {
      "perPlateVeg": 1600,
      "perPlateNonVeg": 2000,
      "hallRent": 110000
    },
    "amenities": ["Lawn", "DJ", "Catering", "Lights"],
    "images": ["https://cdn.eventnvenue.com/venue11.jpg"],
    "reviews": [],
    "rating": 4.6,
    "isActive": true
  },
  {
    "id": "venue-012",
    "vendorId": "vendor-012",
    "name": "Harmony Banquet Hall",
    "city": "Hyderabad",
    "locality": "Kukatpally",
    "location": { "lat": 17.492, "lng": 78.400 },
    "capacity": { "min": 80, "max": 600 },
    "pricing": {
      "perPlateVeg": 1300,
      "perPlateNonVeg": 1600,
      "hallRent": 65000
    },
    "amenities": ["AC", "Parking", "Stage", "Decor"],
    "images": ["https://cdn.eventnvenue.com/venue12.jpg"],
    "reviews": [],
    "rating": 4.3,
    "isActive": true
  },
  {
    "id": "venue-013",
    "vendorId": "vendor-013",
    "name": "Crystal Crown Banquet",
    "city": "Pune",
    "locality": "Wakad",
    "location": { "lat": 18.599, "lng": 73.776 },
    "capacity": { "min": 100, "max": 700 },
    "pricing": {
      "perPlateVeg": 1400,
      "perPlateNonVeg": 1800,
      "hallRent": 70000
    },
    "amenities": ["AC", "Parking", "Catering", "DJ"],
    "images": ["https://cdn.eventnvenue.com/venue13.jpg"],
    "reviews": [],
    "rating": 4.4,
    "isActive": true
  },
  {
    "id": "venue-014",
    "vendorId": "vendor-014",
    "name": "Green Meadows Lawn",
    "city": "Pune",
    "locality": "Kharadi",
    "location": { "lat": 18.555, "lng": 73.948 },
    "capacity": { "min": 250, "max": 1800 },
    "pricing": {
      "perPlateVeg": 1500,
      "perPlateNonVeg": 1900,
      "hallRent": 95000
    },
    "amenities": ["Lawn", "Parking", "DJ", "Catering"],
    "images": ["https://cdn.eventnvenue.com/venue14.jpg"],
    "reviews": [],
    "rating": 4.5,
    "isActive": true
  },
  {
    "id": "venue-015",
    "vendorId": "vendor-015",
    "name": "Imperial Banquet & Convention",
    "city": "Pune",
    "locality": "Baner",
    "location": { "lat": 18.559, "lng": 73.798 },
    "capacity": { "min": 120, "max": 900 },
    "pricing": {
      "perPlateVeg": 1600,
      "perPlateNonVeg": 2000,
      "hallRent": 90000
    },
    "amenities": ["AC", "Catering", "Decoration", "Lights"],
    "images": ["https://cdn.eventnvenue.com/venue15.jpg"],
    "reviews": [],
    "rating": 4.6,
    "isActive": true
  },
  {
    "id": "venue-016",
    "vendorId": "vendor-016",
    "name": "Regal Crown Banquet",
    "city": "Kolkata",
    "locality": "Salt Lake Sector V",
    "location": { "lat": 22.574, "lng": 88.433 },
    "capacity": { "min": 50, "max": 500 },
    "pricing": {
      "perPlateVeg": 1100,
      "perPlateNonVeg": 1400,
      "hallRent": 55000
    },
    "amenities": ["AC", "Parking", "Stage", "DJ"],
    "images": ["https://cdn.eventnvenue.com/venue16.jpg"],
    "reviews": [],
    "rating": 4.2,
    "isActive": true
  },
  {
    "id": "venue-017",
    "vendorId": "vendor-017",
    "name": "Diamond Orchid Lawn",
    "city": "Kolkata",
    "locality": "New Town",
    "location": { "lat": 22.582, "lng": 88.487 },
    "capacity": { "min": 300, "max": 2000 },
    "pricing": {
      "perPlateVeg": 1500,
      "perPlateNonVeg": 1800,
      "hallRent": 120000
    },
    "amenities": ["Lawn", "Catering", "DJ", "Valet"],
    "images": ["https://cdn.eventnvenue.com/venue17.jpg"],
    "reviews": [],
    "rating": 4.7,
    "isActive": true
  },
  {
    "id": "venue-018",
    "vendorId": "vendor-018",
    "name": "Majestic Banquet Hall",
    "city": "Kolkata",
    "locality": "Park Street",
    "location": { "lat": 22.551, "lng": 88.351 },
    "capacity": { "min": 80, "max": 600 },
    "pricing": {
      "perPlateVeg": 1400,
      "perPlateNonVeg": 1700,
      "hallRent": 70000
    },
    "amenities": ["AC", "Bar", "Catering", "Stage"],
    "images": ["https://cdn.eventnvenue.com/venue18.jpg"],
    "reviews": [],
    "rating": 4.4,
    "isActive": true
  },
  {
    "id": "venue-019",
    "vendorId": "vendor-019",
    "name": "Opal Garden Banquet",
    "city": "Delhi",
    "locality": "Pitampura",
    "location": { "lat": 28.704, "lng": 77.131 },
    "capacity": { "min": 150, "max": 1200 },
    "pricing": {
      "perPlateVeg": 1500,
      "perPlateNonVeg": 1900,
      "hallRent": 100000
    },
    "amenities": ["Valet", "DJ", "Catering", "Lights"],
    "images": ["https://cdn.eventnvenue.com/venue19.jpg"],
    "reviews": [],
    "rating": 4.5,
    "isActive": true
  },
  {
    "id": "venue-020",
    "vendorId": "vendor-020",
    "name": "Harmony Lawn & Banquet",
    "city": "Mumbai",
    "locality": "Powai",
    "location": { "lat": 19.116, "lng": 72.909 },
    "capacity": { "min": 200, "max": 1500 },
    "pricing": {
      "perPlateVeg": 1800,
      "perPlateNonVeg": 2100,
      "hallRent": 110000
    },
    "amenities": ["Lawn", "Valet", "DJ", "Catering"],
    "images": ["https://cdn.eventnvenue.com/venue20.jpg"],
    "reviews": [],
    "rating": 4.6,
    "isActive": true
  }
]
```
# Azure Cosmos DB 

A concise, developer-friendly guide to understanding and using **Azure Cosmos DB**, Microsoft’s globally distributed, multi-model NoSQL database.

---

##  What is Azure Cosmos DB?

Azure Cosmos DB is a **fully managed, globally distributed NoSQL database** designed for extremely low latency, high availability, and elastic scalability.  
It supports multiple APIs:

- SQL (Core)
- MongoDB
- Cassandra
- Table
- Gremlin (Graph)

---

##  Key Features

- **Global Distribution** — Replicate data across any Azure region.  
- **Elastic Scalability** — Scale storage & throughput (RU/s) independently.  
- **Multi-Model Support** — Document, key-value, graph, and column-family.  
- **Guaranteed SLAs** — 99.999% availability, <10 ms read/write latency.  
- **Automatic Indexing** — No index management required.  
- **Multi-Region Writes** — Active-active architecture.

---

## Data Model Overview

Cosmos DB organizes data using:

| Level        | Description                           |
|--------------|---------------------------------------|
| **Database** | A logical grouping of containers      |
| **Container**| A scalable collection of JSON items   |
| **Item**     | A single JSON document (entity)       |

- Fully schema-less  
- All properties are auto-indexed  

---

## Throughput (RU/s)

Cosmos DB uses **Request Units (RU/s)** as the cost unit.

- Simple read ≈ **1 RU**
- Complex queries consume more RU

Provisioning modes:

- **Manual RU/s**
- **Autoscale RU/s** (auto adjusts between min–max)

---

##  Partitioning

Partitioning allows Cosmos DB to scale horizontally.

### ✔ How to choose a good partition key?

- High cardinality  
- Even distribution  
- Matches your read/write patterns  

**Examples:** `userId`, `orderId`, `city`, `category`

---

##  Consistency Levels

Cosmos DB offers 5 tunable consistency models:

1. **Strong**  
2. **Bounded Staleness**  
3. **Session** *(default)*  
4. **Consistent Prefix**  
5. **Eventual**

Higher consistency = higher RU usage.

---

## Global Replication

Features:

- Add/remove regions anytime  
- Multi-region reads  
- Optional **multi-region writes**  
- Auto failover  
- Low-latency global access  

---

##  Pricing Breakdown

You pay for:

- **RU/s (provisioned or autoscale)**
- **Storage**
- Backup retention  
- Multi-region replication  
- Optional analytics store  

Use Azure pricing calculator for accurate estimates.

---

##  SDK Support

Cosmos DB has official SDKs for:

- **.NET**
- **Java**
- **Node.js**
- **Python**
- **Go**
- **REST API**

---

## Quickstart Example (C# .NET)

```csharp
using Microsoft.Azure.Cosmos;

var client = new CosmosClient("<connection-string>");
var db = await client.CreateDatabaseIfNotExistsAsync("DemoDb");
var container = await db.Database.CreateContainerIfNotExistsAsync("Items", "/category");

await container.Container.CreateItemAsync(new {
    id = "1",
    category = "Books",
    name = "Azure Cosmos DB Guide"
});
