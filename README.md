# InventoryHub

**A Modern, Event-Driven Inventory Management System built with .NET 10**

InventoryHub is a backend-focused inventory management platform designed to explore and implement modern software architecture, distributed systems, asynchronous messaging, and enterprise-level development practices using the .NET ecosystem.

The project goes beyond basic CRUD operations. Its goal is to build a realistic business application that demonstrates how independent components communicate, how business events flow through a system, and how applications remain maintainable as they grow.

---

## 🎯 Project Goals

The main objective of InventoryHub is to build a production-oriented inventory management system while exploring important concepts used in modern enterprise applications.

Key goals:

- Apply **Clean Architecture** and separation of concerns.
- Build maintainable and scalable REST APIs using ASP.NET Core.
- Implement real-world inventory and order management workflows.
- Explore event-driven architecture and asynchronous communication.
- Understand the differences between Kafka and RabbitMQ.
- Implement reliable messaging and background processing.
- Apply advanced C# and .NET development patterns.
- Introduce observability, testing, security, and containerization.
- Prepare the foundation for a modern Angular frontend.

## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Primary development platform |
| ASP.NET Core Web API | REST API development |
| Entity Framework Core | ORM and database access |
| PostgreSQL | Relational database |
| Apache Kafka | Event streaming and distributed event communication |
| RabbitMQ | Message queuing and asynchronous processing |
| Docker / Docker Compose | Containerized infrastructure |
| Kafka UI | Kafka topic and message monitoring |
| RabbitMQ Management UI | Queue and message monitoring |
| Angular (planned) | Frontend application |

## 🏗️ Architecture

The project follows Clean Architecture principles to keep business logic independent of infrastructure and external technologies.

```
InventoryHub/
│
├── InventoryHub.Api/
│   ├── Controllers/
│   ├── Configuration/
│   └── Program.cs
│
├── InventoryHub.Application/
│   ├── Abstractions/
│   ├── DTOs/
│   ├── Events/
│   ├── Services/
│   └── ...
│
├── InventoryHub.Domain/
│   ├── Entities/
│   ├── Enums/
│   └── ...
│
├── InventoryHub.Infrastructure/
│   ├── Persistence/
│   ├── Messaging/
│   └── ...
│
├── InventoryHub.Worker/
│   └── ...
│
└── docker-compose.yml
```

### Architectural responsibilities

- **Domain:** Core business entities, rules, and domain concepts.
- **Application:** Business workflows, service contracts, DTOs, and application events.
- **Infrastructure:** Database access, persistence, Kafka, RabbitMQ, and external integrations.
- **API:** HTTP endpoints and application entry point.
- **Worker:** Background processing and asynchronous message consumption.

The architecture aims to keep business logic independent of infrastructure implementations.

## 📦 Core Business Features

### 1. Product Management

- Create and manage products.
- Maintain product information and pricing.
- Associate products with inventory records.
- Retrieve product information through REST APIs.

### 2. Inventory Management

- Increase and decrease stock.
- Track inventory movements.
- Maintain stock quantities.
- Support stock adjustment workflows.
- Detect low-stock situations and generate notifications.

### 3. Order Management

- Create orders containing multiple products.
- Validate product availability and stock quantities.
- Calculate order totals using product prices.
- Reduce inventory when an order is created.
- Restore inventory when an order is cancelled.
- Record stock movements associated with orders.

## 📨 Event-Driven Architecture

One of the main learning objectives is implementing asynchronous communication using two different messaging technologies.

### Apache Kafka

Kafka is used for event streaming and publishing business events.

Current event topics include:

| Topic | Purpose |
|---|---|
| `product-events` | Product-related events |
| `stock-events` | Inventory and stock-related events |

Concepts to explore:

- Topics and partitions
- Producers and consumers
- Consumer groups
- Message keys and partitioning
- Offset management
- Delivery semantics
- Retry strategies
- Dead-letter handling
- Event ordering
- Schema evolution

### RabbitMQ

RabbitMQ is used for queue-based asynchronous communication.

Current queues include:

| Queue | Purpose |
|---|---|
| `order-created` | Order creation notifications |
| `low-stock-queue` | Low-stock notifications |

Concepts to explore:

- Exchanges and queues
- Direct, topic, and fanout exchanges
- Routing keys and bindings
- Acknowledgements
- Durable queues and persistent messages
- Prefetch and consumer concurrency
- Retry and dead-letter queues
- Message reliability
- Idempotent consumers

### Why Both Kafka and RabbitMQ?

The project deliberately uses both technologies to understand their different strengths and appropriate use cases.

- **Kafka:** Distributed event streaming, event history, replay, and communication between multiple services.
- **RabbitMQ:** Task distribution, queue-based workflows, routing, and background processing.

The intention is to understand when to use each technology rather than treating them as interchangeable.

## 🐳 Infrastructure and Development Environment

The supporting infrastructure runs using Docker containers.

| Service | Purpose |
|---|---|
| PostgreSQL | Application database |
| Apache Kafka | Event streaming |
| Kafka UI | Kafka monitoring |
| RabbitMQ | Message broker |
| RabbitMQ Management | Queue monitoring |

Management interfaces:

- Kafka UI: `http://localhost:8085`
- RabbitMQ Management: `http://localhost:15672`

Actual ports and credentials depend on the local configuration.

## 🚀 Future Roadmap

InventoryHub is an evolving project. The following features are planned to extend it into a more complete enterprise-style application.

### Phase 1 — Core Backend

- Clean Architecture foundation
- ASP.NET Core Web API
- PostgreSQL integration
- Product management foundation
- Order management foundation
- Inventory adjustment workflows
- Complete automated test coverage

### Phase 2 — Messaging and Event-Driven Workflows

- Kafka producer integration
- RabbitMQ publisher integration
- Complete Kafka consumer workflows
- RabbitMQ order-created consumer
- Low-stock notification consumer
- Retry policies and dead-letter queues
- Idempotent message processing
- Transactional Outbox Pattern
- Integration testing for messaging

### Phase 3 — Advanced .NET and Distributed Systems

- CQRS implementation
- MediatR integration where appropriate
- Domain events and integration events
- Distributed transaction strategies
- Resilience patterns using Polly
- Caching with Redis
- API versioning
- Structured logging and distributed tracing
- OpenTelemetry integration

### Phase 4 — Security and Infrastructure

- Authentication and authorization
- Keycloak / OpenID Connect integration
- Role-based access control
- Dockerized application services
- Kubernetes deployment
- CI/CD pipelines
- Health checks and monitoring

### Phase 5 — Frontend Application

Build a modern Angular application with:

- Product management dashboard
- Inventory overview
- Stock movement history
- Order management
- Low-stock alerts
- Real-time event notifications
- Analytics and reporting

### Phase 6 — AI-Powered Features

Explore practical AI integration:

- Intelligent inventory forecasting
- Demand prediction
- Automated stock replenishment suggestions
- Natural-language inventory queries
- AI-powered operational insights
- LLM-powered workflows and automation

## 🧪 Testing Strategy

Testing will cover multiple layers:

- **Unit Tests:** Business rules and application services.
- **Integration Tests:** Database operations and infrastructure integrations.
- **API Tests:** HTTP endpoints and validation.
- **Messaging Tests:** Kafka and RabbitMQ publishing and consuming workflows.
- **End-to-End Tests:** Complete order and inventory business processes.

## 💡 What This Project Demonstrates

InventoryHub is intended to demonstrate practical experience with:

- Modern C# and .NET development
- Clean Architecture and SOLID principles
- REST API design
- Relational database design
- Event-driven architecture
- Distributed messaging systems
- Asynchronous programming
- Background workers
- Docker and containerized infrastructure
- Enterprise application design
- Testing and software quality

## 📌 Project Status

**Active Development**

InventoryHub is being developed incrementally. The current focus is on completing core inventory and order workflows and strengthening Kafka and RabbitMQ integration before moving toward more advanced distributed-system patterns.

---

**Built with C#, .NET, PostgreSQL, Apache Kafka, RabbitMQ, and Docker.**
