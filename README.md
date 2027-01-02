# AI-EHR

Clinical workspace for an AI-assisted electronic health record. The Angular client talks to a set of .NET 10 Web API services.

## Layout

| Path | Role |
| --- | --- |
| `Client/ai-ehr-app` | Angular app (routing, SCSS) |
| `Server/AI-EHR.slnx` | .NET solution |
| `Server/Services` | Appointments, Intake, Documents, AudioTranscription, and AINotes APIs |
| `Server/Shared` | `Contracts` and `Common` class libraries |
| `Server/Infrastructure` | Database, storage, and messaging placeholders |
| `Server/docker-compose.yml` | Compose file placeholder |

## Build

```powershell
dotnet build Server
cd Client/ai-ehr-app
npm install
ng build
```

`npm install` needs `legacy-peer-deps` (set in `Client/ai-ehr-app/.npmrc`) because npm 10.9 fails to resolve this Angular 21 dependency tree.
