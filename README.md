# 🛡️ SoreTech IP Blocker API

![.NET Core](https://img.shields.io/badge/.NET_Core-Robust-5C2D91?style=for-the-badge&logo=.net)
![C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=c-sharp)
![Architecture](https://img.shields.io/badge/Architecture-In--Memory-orange?style=for-the-badge)
![Swagger](/ScreenShoot/swagger.png)

> A high-performance, thread-safe RESTful API designed to manage blocked countries, temporarily restrict access, and validate IPs using third-party geolocation services without relying on an external database.

---

## 🎯 Executive Summary
This project was developed as a technical assessment for the **Backend .NET Developer** position at Sortech. It strictly adheres to the requirements of using **in-memory data structures** while ensuring data integrity, rapid lookups, and clean architecture.

## 🧠 Architectural Decisions & Highlights

* **Thread-Safety First:** Utilized `ConcurrentDictionary` and `ConcurrentBag` to prevent data corruption and race conditions during simultaneous API requests.
* **Background Sweeper:** Implemented an `IHostedService` (BackgroundService) to act as a silent worker. It periodically sweeps the memory to remove expired temporal blocks automatically.
* **Resilient External Calls:** Integrated with `ipapi.co` using `HttpClient` equipped with custom `User-Agent` headers to bypass bot-protections and handle external API failures gracefully.
* **Localhost Fallback:** Added smart IP capturing logic to detect `127.0.0.1` and fall back to a real IP, ensuring seamless testing in local development environments.

---

## 🔌 API Endpoints Reference

| HTTP Method | Endpoint | Description |
| :--- | :--- | :--- |
| **POST** | `/api/Countries/block` | Permanently blocks a specific country code. |
| **DELETE** | `/api/Countries/block/{code}` | Unblocks a previously blocked country. |
| **POST** | `/api/Countries/temporal-block` | Blocks a country for a specific duration (1-1440 mins). |
| **GET** | `/api/Countries/blocked` | Retrieves a paginated and searchable list of blocked countries. |
| **GET** | `/api/ip/lookup` | Resolves an IP address to its corresponding ISO country code. |
| **GET** | `/api/ip/check-block` | Verifies if the caller's IP is blocked and logs the attempt. |
| **GET** | `/api/logs/blocked-attempts` | Retrieves a paginated history of access verification logs. |

---

## ⚙️ Getting Started

### Prerequisites
* .NET SDK (Compatible with the project version)
* Visual Studio or VS Code

### Run Instructions
1. Clone the repository to your local machine.
2. Open a terminal in the root directory of the project.
3. Run the following commands:
```bash
dotnet restore
dotnet build
dotnet run
