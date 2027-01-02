# AI-EHR Server

.NET 10 solution for the AI-EHR microservices.

## Projects

| Project | Path | Kind |
| --- | --- | --- |
| Appointments | `Services/Appointments` | Web API |
| Intake | `Services/Intake` | Web API |
| Documents | `Services/Documents` | Web API |
| AudioTranscription | `Services/AudioTranscription` | Web API |
| AINotes | `Services/AINotes` | Web API |
| Contracts | `Shared/Contracts` | Class library |
| Common | `Shared/Common` | Class library |

Intake references both `Contracts` and `Common`.

`Infrastructure/Database`, `Infrastructure/Storage`, and `Infrastructure/Messaging` are placeholders. `docker-compose.yml` is an empty compose file.

## Build

```powershell
dotnet build
```

Run that from this folder. The solution file is `AI-EHR.slnx`.
