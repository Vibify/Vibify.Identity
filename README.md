<a href="https://github.com/Vibify"><img src="https://raw.githubusercontent.com/Vibify/.github/master/assets/logo.svg" alt="Vibify" width="88" align="right"></a>

# Vibify.Identity

[![CI](https://github.com/Vibify/Vibify.Identity/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/Vibify/Vibify.Identity/actions/workflows/ci.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)

Users, authentication (JWT and refresh tokens), email confirmation and password reset. Part of [Vibify](https://github.com/Vibify), a microservices-based social media platform.

## Package access

Vibify packages live in GitHub Packages, which needs a token even for public packages. Create a [classic token](https://github.com/settings/tokens) with only the `read:packages` scope and set it once:

```bash
setx VIBIFY_PACKAGES_TOKEN <token>              # Windows, then open a new terminal
export VIBIFY_PACKAGES_TOKEN=<token>            # Linux and macOS
```

## Run

```bash
docker compose up --build
```

This builds Identity from source and starts one each of MongoDB, Redis, Kafka and Kafka Connect. No configuration is needed; copy `.env.example` to `.env` to enable emails and images.

| Endpoint | Address |
|---|---|
| Identity | http://localhost:8081 |
| MongoDB, Redis, Kafka | localhost:27017, localhost:6379, localhost:9094 (user and password `vibify`) |

The service repositories share these ports, so stop one stack before starting another. To run the whole platform, use [Vibify.Infrastructure](https://github.com/Vibify/Vibify.Infrastructure).

## Development

Run these in `server/`:

```bash
dotnet tool restore
dotnet build Vibify.Identity.sln
dotnet format Vibify.Identity.sln
dotnet test Vibify.Identity.sln       # integration and functional tests need Docker
```

## Structure

```text
server/
  src/     Vibify.Identity.Domain, .Application, .Infrastructure, .Presentation (API host), .Events (contracts for other services)
  tests/   unit, integration and functional tests per layer; projects ending in just .Tests hold helpers
```

The micro frontend will live next to it in `client/`.

## Releasing

Push a `server-v<version>` tag, for example `server-v1.1.0`. CI then publishes the `Vibify.Identity.Events` package and the `ghcr.io/vibify/identity-svc` image.

## Repositories

| Repository | Purpose |
|---|---|
| [Vibify.Common](https://github.com/Vibify/Vibify.Common) | Shared building blocks and test helpers, published as NuGet packages |
| [Vibify.Posts](https://github.com/Vibify/Vibify.Posts) | Posts, comments and likes |
| [Vibify.Chats](https://github.com/Vibify/Vibify.Chats) | Chats and real-time messaging (SignalR) |
| [Vibify.Follows](https://github.com/Vibify/Vibify.Follows) | Follower relationships and real-time follow notifications (SignalR) |
| [Vibify.Gateway](https://github.com/Vibify/Vibify.Gateway) | The nginx gateway in front of all Vibify services |
| [Vibify.Infrastructure](https://github.com/Vibify/Vibify.Infrastructure) | Docker Compose stacks that run the Vibify platform |

## License

This project is licensed under the [MIT License](LICENSE).
