
using Yarp.ReverseProxy;

var builder = WebApplication.CreateBuilder(args);

// YARP Reverse Proxy config (in-memory for demo)
builder.Services.AddReverseProxy()
    .LoadFromMemory(
        new[]
        {
            new RouteConfig()
            {
                RouteId = "products-route",
                ClusterId = "products-cluster",
                Match = new RouteMatch
                {
                    Path = "/api/products/{**catch-all}"
                }
            },
            new RouteConfig()
            {
                RouteId = "orders-route",
                ClusterId = "orders-cluster",
                Match = new RouteMatch
                {
                    Path = "/api/orders/{**catch-all}"
                }
            }
        },
        new[]
        {
            new ClusterConfig()
            {
                ClusterId = "products-cluster",
                Destinations = new Dictionary<string, DestinationConfig>
                {
                    { "productService", new DestinationConfig() { Address = "http://localhost:5001/" } }
                }
            },
            new ClusterConfig()
            {
                ClusterId = "orders-cluster",
                Destinations = new Dictionary<string, DestinationConfig>
                {
                    { "orderService", new DestinationConfig() { Address = "http://localhost:5002/" } }
                }
            }
        }
    );

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Gateway sadece proxy yapıyor
app.MapReverseProxy();

app.Run();
