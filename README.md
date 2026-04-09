# 🛡️ IP Blocker API

## 📌 Overview
This project is a .NET Core Web API designed to manage blocked countries, temporarily restrict access, and validate IP addresses using third-party geolocation services. Built specifically for high performance, it strictly relies on **in-memory data storage** without any external database dependencies.

## 🏗️ Architecture & How It Works
Based on the assignment requirements, the following technical decisions were made to ensure stability, thread safety, and clean architecture:

1. **Thread-Safe In-Memory Storage:**
   Since web APIs handle multiple concurrent requests, using standard lists or dictionaries would cause data corruption. This project utilizes `ConcurrentDictionary` and `ConcurrentBag` to ensure 100% thread-safe read/write operations when adding or removing blocked countries and logging attempts.

2. **External API Integration (ipapi.co):**
   The API integrates with `ipapi.co` using `HttpClient` to resolve incoming IPs to their respective country codes. The `IpLookupService` implements a custom `User-Agent` header to prevent the external API from blocking requests, ensuring reliable data fetching.

3. **Temporal Blocking via Background Service:**
   To handle temporary blocks (e.g., blocking a country for 2 hours), the system uses an `IHostedService` (BackgroundService). This "sweeper" runs continuously in the background, checking the memory every 5 minutes and automatically removing expired blocks without interrupting the main application thread.

4. **Graceful IP Capture:**
   For local development and testing, if the caller's IP is `127.0.0.1` (localhost), the system uses a fallback IP to successfully demonstrate the geolocation features.

## ✨ Key Features
- **Permanent Block:** Add or remove country codes from the block list.
- **Temporal Block:** Restrict a country for a specific duration (1-1440 mins) with auto-expiration.
- **IP Lookup & Verification:** Fetch caller country details and verify access rights.
- **Audit Logging:** Automatically logs failed access attempts with IP, Timestamp, and User-Agent.
- **Pagination & Search:** Fetch blocked countries and logs using paginated and searchable endpoints.

## 🚀 Technologies Used
- **Framework:** .NET Core Web API (C#)
- **Data Storage:** `System.Collections.Concurrent` (In-Memory)
- **External Services:** HttpClient, [ipapi.co](https://ipapi.co)
- **Documentation:** Swagger / OpenAPI

## 🛠️ Setup & Run Instructions

1. **Clone the repository:**
   ```bash
   git clone <your-github-repo-link-here>