# MSBuild Build Server Protocol Server

A [Build Server Protocol (BSP)](https://build-server-protocol.github.io/) implementation for MSBuild that provides a long-lived build agent for .NET projects. This server enables IDEs and other tools to interact with MSBuild projects through a standardized protocol over JSON-RPC.

## Overview

The Build Server Protocol is a language-agnostic protocol for IDEs and build tools to communicate about compile, test, run, and debugging requests. This implementation provides a BSP server specifically designed for MSBuild-based projects (.csproj, .fsproj, .vbproj).

### Key Features

- **Long-lived Build Agent**: Maintains MSBuild state across multiple operations
- **Standardized Protocol**: Implements BSP 2.1.0 specification
- **MSBuild Integration**: Uses Microsoft.Build.Locator for dynamic MSBuild discovery
- **JSON-RPC Communication**: Uses StreamJsonRpc over stdin/stdout
- **Modern Serialization**: Uses System.Text.Json for optimal performance
- **Extensible Architecture**: Provides abstractions for custom implementations

## Architecture

The project is organized into three main components:

### 1. BuildServerProtocol
**Core BSP protocol definitions and interfaces**
- Defines all BSP data types (BuildTarget, CompileParams, Diagnostic, etc.)
- Provides IBuildServer and IBuildClient interfaces with StreamJsonRpc attributes
- Uses System.Text.Json for serialization

### 2. MSBuild.BSP.Abstractions
**MSBuild-specific abstractions and extensibility layer**
- Defines MSBuild-specific types (MSBuildDiagnostic, MSBuildTarget)
- Provides interfaces for extensibility:
  - `IMSBuildProjectProvider` - Project loading and analysis
  - `IMSBuildCompiler` - Build execution
  - `IMSBuildWorkspaceProvider` - Workspace discovery
- Contains helper functions for MSBuild ↔ BSP type conversion
- **External Integration Point**: Take a dependency on this project to build custom BSP integrations

### 3. MSBuild.BSP
**Main BSP server implementation**
- Concrete implementations of abstraction interfaces
- MSBuildBspServer class implementing IBuildServer
- Entry point with Microsoft.Build.Locator setup
- Uses ExcludeAssets="runtime" for MSBuild packages per MSBuildLocator requirements

## Quick Start

### Prerequisites
- .NET 10.0 or later
- MSBuild (typically installed with Visual Studio or .NET SDK)

### Building
```bash
dotnet build
```

### Running the Server
```bash
dotnet run --project MSBuild.BSP
```

The server communicates over stdin/stdout using JSON-RPC. It will wait for BSP initialization messages.

### Basic BSP Communication Flow

1. **Initialize**: Client sends `build/initialize` with workspace root URI
2. **Build Targets**: Client requests `workspace/buildTargets` to discover available targets
3. **Compile**: Client sends `buildTarget/compile` to build specific targets
4. **Diagnostics**: Server publishes `build/publishDiagnostics` for compilation errors/warnings

## Example Usage

Here's how a BSP client would initialize and compile a project:

```json
// 1. Initialize
{
  "jsonrpc": "2.0",
  "id": 1,
  "method": "build/initialize",
  "params": {
    "displayName": "My IDE",
    "version": "1.0.0",
    "bspVersion": "2.1.0",
    "rootUri": "file:///path/to/workspace",
    "capabilities": {
      "languageIds": ["csharp", "fsharp"]
    }
  }
}

// 2. Discover build targets
{
  "jsonrpc": "2.0",
  "id": 2,
  "method": "workspace/buildTargets"
}

// 3. Compile a target
{
  "jsonrpc": "2.0",
  "id": 3,
  "method": "buildTarget/compile",
  "params": {
    "targets": [
      {"uri": "file:///path/to/project.csproj#Build"}
    ]
  }
}
```

## Supported BSP Methods

### Server → Client
- `build/initialize` - Initialize the build server
- `build/initialized` - Notify initialization complete
- `build/shutdown` - Shutdown the server
- `build/exit` - Exit the server process
- `workspace/buildTargets` - Get available build targets
- `buildTarget/compile` - Compile build targets

### Client → Server (Notifications)
- `build/showMessage` - Display messages to user
- `build/logMessage` - Log messages for debugging
- `build/publishDiagnostics` - Publish compilation diagnostics

## Development

### Project Structure
```
├── BuildServerProtocol/          # Core BSP protocol definitions
│   ├── Datatypes.fs             # BSP data types
│   └── Interfaces.fs            # IBuildServer/IBuildClient interfaces
├── MSBuild.BSP.Abstractions/    # MSBuild-specific abstractions
│   └── Library.fs               # Interfaces and helper functions
├── MSBuild.BSP/                 # Main server implementation
│   ├── MSBuildProviders.fs      # Concrete provider implementations
│   ├── MSBuildBspServer.fs      # Main BSP server class
│   └── Program.fs               # Entry point
└── README.md
```

### Dependencies

The project uses NuGet Central Package Management (CPM). Package versions are defined in `Directory.Packages.props`:

- **StreamJsonRpc**: JSON-RPC communication
- **Microsoft.Build.\***: MSBuild integration (with ExcludeAssets="runtime")
- **Microsoft.Build.Locator**: Dynamic MSBuild discovery

### Extending the Server

To create custom implementations, reference the `MSBuild.BSP.Abstractions` project and implement the provided interfaces:

```fsharp
open MSBuild.BSP.Abstractions

type MyCustomProjectProvider() =
    interface IMSBuildProjectProvider with
        member _.LoadProject(path) = (* custom implementation *)
        // ... implement other members
```

## Contributing

This project follows F# coding conventions and uses:
- System.Text.Json for serialization
- StreamJsonRpc for communication
- Microsoft.Build APIs for project interaction
- NuGet Central Package Management

## License

[Add your license information here]

## Related Projects

- [Build Server Protocol Specification](https://build-server-protocol.github.io/)
- [StreamJsonRpc](https://github.com/microsoft/vs-streamjsonrpc)
- [Microsoft.Build](https://github.com/dotnet/msbuild)
