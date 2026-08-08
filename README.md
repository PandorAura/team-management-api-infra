# team-management-api-infra

A simple ASP.NET Web API for managing users and projects. This repository provides a minimal team/project management backend with authentication, project CRUD, and email service support.

## Overview

TeamManagerAPI is a small RESTful API built with .NET 10 that supports user registration, authentication, and basic project management. It uses Entity Framework Core for data access and includes ready-to-use Docker and Docker Compose files for local development with MySQL.

## Features

- User registration and login (JWT-based authentication)
- Create, read, update, delete (CRUD) operations for projects
- EF Core migrations and an initial schema
- Email service integration (simple SMTP wrapper)
- Docker and docker-compose for local development

## Tech stack

- .NET 10 (ASP.NET Core Web API)
- Entity Framework Core
- MySQL (Dockerized examples included)
- Docker / Docker Compose

## Getting started

Prerequisites:

- .NET 10 SDK
- Docker (optional, for containerized local database)

Clone the repo and restore dependencies:

```bash
git clone <repo-url>
cd TeamManagerAPI
dotnet restore
```

## Configuration

Settings are in appsettings.json and appsettings.Development.json. Typical values to configure:

- `ConnectionStrings:DefaultConnection` — MySQL connection string
- `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` — JWT configuration
- SMTP settings under `Email` for outgoing mail

## Database & Migrations

This project includes EF Core migrations. To apply migrations and update the database:

```bash
dotnet ef database update
```

If you prefer to run MySQL in Docker, use the included `docker-compose.yml` which sets up database containers used by the API.

## Run locally

Using the .NET CLI:

```bash
dotnet run --project TeamManagerAPI.csproj
```

Or with Docker Compose (starts MySQL + the API):

```bash
docker compose up --build
```

## API Endpoints (overview)

- `POST /api/auth/register` — register a new user
- `POST /api/auth/login` — obtain JWT token
- `GET /api/projects` — list projects
- `POST /api/projects` — create project (authenticated)
- `GET /api/projects/{id}` — project details
- `PUT /api/projects/{id}` — update project
- `DELETE /api/projects/{id}` — delete project

See the controllers in the `controllers/` folder for details.

## Authentication

Authentication uses JWT tokens returned from the login endpoint. Protect routes by including the `Authorization: Bearer <token>` header.

## Development notes

- Database migrations are in the `Migrations/` folder.
- Application models live in `models/`.
- DTOs are in `dtos/` and services in `services/`.

## Docker Compose

This repository includes a `docker-compose.yml` that starts the API and several supporting services useful for development and testing.

Key services and ports exposed by the compose file:

- **mysql-master**: MySQL primary (image: `mysql:8.0`) — host port `3307` mapped to container `3306`. The DB name set in the compose file is `teamflow`.
- **mysql-slave**: MySQL replica — host port `3308` mapped to container `3306`.
- **phpmyadmin**: phpMyAdmin UI on host port `8081`.
- **webapp**: the API container; the compose file sets `ASPNETCORE_ENVIRONMENT=Development` and `ASPNETCORE_URLS=http://+:8080`.
- **nginx**: reverse proxy exposing host ports `8080` (HTTP) and `8443` (HTTPS).
- **mailhog**: SMTP/web UI on `1025` (SMTP) and `8025` (UI).
- **elasticsearch**: on host port `9200`.
- **kibana**: on host port `5601`.
- **redis**: on host port `6379`.

Example connection string used by the `webapp` service inside the Docker network (see `docker-compose.yml`):

```
server=mysql-master;port=3306;database=teamflow;user=root;password=root123
```

To start the full stack locally:

```bash
docker compose up --build
```

If you only want the database services (MySQL + phpMyAdmin):

```bash
docker compose up mysql-master mysql-slave phpmyadmin
```

Volumes defined in the compose file persist MySQL data across restarts: `mysql-master-data` and `mysql-slave-data`.
