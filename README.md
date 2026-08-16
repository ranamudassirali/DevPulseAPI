# DevPulse API 🚀

A Developer Productivity & Mood Tracker REST API built with ASP.NET Core 10.

## 📌 About
DevPulse API allows developers to log their daily productivity, mood, and work summary — then get analytics like weekly summaries, streaks, and best days.

## 🛠️ Tech Stack
- ASP.NET Core 10 Web API
- C# 13
- Swagger / OpenAPI
- In-Memory Storage

## 🔗 API Endpoints

### Logs
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/logs | Get all logs |
| GET | /api/logs/{id} | Get log by ID |
| POST | /api/logs | Create new log |
| PUT | /api/logs/{id} | Update a log |
| DELETE | /api/logs/{id} | Delete a log |

### Analytics
| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | /api/analytics/weekly | Weekly summary |
| GET | /api/analytics/streak | Current streak |
| GET | /api/analytics/best | Best productive day |

## 🧠 Concepts Practiced
- ApiController + ControllerBase
- HTTP Verbs — GET, POST, PUT, DELETE
- HTTP Status Codes — 200, 201, 204, 404
- Route Parameters
- LINQ Analytics — Average, GroupBy, OrderBy
- Swagger UI for live testing
- CreatedAtAction() + NoContent()

## 🗺️ Learning Roadmap
- ✅ Razor Pages → LearningTracker
- ✅ MVC → DevBoard
- ✅ Web API → DevPulse API
- ⏳ Authentication & Authorization
- ⏳ Blazor, SignalR, gRPC