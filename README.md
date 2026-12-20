# SCM-4274 – Microservices and API Integration

## 1. Project Overview

This project implements a microservices-based Training Management System using REST API, gRPC, SOAP, WebSockets, JWT Authentication, Docker, Kubernetes, and Jenkins.

## 2. Project Structure

- **ServiceA:** REST API, enrolment business rules, JWT authentication, SOAP endpoint, and WebSocket notifications.
- **ServiceB:** gRPC service for resource capacity management.
- **TokenGenerator:** Generates JWT tokens for User and Admin roles.
- **WebSocketClient:** Client for testing WebSocket connections.
- **SCM4274.Tests:** Unit tests for gRPC capacity operations.
- **ServiceA.Tests:** Unit tests for enrolment business rules.
- **k8s:** Kubernetes deployment and configuration files.
- **build-and-deploy.ps1:** Build, test, and deployment automation script.
- **Jenkinsfile:** Jenkins CI/CD pipeline.

## 3. Technologies and Dependency Versions

- C# / .NET 11.0
- ASP.NET Core Web API
- CoreWCF.Http 1.9.2
- CoreWCF.Primitives 1.9.2
- Google.Protobuf 3.37.1
- Grpc.Net.Client 2.85.0
- Grpc.Tools 2.85.0
- Grpc.AspNetCore 2.64.0
- Microsoft.AspNetCore.Authentication.JwtBearer 11.0.1
- Microsoft.AspNetCore.OpenApi 11.0.1
- Microsoft.Bcl.Cryptography 11.0.0-rc.3.26522.148
- System.IdentityModel.Tokens.Jwt 8.25.0
- xUnit

## 4. Initial Resource Capacities

| Resource ID | Initial Capacity |
|---|---:|
| R1 | 4294 |
| R2 | 4299 |
| R3 | 4304 |

## 5. Business Rules

- Maximum enrolment limit: 5 seats per enrolment.
- Only one active enrolment is allowed for the same team and course.
- Resource availability is checked through ServiceB.
- Seats are reserved when an enrolment is created and released when an enrolment is cancelled.

## 6. Main Features

### REST API
- Create, read, update, and delete enrolments.
- Validate seat limits.
- Prevent duplicate active enrolments for the same team and course.
- Integrate with ServiceB for capacity management.

### gRPC
- Check resource availability.
- Reserve seats.
- Release seats.
- Reset resource capacity.

### SOAP
- SOAP 1.1 endpoint.
- WSDL available at `/EnrolmentSoap?wsdl`.
- Supports availability checking.

### WebSockets
- JWT-protected WebSocket connection.
- Resource subscription.
- Notifications for enrolment changes.

### Security
- JWT authentication.
- User and Admin roles.
- Admin-only update and delete operations.
- Secrets are provided through environment variables and Kubernetes Secrets.

## 7. Local Setup

Install the required .NET SDK and Docker Desktop.

Configure the following environment variables before running the services:

- `JWT_SECRET`
- `JWT_ISSUER`
- `JWT_AUDIENCE`

Never commit actual secret values to GitHub.

### Run ServiceB

```powershell
dotnet run --project ServiceB
```

### Run ServiceA

```powershell
dotnet run --project ServiceA
```

### API Endpoints

- REST API: `http://localhost:5000/enrolments`
- SOAP WSDL: `http://localhost:5000/EnrolmentSoap?wsdl`
- WebSocket: `ws://localhost:5000/ws?access_token=YOUR_TOKEN`

## 8. JWT


### Testing Dependencies

Both test projects target .NET 11.0.

| Package | Version |
|---|---:|
| coverlet.collector | 6.0.4 |
| Microsoft.NET.Test.Sdk | 17.14.1 |
| xunit | 2.9.3 |
| xunit.runner.visualstudio | 3.1.5 |

### Test Projects

- **ServiceA.Tests:** Tests enrolment business rules.
- **SCM4274.Tests:** Tests gRPC capacity operations.

Run all tests:

```powershell
dotnet test ServiceA.Tests
dotnet test SCM4274.Tests
```