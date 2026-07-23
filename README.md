# ExchangeManager

## Run the Web API with Docker

### Prerequisites

- Docker Desktop must be running.

### Start the API

From the repository root, build and start the Web API:

```powershell
docker compose up --build
```

The API is available at `http://localhost:8080`.

Open Swagger at `http://localhost:8080/swagger`.

Docker Compose mounts `ExchangeManager.Core/Data` into the container as `/app/Data`, so changes to the local data files are used without rebuilding the image.

### Run in the background

```powershell
docker compose up --build -d
```

### Stop the API

```powershell
docker compose down
```
