\# SCM-4274 – Microservices and API Integration



\## Project Overview

This project implements a microservices-based Training Management System using REST API, gRPC, SOAP, WebSockets, JWT Authentication, Docker, and Kubernetes.



\## Project Structure



\- \*\*ServiceA:\*\* REST API, business rules, JWT authentication, SOAP endpoint, and WebSocket notifications.

\- \*\*ServiceB:\*\* gRPC service for resource capacity management.

\- \*\*TokenGenerator:\*\* Generates JWT tokens for User and Admin roles.

\- \*\*WebSocketClient:\*\* Client for connecting to the WebSocket endpoint.

\- \*\*SCM4274.Tests:\*\* Unit tests for gRPC capacity operations.

\- \*\*ServiceA.Tests:\*\* Unit tests for enrolment business rules.

\- \*\*k8s:\*\* Kubernetes deployment and configuration files.

\- \*\*build-and-deploy.ps1:\*\* Build, test, and deployment automation script.



\## Technologies Used



\- C# / .NET

\- ASP.NET Core Web API

\- gRPC

\- SOAP 1.1 / CoreWCF

\- WebSockets

\- JWT Authentication

\- Docker \& Docker Compose

\- Kubernetes

\- xUnit

\- Jenkins



\## Main Features



\### REST API

\- Create, read, update, and delete enrolments.

\- Validate seat limits.

\- Prevent duplicate active enrolments for the same team and course.

\- Integrate with ServiceB for capacity management.



\### gRPC

\- Check resource availability.

\- Reserve seats.

\- Release seats.

\- Reset resource capacity.



\### SOAP

\- SOAP 1.1 endpoint.

\- WSDL available at `/EnrolmentSoap?wsdl`.

\- Supports availability checking.



\### WebSockets

\- JWT-protected WebSocket connection.

\- Resource subscription.

\- Notifications for enrolment changes.



\### Security

\- JWT authentication.

\- User and Admin roles.

\- Admin-only update and delete operations.

\- Secrets are provided through environment variables and Kubernetes Secrets.



\## Running the Project Locally



\### 1. Configure Environment Variables



Set the following variables before running the services:



\- `JWT\_SECRET`

\- `JWT\_ISSUER`

\- `JWT\_AUDIENCE`



Do not commit actual secret values to GitHub.



\### 2. Run ServiceB



Navigate to the ServiceB directory and run:



```powershell

dotnet run

```



\### 3. Run ServiceA



Navigate to the ServiceA directory and run:



```powershell

dotnet run

```



\### 4. API Endpoints



\- REST API: `http://localhost:5000/enrolments`

\- SOAP WSDL: `http://localhost:5000/EnrolmentSoap?wsdl`

\- WebSocket: `ws://localhost:5000/ws?access\_token=YOUR\_TOKEN`



\## Running Tests



Run the test projects using:



```powershell

dotnet test ServiceA.Tests

dotnet test SCM4274.Tests

```



\## Docker



Build and run the containers using:



```powershell

docker compose up --build

```



\## Kubernetes



Deploy the application using:



```powershell

kubectl apply -f k8s/

```



The deployment uses:

\- ServiceA: NodePort 30080

\- ServiceB: ClusterIP 5001

\- Namespace: `scm-4274`



The JWT Kubernetes Secret is configured using:



```powershell

.\\k8s\\create-secret.ps1

```



\## Automated Build and Deployment



Run the PowerShell automation script from the project root:



```powershell

.\\build-and-deploy.ps1

```



This script builds the services, runs tests, builds Docker images, and deploys the application to Kubernetes.



\## GitHub Repository



https://github.com/nadaahmedo/SCM-4274



\## Notes



\- Configure the required environment variables before running the application.

\- Do not expose JWT tokens or secret values.

\- WebSocket notification testing has not been independently verified.

\- Jenkins pipeline setup and external access link are pending.



