# MicroservicesApp

A .NET 10 sample microservices application demonstrating a simple multi-service architecture with a lightweight API gateway, RESTful endpoints, and local deployment using Docker Compose.

## Project structure

- `src/Services/CatalogService`
  - `CatalogService`: manages product catalog data and file processing items using an in-memory store.
- `src/Services/OrdersService`
  - `OrdersService`: manages order data with REST CRUD endpoints.
- `src/ApiGateway`
  - `ApiGateway`: a gateway service that routes requests to backend services and exposes a simplified entry point.
- `tests/CatalogService.Tests`
  - xUnit tests for catalog and file processing store behavior.
- `tests/OrdersService.Tests`
  - xUnit tests for the orders API controller.
- `docker-compose.yml`
  - local container orchestration for all services.

## Functionality

### CatalogService

Supports product and file processing item management via REST endpoints.

Product endpoints:
- `GET /products` - list all products
- `GET /products/{id}` - get a product by ID
- `POST /products` - create a new product
- `PUT /products/{id}` - update an existing product
- `DELETE /products/{id}` - delete a product

File processing endpoints:
- `GET /files` - list all file processing items
- `GET /files/{id}` - get a file item by ID
- `POST /files` - create a new file processing item
- `PUT /files/{id}` - update a file processing item
- `DELETE /files/{id}` - delete a file processing item

File processing behavior:
- input text is normalized, blank lines are removed, and transformed content is returned in uppercase.
- invalid or empty input content is marked as failed with a validation error.

### OrdersService

Provides order lifecycle management via REST endpoints.

Order endpoints:
- `GET /orders` - list all orders
- `GET /orders/{id}` - get an order by ID
- `POST /orders` - create a new order
- `PUT /orders/{id}` - update an order
- `DELETE /orders/{id}` - delete an order

### ApiGateway

A lightweight gateway that forwards requests to backend services.
- `GET /gateway/products` forwards to `CatalogService` product list endpoint.

Gateway configuration:
- `CatalogService:BaseUrl` can be configured in `src/ApiGateway/appsettings.json` or with environment variables.
- default backend base URL is `http://localhost:5250`.

## Prerequisites

- .NET 10 SDK
- Docker and Docker Compose
- `dotnet` CLI

## Build and run locally

### Option 1: Run using Docker Compose

From the repository root:

```powershell
cd "c:\Users\KSRR_11\OneDrive\Documents\GitHub\.NET_10"
docker compose up --build
```

This starts:
- `catalog` service on `http://localhost:5250`
- `orders` service on `http://localhost:5260`
- `api_gateway` service on `http://localhost:5069`

### Option 2: Run services individually with `dotnet run`

Open separate terminals and run:

```powershell
dotnet run --project src/Services/CatalogService/CatalogService.csproj
```

```powershell
dotnet run --project src/Services/OrdersService/OrdersService.csproj
```

```powershell
dotnet run --project src/ApiGateway/ApiGateway.csproj
```

### Option 3: Run tests first

```powershell
dotnet test MicroservicesApp.slnx
```

## Sample API usage

### CatalogService

```bash
curl http://localhost:5250/products
```

Create a product:

```bash
curl -X POST http://localhost:5250/products -H "Content-Type: application/json" -d '{"name":"Sample","price":9.99,"stock":10}'
```

### OrdersService

```bash
curl http://localhost:5260/orders
```

Create an order:

```bash
curl -X POST http://localhost:5260/orders -H "Content-Type: application/json" -d '{"customer":"Alice","total":49.99}'
```

### ApiGateway

```bash
curl http://localhost:5069/gateway/products
```

## Tests and code coverage

Run all tests:

```powershell
dotnet test MicroservicesApp.slnx --verbosity minimal
```

Run tests with coverage collection:

```powershell
dotnet test MicroservicesApp.slnx --collect:"XPlat Code Coverage" --results-directory "TestResults"
```

Generate HTML coverage report (after collecting coverage):

```powershell
dotnet tool restore
dotnet tool run reportgenerator -reports:"TestResults\<run-id>\coverage.cobertura.xml" -targetdir:"TestResults\CoverageReport" -reporttypes:Html
```

Open the generated report at:

- `TestResults/CoverageReport/index.html`

## Deployment

### Build Docker images

```powershell
docker build -f src/Services/CatalogService/Dockerfile -t microservicesapp-catalog:latest .
docker build -f src/Services/OrdersService/Dockerfile -t microservicesapp-orders:latest .
docker build -f src/ApiGateway/Dockerfile -t microservicesapp-gateway:latest .
```

### Run containers manually

```powershell
docker run -d --name catalog -p 5250:80 microservicesapp-catalog:latest
```

```powershell
docker run -d --name orders -p 5260:80 microservicesapp-orders:latest
```

```powershell
docker run -d --name api_gateway -p 5069:80 --env CatalogService__BaseUrl=http://localhost:5250 microservicesapp-gateway:latest
```

### Use Docker Compose for deployment

```powershell
docker compose up --build -d
```

This starts all services in the correct order, with the gateway depending on the backend services.

## Notes

- All services use in-memory storage, so data is lost when the service restarts.
- The project is intended as a sample architecture and is not production-ready without persistence, security, and service discovery.
- OpenAPI is enabled in development mode for basic API exploration.
