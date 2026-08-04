using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using System.Threading.RateLimiting;
using Yarp.ReverseProxy.Configuration;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .CreateLogger();
builder.Host.UseSerilog();

// ─── JWT Validation ───────────────────────────────────────
var jwtSecret = builder.Configuration["Jwt:Secret"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret)),
            ValidateIssuer = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidateAudience = true,
            ValidAudience = builder.Configuration["Jwt:Audience"],
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// ─── Rate Limiting ────────────────────────────────────────
builder.Services.AddRateLimiter(opt =>
{
    opt.AddFixedWindowLimiter("global", lOpt =>
    {
        lOpt.PermitLimit = 100;
        lOpt.Window = TimeSpan.FromMinutes(1);
        lOpt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        lOpt.QueueLimit = 10;
    });
    opt.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// ─── CORS ────────────────────────────────────────────
var corsOrigins = builder.Configuration["Cors:Origins"]?.Split(',') ?? new[] { "http://localhost:3000", "http://casino-frontend:80" };

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CasinoPolicy", policy =>
        policy.WithOrigins(corsOrigins)
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials());
});

// ─── YARP Reverse Proxy ───────────────────────────────────
//builder.Services.AddReverseProxy().LoadFromConfig(builder.Configuration.GetSection("ReverseProxy"));
builder.Services.AddReverseProxy().LoadFromMemory(GetRoutes(builder.Configuration), GetClusters(builder.Configuration));

var app = builder.Build();

app.UseRateLimiter();
app.UseCors("CasinoPolicy");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "healthy", service = "ApiGateway" }));
app.MapReverseProxy();

app.Run();



// ═══════════════════════════════════════════════════════════
// Métodos helper para construir la configuración desde ENV
// ═══════════════════════════════════════════════════════════

RouteConfig[] GetRoutes(IConfiguration config)
{
    var routes = new List<RouteConfig>();

    // Auth Service - SIN autorización (login/register públicos)
    if (!string.IsNullOrEmpty(config["Services__Auth"]))
    {
        routes.Add(new RouteConfig
        {
            RouteId = "auth-route",
            ClusterId = "auth-cluster",
            Match = new RouteMatch
            {
                Path = "/api/auth/{**catch-all}"
            },
            Transforms = CreatePathRemovePrefix("/api")
        });
    }

    // Control Service - Upload endpoints (CON autorización)
    if (!string.IsNullOrEmpty(config["Services__Control"]))
    {
        routes.Add(new RouteConfig
        {
            RouteId = "upload-route",
            ClusterId = "control-cluster",
            AuthorizationPolicy = "default",
            Match = new RouteMatch
            {
                Path = "/api/upload/{**catch-all}"
            },
            Transforms = CreatePathRemovePrefix("/api")
        });
    }

    // BulkLoad Service - Solo si se necesita exponer endpoints HTTP
    //if (!string.IsNullOrEmpty(config["Services__BulkLoad"]))
    //{
    //    routes.Add(new RouteConfig
    //    {
    //        RouteId = "bulkload-route",
    //        ClusterId = "bulkload-cluster",
    //        AuthorizationPolicy = "default",
    //        Match = new RouteMatch
    //        {
    //            Path = "/api/bulkload/{**catch-all}"
    //        },
    //        Transforms = CreatePathRemovePrefix("/api")
    //    });
    //}

    // Notification Service - Solo si se necesita exponer endpoints HTTP
    //if (!string.IsNullOrEmpty(config["Services__Notification"]))
    //{
    //    routes.Add(new RouteConfig
    //    {
    //        RouteId = "notification-route",
    //        ClusterId = "notification-cluster",
    //        AuthorizationPolicy = "default",
    //        Match = new RouteMatch
    //        {
    //            Path = "/api/notification/{**catch-all}"
    //        },
    //        Transforms = CreatePathRemovePrefix("/api")
    //    });
    //}

    return routes.ToArray();
}

ClusterConfig[] GetClusters(IConfiguration config)
{
    var clusters = new List<ClusterConfig>();

    if (!string.IsNullOrEmpty(config["Services__Auth"]))
    {
        clusters.Add(new ClusterConfig
        {
            ClusterId = "auth-cluster",
            Destinations = new Dictionary<string, DestinationConfig>
            {
                ["auth"] = new DestinationConfig { Address = config["Services__Auth"]! }
            }
        });
    }

    if (!string.IsNullOrEmpty(config["Services__Control"]))
    {
        clusters.Add(new ClusterConfig
        {
            ClusterId = "control-cluster",
            Destinations = new Dictionary<string, DestinationConfig>
            {
                ["control"] = new DestinationConfig { Address = config["Services__Control"]! }
            }
        });
    }

    //if (!string.IsNullOrEmpty(config["Services__BulkLoad"]))
    //{
    //    clusters.Add(new ClusterConfig
    //    {
    //        ClusterId = "bulkload-cluster",
    //        Destinations = new Dictionary<string, DestinationConfig>
    //        {
    //            ["bulkload"] = new DestinationConfig { Address = config["Services__BulkLoad"]! }
    //        }
    //    });
    //}

    //if (!string.IsNullOrEmpty(config["Services__Notification"]))
    //{
    //    clusters.Add(new ClusterConfig
    //    {
    //        ClusterId = "notification-cluster",
    //        Destinations = new Dictionary<string, DestinationConfig>
    //        {
    //            ["notification"] = new DestinationConfig { Address = config["Services__Notification"]! }
    //        }
    //    });
    //}

    return clusters.ToArray();
}

// Helper para crear el transform de eliminación de prefijo
IReadOnlyList<IReadOnlyDictionary<string, string>> CreatePathRemovePrefix(string prefix)
{
    return new[]
    {
        new Dictionary<string, string>
        {
            { "PathRemovePrefix", prefix }
        } as IReadOnlyDictionary<string, string>
    };
}