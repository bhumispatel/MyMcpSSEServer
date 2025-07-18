# MyMcpSSEServer
C# implementation for MCP server

# to run
dotnet run

# add mcp server to AI agent
{
  "mcpServers": {
    "my-mcp-server": {
      "serverUrl": "http://localhost:5000/sse",
      "disabled": false
    }
  }
}
