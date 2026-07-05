# MicroservicesApp

This workspace contains a simple .NET 10 microservices-style sample with:

- CatalogService: a REST API that supports CRUD operations over products
- ApiGateway: a lightweight gateway entry point for routed requests
- CatalogService.Tests: xUnit tests for the in-memory product store
 - OrdersService: a simple orders microservice with CRUD endpoints
 - Dockerfiles and docker-compose for local container runs
 - GitHub Actions CI workflow to build and run tests

## Run locally

1. Run services locally with Docker Compose:
   ```bash
   docker compose up --build
   ```

2. Or run services individually:
   ```bash
   dotnet run --project src/Services/CatalogService/CatalogService.csproj
   dotnet run --project src/Services/OrdersService/OrdersService.csproj
   dotnet run --project src/ApiGateway/ApiGateway.csproj
   ```

3. Call the catalog API:
   ```bash
   curl http://localhost:5250/products
   ```

## Notes

The catalog service currently uses an in-memory store, which is suitable for a sample architecture and for testing the API shape.
