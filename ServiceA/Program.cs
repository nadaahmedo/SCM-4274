
using Grpc.Core;
using Grpc.Net.Client;
using ServiceB;
using CoreWCF;
using CoreWCF.Configuration;
using CoreWCF.Description;

using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using System.Collections.Concurrent;
using System.Security.Claims;

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.WebHost.UseUrls("http://0.0.0.0:5000");
// ===================================
// JWT Configuration
// ===================================

var jwtSecret = Environment.GetEnvironmentVariable("JWT_SECRET");
var jwtIssuer = Environment.GetEnvironmentVariable("JWT_ISSUER");
var jwtAudience = Environment.GetEnvironmentVariable("JWT_AUDIENCE");

if (string.IsNullOrWhiteSpace(jwtSecret) ||
    string.IsNullOrWhiteSpace(jwtIssuer) ||
    string.IsNullOrWhiteSpace(jwtAudience))
{
    throw new Exception("JWT environment variables are missing.");
}

var key = new SymmetricSecurityKey(
    Encoding.UTF8.GetBytes(jwtSecret));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,

            RoleClaimType = ClaimTypes.Role,
            ClockSkew = TimeSpan.Zero
        };

        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var token = context.Request.Query["access_token"];

                if (!string.IsNullOrEmpty(token) &&
                    context.HttpContext.Request.Path == "/ws")
                {
                    context.Token = token;
                }

                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireRole("Admin"));
});

// ===================================
// Existing Services
// ===================================

builder.Services.AddOpenApi();

builder.Services.AddServiceModelServices();
builder.Services.AddServiceModelMetadata();

builder.Services.AddSingleton<
    IServiceBehavior,
    UseRequestHeadersForMetadataAddressBehavior>();

builder.Services.AddSingleton<EnrolmentStore>();

builder.Services.AddSingleton<CapacityService.CapacityServiceClient>(_ =>
{
var serviceBUrl = Environment.GetEnvironmentVariable("SERVICE_B_URL")
    ?? "http://localhost:5001";

var channel = GrpcChannel.ForAddress(serviceBUrl);    return new CapacityService.CapacityServiceClient(channel);
});

builder.Services.AddSingleton<EnrolmentSoapService>();

var app = builder.Build();

// ===================================
// Authentication Middleware
// ===================================

app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// ===================================
// Store WebSocket subscribers
// ===================================

var subscribers =
    new ConcurrentDictionary<
        string,
        ConcurrentDictionary<Guid, WebSocket>>();

// ===================================
// Enable SOAP WSDL metadata
// ===================================

var metadataBehavior =
    app.Services.GetRequiredService<ServiceMetadataBehavior>();

metadataBehavior.HttpGetEnabled = true;

var enrolmentStore =
    app.Services.GetRequiredService<EnrolmentStore>();

var enrolments = enrolmentStore.Items;

var capacityClient =
    app.Services.GetRequiredService<
        CapacityService.CapacityServiceClient>();

// ===================================
// Send WebSocket notifications
// ===================================

async Task NotifySubscribers(
    string resourceId,
    Guid transactionId,
    string eventType)
{
    if (!subscribers.TryGetValue(resourceId, out var clients))
        return;

    try
    {
        var availability = await capacityClient.CheckAvailabilityAsync(
            new CapacityRequest
            {
                ResourceId = resourceId,
                Seats = 1
            });

        if (!availability.Success &&
            availability.Message != "Not enough seats")
            return;

        var notification = JsonSerializer.Serialize(new
        {
            transactionId = transactionId,
            resourceId = resourceId,
            eventType = eventType,
            remainingCapacity = availability.AvailableSeats
        });

        var bytes = Encoding.UTF8.GetBytes(notification);

        foreach (var client in clients)
        {
            var socket = client.Value;

            if (socket.State == WebSocketState.Open)
            {
                try
                {
                    await socket.SendAsync(
                        new ArraySegment<byte>(bytes),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None);
                }
                catch (WebSocketException)
                {
                    clients.TryRemove(client.Key, out _);
                }
            }
            else
            {
                clients.TryRemove(client.Key, out _);
            }
        }
    }
    catch (RpcException)
    {
        // Skip notification if Service B is unavailable
    }
}

// ===================================
// OpenAPI
// ===================================

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

// ===================================
// Home endpoint
// ===================================

app.MapGet("/", () =>
{
    return "Service A - Enrolment Transactions is running";
});

// ===================================
// GET all enrolments
// Requires valid JWT
// ===================================

app.MapGet("/enrolments", () =>
{
    return Results.Ok(enrolments);
})
.RequireAuthorization();

// ===================================
// POST - Create enrolment
// Requires valid JWT
// ===================================

app.MapPost("/enrolments", async (Enrolment request) =>
{
    if (request.Seats < 1)
        return Results.BadRequest("Seats must be at least 1.");

    if (request.Seats > 5)
        return Results.BadRequest("Maximum seats allowed is 5.");

    bool exists = enrolments.Any(e =>
        e.TeamId == request.TeamId &&
        e.CourseId == request.CourseId &&
        e.Status == "Active");

    if (exists)
        return Results.BadRequest(
            "This team already has an active enrolment for this course.");

    try
    {
        var response = await capacityClient.ReserveSeatsAsync(
            new CapacityRequest
            {
                ResourceId = request.ResourceId,
                Seats = request.Seats
            });

        if (!response.Success)
            return Results.BadRequest(response.Message);

        var enrolment = request with
        {
            Id = Guid.NewGuid(),
            Status = "Active"
        };

        enrolments.Add(enrolment);

        await NotifySubscribers(
            enrolment.ResourceId,
            enrolment.Id,
            "Created");

        return Results.Created(
            $"/enrolments/{enrolment.Id}", enrolment);
    }
    catch (RpcException ex)
    {
        return Results.Problem(
            $"Could not communicate with Service B: {ex.Status.Detail}",
            statusCode: 503);
    }
})
.RequireAuthorization();

// ===================================
// GET enrolment by ID
// Requires valid JWT
// ===================================

app.MapGet("/enrolments/{id:guid}", (Guid id) =>
{
    var enrolment = enrolments.FirstOrDefault(e => e.Id == id);

    return enrolment == null
        ? Results.NotFound()
        : Results.Ok(enrolment);
})
.RequireAuthorization();

// ===================================
// PUT - Update enrolment
// Admin only
// ===================================

app.MapPut("/enrolments/{id:guid}", async (Guid id, Enrolment request) =>
{
    var index = enrolments.FindIndex(e => e.Id == id);

    if (index == -1)
        return Results.NotFound();

    var current = enrolments[index];

    if (current.Status == "Cancelled")
        return Results.BadRequest("Cannot update a cancelled enrolment.");

    if (request.Seats < 1)
        return Results.BadRequest("Seats must be at least 1.");

    if (request.Seats > 5)
        return Results.BadRequest("Maximum seats allowed is 5.");

    bool exists = enrolments.Any(e =>
        e.Id != id &&
        e.TeamId == request.TeamId &&
        e.CourseId == request.CourseId &&
        e.Status == "Active");

    if (exists)
        return Results.BadRequest("Active enrolment already exists.");

    try
    {
        if (current.ResourceId == request.ResourceId)
        {
            int difference = request.Seats - current.Seats;

            if (difference > 0)
            {
                var reserve = await capacityClient.ReserveSeatsAsync(
                    new CapacityRequest
                    {
                        ResourceId = request.ResourceId,
                        Seats = difference
                    });

                if (!reserve.Success)
                    return Results.BadRequest(reserve.Message);
            }
            else if (difference < 0)
            {
                var release = await capacityClient.ReleaseSeatsAsync(
                    new CapacityRequest
                    {
                        ResourceId = current.ResourceId,
                        Seats = -difference
                    });

                if (!release.Success)
                    return Results.BadRequest(release.Message);
            }
        }
        else
        {
            var reserve = await capacityClient.ReserveSeatsAsync(
                new CapacityRequest
                {
                    ResourceId = request.ResourceId,
                    Seats = request.Seats
                });

            if (!reserve.Success)
                return Results.BadRequest(reserve.Message);

            var release = await capacityClient.ReleaseSeatsAsync(
                new CapacityRequest
                {
                    ResourceId = current.ResourceId,
                    Seats = current.Seats
                });

            if (!release.Success)
            {
                await capacityClient.ReleaseSeatsAsync(
                    new CapacityRequest
                    {
                        ResourceId = request.ResourceId,
                        Seats = request.Seats
                    });

                return Results.BadRequest(release.Message);
            }
        }

        enrolments[index] = current with
        {
            TeamId = request.TeamId,
            CourseId = request.CourseId,
            Seats = request.Seats,
            ResourceId = request.ResourceId
        };

        var updated = enrolments[index];

        await NotifySubscribers(
            updated.ResourceId,
            updated.Id,
            "Updated");

        if (current.ResourceId != updated.ResourceId)
        {
            await NotifySubscribers(
                current.ResourceId,
                current.Id,
                "Updated");
        }

        return Results.Ok(updated);
    }
    catch (RpcException ex)
    {
        return Results.Problem(
            $"Could not communicate with Service B: {ex.Status.Detail}",
            statusCode: 503);
    }
})
.RequireAuthorization("AdminOnly");

// ===================================
// DELETE - Cancel enrolment
// Admin only
// ===================================

app.MapDelete("/enrolments/{id:guid}", async (Guid id) =>
{
    var enrolment = enrolments.FirstOrDefault(e => e.Id == id);

    if (enrolment == null)
        return Results.NotFound();

    if (enrolment.Status == "Cancelled")
        return Results.BadRequest("Enrolment is already cancelled.");

    try
    {
        var response = await capacityClient.ReleaseSeatsAsync(
            new CapacityRequest
            {
                ResourceId = enrolment.ResourceId,
                Seats = enrolment.Seats
            });

        if (!response.Success)
            return Results.BadRequest(response.Message);

        var updated = enrolment with { Status = "Cancelled" };

        enrolments[enrolments.IndexOf(enrolment)] = updated;

        await NotifySubscribers(
            updated.ResourceId,
            updated.Id,
            "Cancelled");

        return Results.Ok(updated);
    }
    catch (RpcException ex)
    {
        return Results.Problem(
            $"Could not communicate with Service B: {ex.Status.Detail}",
            statusCode: 503);
    }
})
.RequireAuthorization("AdminOnly");

// ===================================
// WebSocket endpoint
// Requires valid JWT
// ===================================

app.UseWebSockets();

app.MapGet("/ws", async (HttpContext context) =>
{
    if (!context.WebSockets.IsWebSocketRequest)
    {
        context.Response.StatusCode = 400;
        await context.Response.WriteAsync("WebSocket request required");
        return;
    }

    using var socket =
        await context.WebSockets.AcceptWebSocketAsync();

    var buffer = new byte[1024];

    Guid clientId = Guid.NewGuid();
    string? subscribedResource = null;

    try
    {
        while (socket.State == WebSocketState.Open)
        {
            var result = await socket.ReceiveAsync(
                new ArraySegment<byte>(buffer),
                CancellationToken.None);

            if (result.MessageType == WebSocketMessageType.Close)
                break;

            string message = Encoding.UTF8.GetString(
                buffer, 0, result.Count);

            try
            {
                using var json = JsonDocument.Parse(message);

                string? action = json.RootElement
                    .GetProperty("action").GetString();

                string? resourceId = json.RootElement
                    .GetProperty("resourceId").GetString();

                bool validResource =
                    resourceId == "4274-R1" ||
                    resourceId == "4274-R2" ||
                    resourceId == "4274-R3";

                if (action != "subscribe" || !validResource)
                {
                    var error = Encoding.UTF8.GetBytes(
                        JsonSerializer.Serialize(new
                        {
                            type = "error",
                            message = "Invalid subscription"
                        }));

                    await socket.SendAsync(
                        new ArraySegment<byte>(error),
                        WebSocketMessageType.Text,
                        true,
                        CancellationToken.None);

                    continue;
                }

                if (subscribedResource != null &&
                    subscribers.TryGetValue(
                        subscribedResource, out var oldClients))
                {
                    oldClients.TryRemove(clientId, out _);
                }

                subscribedResource = resourceId;

                var resourceSubscribers = subscribers.GetOrAdd(
                    resourceId!,
                    _ => new ConcurrentDictionary<Guid, WebSocket>());

                resourceSubscribers[clientId] = socket;

                var ack = Encoding.UTF8.GetBytes(
                    JsonSerializer.Serialize(new
                    {
                        type = "subscribed",
                        resourceId = resourceId
                    }));

                await socket.SendAsync(
                    new ArraySegment<byte>(ack),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);
            }
            catch (JsonException)
            {
                var error = Encoding.UTF8.GetBytes(
                    """{"type":"error","message":"Invalid JSON"}""");

                await socket.SendAsync(
                    new ArraySegment<byte>(error),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);
            }
            catch (KeyNotFoundException)
            {
                var error = Encoding.UTF8.GetBytes(
                    """{"type":"error","message":"Missing action or resourceId"}""");

                await socket.SendAsync(
                    new ArraySegment<byte>(error),
                    WebSocketMessageType.Text,
                    true,
                    CancellationToken.None);
            }
        }
    }
    finally
    {
        if (subscribedResource != null &&
            subscribers.TryGetValue(
                subscribedResource, out var clients))
        {
            clients.TryRemove(clientId, out _);
        }

        if (socket.State == WebSocketState.Open ||
            socket.State == WebSocketState.CloseReceived)
        {
            await socket.CloseAsync(
                WebSocketCloseStatus.NormalClosure,
                "Connection closed",
                CancellationToken.None);
        }
    }
})
.RequireAuthorization();

// ===================================
// SOAP endpoint (No JWT)
// ===================================

app.UseServiceModel(serviceBuilder =>
{
    serviceBuilder.AddService<EnrolmentSoapService>();

    serviceBuilder.AddServiceEndpoint<
        EnrolmentSoapService,
        IEnrolmentSoapService>(
            new BasicHttpBinding(),
            "/EnrolmentSoap");
});

app.Run();
