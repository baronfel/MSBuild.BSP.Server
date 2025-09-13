# AI Agent Guide for MSBuild BSP Server

This document provides guidance for AI agents and LLMs working with the MSBuild Build Server Protocol implementation.

## Project Overview

This is a **Build Server Protocol (BSP) server for MSBuild** written in **F#** using:
- **StreamJsonRpc** for JSON-RPC communication over stdin/stdout
- **System.Text.Json** for serialization (NOT Newtonsoft.Json)
- **Microsoft.Build.Locator** for dynamic MSBuild discovery
- **NuGet Central Package Management** (CPM) for dependencies

## Architecture Understanding

### Three-Layer Architecture

1. **BuildServerProtocol/** - Core BSP protocol definitions
2. **MSBuild.BSP.Abstractions/** - MSBuild-specific abstractions (extensibility layer)
3. **MSBuild.BSP/** - Concrete server implementation

**Key Principle**: External integrators should depend on `MSBuild.BSP.Abstractions` only, not the concrete implementation.

### File Compilation Order (Important!)

F# requires files to be compiled in dependency order. Current order in project files:
- `MSBuildProviders.fs` → `MSBuildBspServer.fs` → `Program.fs`

## Common Development Tasks

### Adding New BSP Methods

1. **Add to protocol layer** (`BuildServerProtocol/`):
   ```fsharp
   // In Datatypes.fs
   type NewMethodParams = { ... }
   type NewMethodResult = { ... }

   // In Interfaces.fs
   [<JsonRpcMethod("newMethod")>]
   abstract member NewMethod: NewMethodParams -> Task<NewMethodResult>
   ```

2. **Implement in server** (`MSBuild.BSP/MSBuildBspServer.fs`):
   ```fsharp
   member _.NewMethod(params: NewMethodParams) =
       task {
           // Implementation
           return { ... }
       }
   ```

### Working with Dependencies

**CRITICAL**: MSBuild packages must use `ExcludeAssets="runtime"` when using Microsoft.Build.Locator:

```xml
<PackageReference Include="Microsoft.Build" ExcludeAssets="runtime" />
<PackageReference Include="Microsoft.Build.Framework" ExcludeAssets="runtime" />
<PackageReference Include="Microsoft.Build.Utilities.Core" ExcludeAssets="runtime" />
```

Package versions are managed centrally in `Directory.Packages.props`. Do not specify versions in individual project files.

### JSON Serialization Guidelines

**Use System.Text.Json attributes** (not Newtonsoft.Json):

```fsharp
type MyType =
    {
        [<JsonPropertyName("fieldName")>]
        FieldName: string

        [<JsonPropertyName("optionalField")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        OptionalField: string option
    }
```

**Enum serialization**:
```fsharp
[<JsonConverter(typeof<JsonStringEnumConverter>)>]
type MyEnum = Value1 | Value2
```

## Build and Run Commands

### Building
```bash
dotnet build
```

### Running the Server
```bash
dotnet run --project MSBuild.BSP
```

### Testing Communication
The server communicates via stdin/stdout JSON-RPC. Use tools like:
```bash
echo '{"jsonrpc":"2.0","id":1,"method":"build/initialize","params":{...}}' | dotnet run --project MSBuild.BSP
```

## Common Issues and Solutions

### Build Errors

**"ExcludeAssets runtime" error from MSBuildLocator**:
- Ensure all Microsoft.Build.* packages have `ExcludeAssets="runtime"`

**"PackageReference items do not define PackageVersion" (CPM error)**:
- Add missing packages to `Directory.Packages.props`
- Remove version numbers from individual project files

**F# compilation errors about undefined types**:
- Check file compilation order in `.fsproj` files
- Ensure proper `open` statements at file tops

### Runtime Issues

**Server not responding to JSON-RPC calls**:
- Verify JSON format matches BSP specification
- Check that JsonRpcMethod attributes match method names
- Ensure server is reading from stdin correctly

## Development Best Practices

### F# Code Style
- Use immutable data structures where possible
- Prefer `task { }` computation expressions for async operations
- Use meaningful parameter names (avoid `params` as it's reserved)
- Follow F# naming conventions (PascalCase for types, camelCase for values)

### BSP Protocol Implementation
- Always implement required BSP lifecycle methods: `build/initialize`, `build/initialized`, `build/shutdown`, `build/exit`
- Use proper BSP status codes: `Ok = 1`, `Error = 2`, `Cancelled = 3`
- Include `originId` in responses when provided in requests
- Follow BSP URI conventions: `file://path/to/project.csproj#TargetName`

### Error Handling
- Catch MSBuild exceptions and convert to BSP diagnostics
- Use appropriate BSP message types: `Error = 1`, `Warning = 2`, `Information = 3`, `Log = 4`
- Provide meaningful error messages to clients

### Extension Points
When adding extensibility:
- Define interfaces in `MSBuild.BSP.Abstractions`
- Provide default implementations in `MSBuild.BSP`
- Use dependency injection patterns where appropriate
- Document interface contracts clearly

## Testing Strategy

### Unit Tests
- Test BSP type serialization/deserialization
- Test MSBuild ↔ BSP type conversions
- Mock MSBuild operations for isolated testing

### Integration Tests
- Test full BSP communication flow
- Test with real MSBuild projects
- Validate against BSP specification compliance

### Manual Testing
- Use BSP-compatible IDEs (VS Code with BSP extensions)
- Test with various project types (.csproj, .fsproj, .vbproj)
- Verify multi-target project handling

## Debugging Tips

### JSON-RPC Communication
- Log all incoming/outgoing messages for debugging
- Use tools like `jq` to format JSON for readability
- Validate JSON against BSP schema

### MSBuild Integration
- Enable MSBuild logging to understand build behavior
- Use MSBuild structured logs for detailed analysis
- Test with different MSBuild versions and SDKs

### F# Debugging
- Use `printfn` for quick debugging (remove before commit)
- Leverage F# Interactive for rapid prototyping
- Use pattern matching exhaustively to catch edge cases

## Resources

- [Build Server Protocol Specification](https://build-server-protocol.github.io/)
- [StreamJsonRpc Documentation](https://github.com/microsoft/vs-streamjsonrpc/blob/main/doc/index.md)
- [System.Text.Json Documentation](https://docs.microsoft.com/en-us/dotnet/standard/serialization/system-text-json-overview)
- [Microsoft.Build API Documentation](https://docs.microsoft.com/en-us/dotnet/api/microsoft.build)
- [F# Language Reference](https://docs.microsoft.com/en-us/dotnet/fsharp/language-reference/)

## Quick Reference

### BSP Method Signatures
```fsharp
// Required lifecycle methods
build/initialize: InitializeBuildParams -> InitializeBuildResult
build/initialized: unit -> unit
build/shutdown: unit -> obj
build/exit: unit -> unit

// Core build methods
workspace/buildTargets: unit -> WorkspaceLoadTargetsResult
buildTarget/compile: CompileParams -> CompileResult

// Client notifications
build/showMessage: ShowMessageParams -> unit
build/logMessage: LogMessageParams -> unit
build/publishDiagnostics: PublishDiagnosticsParams -> unit
```

### Project File Structure
```
BuildServerProtocol/
├── Datatypes.fs           # BSP data types with JSON attributes
└── Interfaces.fs          # IBuildServer/IBuildClient with RPC attributes

MSBuild.BSP.Abstractions/
└── Library.fs             # MSBuild interfaces and helper functions

MSBuild.BSP/
├── MSBuildProviders.fs    # Concrete provider implementations
├── MSBuildBspServer.fs    # Main BSP server class
└── Program.fs             # Entry point with MSBuildLocator setup
```

Remember: This is a **production-ready BSP server implementation**. Maintain compatibility with the BSP specification and follow established patterns when extending functionality.