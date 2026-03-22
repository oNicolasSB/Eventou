[![pt-BR](https://img.shields.io/badge/lang-pt--BR-green.svg)](README.md)
[![en-US](https://img.shields.io/badge/lang-en--US-red.svg)](README.en-US.md)

Sistema de gestão de eventos de uso geral (filmes, shows, palestras, peças teatrais e similares).

Obs: Este é um projeto pessoal, criado para fins de aprendizado e prática de desenvolvimento de software.
Nele pratico os conceitos de Monolitos Modulares, CQRS, DDD e Clean Architecture.

# Modulos do sistema:
- Eventos (Events)
- Ingressos (Ticketing)
- Presença (Attendance)
- Usuário (User)

# Arquitetura:
- Monolitos Modulares
- CQRS
- DDD
- Clean Architecture
A aplicação tem um único banco mas cada módulo tem seu próprio schema, garantindo a separação de dados e responsabilidades.

# Tecnologias utilizadas:
- .NET 10
- Entity Framework Core
- MassTransit (message broker)
- Keycloak (identity provider)
- PostgreSQL (banco de dados)
- Valkey (caching)
- Serilog (logging)

# Observabilidade:
- Grafana Loki (Centralização de logs)
- Grafana Tempo (Centralização de traces)
- Prometheus (Monitoramento)
- OpenTelemetry (Observabilidade)
Inicialmente, será utilizado apenas o Grafana Loki para centralização de logs, mas a ideia é evoluir para uma solução mais completa de observabilidade utilizando o Grafana Tempo e o Prometheus.