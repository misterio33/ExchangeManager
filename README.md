# ExchangeManager

ExchangeManager calculates the best available plan for buying or selling Bitcoin across configured exchanges. It includes an interactive console application, an ASP.NET Core Web API, and unit tests.

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) for container commands.

## Build and test

Run these commands from the repository root:

```powershell
dotnet restore
dotnet build
dotnet test
```

## Run locally

### Web API

```powershell
dotnet run --project ExchangeManager.WebApi
```

The API listens on `http://localhost:5025` when launched with the included development profile.

- Swagger UI: `http://localhost:5025/swagger`
- Best exchange endpoint: `POST http://localhost:5025/api/exchange/best`

Example request to buy 1.5 BTC:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:5025/api/exchange/best -ContentType 'application/json' -Body '{"operationType":0,"amount":1.5}'
```

`operationType` uses the following numeric values:

- `0` — Buy
- `1` — Sell

### Console application

```powershell
dotnet run --project ExchangeManager.ConsoleApp
```

The console application prompts for the operation type and amount, then prints the selected exchange steps and total amount.

## Run in a container

The repository includes a multi-stage `Dockerfile` that packages the Web API and its exchange data files. Start Docker Desktop before building or running the container.

Build the image:

```powershell
docker build --tag exchange-manager:latest .
```

Run the container:

```powershell
docker run --rm --publish 8080:8080 --name exchange-manager exchange-manager:latest
```

Open Swagger at `http://localhost:8080/swagger`, or call the API:

```powershell
Invoke-RestMethod -Method Post -Uri http://localhost:8080/api/exchange/best -ContentType 'application/json' -Body '{"operationType":1,"amount":1.5}'
```

### Docker Compose

With Docker Desktop running, start the API with:

```powershell
docker compose up --build
```

The compose configuration mounts `ExchangeManager.Core/Data` read-only, so local data-file changes are available without rebuilding the image. Stop the service with `docker compose down`.

## Project structure

- `ExchangeManager.Core` — domain models, exchange logic, validation, and bundled exchange data.
- `ExchangeManager.ConsoleApp` — interactive command-line client.
- `ExchangeManager.WebApi` — HTTP API and Swagger UI.
- `ExchangeManager.Core.Test` — unit tests for exchange and validation behavior.
