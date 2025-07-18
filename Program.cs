var builder = WebApplication.CreateBuilder(args);
   // Configure logging - Force all console logging to stderr to avoid interfering with MCP
        builder.Logging.AddConsole(options =>
        {
            options.LogToStandardErrorThreshold = LogLevel.Trace;
        });
        // Register MCP server with SSE transport
        builder.Services
            .AddMcpServer()
            .WithToolsFromAssembly();

    var app = builder.Build();
 // Map MCP endpoints - this creates the /sse endpoint for SSE connections
        app.MapMcp();

app.Run();
