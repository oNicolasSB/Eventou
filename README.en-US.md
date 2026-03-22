[![pt-BR](https://img.shields.io/badge/lang-pt--BR-red.svg)](README.md)
[![en-US](https://img.shields.io/badge/lang-en--US-green.svg)](README.en-US.md)

A general-purpose event management system for movies, shows, lectures, theater plays, and similar events.

Note: this is a personal project created for learning and software development practice.
It is used to practice concepts such as Modular Monoliths, CQRS, DDD, and Clean Architecture.

# System modules:
- Events
- Ticketing
- Attendance
- User

# Architecture:
- Modular Monoliths
- CQRS
- DDD
- Clean Architecture

The application uses a single database, but each module has its own schema, ensuring separation of data and responsibilities.

# Technologies used:
- .NET 10
- Entity Framework Core
- MassTransit (message broker)
- Keycloak (identity provider)
- PostgreSQL (database)
- Valkey (caching)
- Serilog (logging)

# Observability:
- Grafana Loki (log aggregation)
- Grafana Tempo (trace aggregation)
- Prometheus (monitoring)
- OpenTelemetry (observability)

Initially, only Grafana Loki will be used for log aggregation, but the plan is to evolve to a more complete observability solution using Grafana Tempo and Prometheus.