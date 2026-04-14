# Enterprise Financial Integration Platform

A highly scalable, cloud-native background processor built with .NET Core and Azure Service Bus.

## Architecture
- **Event Mesh:** Azure Service Bus queues for decoupling monolithic transaction layers.
- **Worker Services:** .NET Core background workers implementing robust idempotency and exponential backoff retry policies.
- **Data Store:** Azure SQL for materialized read replicas, heavily optimized for reporting queries.

## Getting Started
1. `docker-compose up -d` to spin up the local mocked infrastructure.
2. `dotnet run --project src/Worker`

## Highlights
Achieved zero message loss during peak load generation windows and scaled gracefully across AKS (Azure Kubernetes Service).
