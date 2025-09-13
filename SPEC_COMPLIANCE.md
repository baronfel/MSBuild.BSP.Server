# BSP 2.1.0 Specification Compliance

This document tracks the implementation status of Build Server Protocol 2.1.0 specification endpoints and data structures in the MSBuild BSP server.

**Legend:**
- ✅ **Implemented** - Fully implemented and tested
- ⚠️ **Partial** - Partially implemented or basic implementation
- ❌ **Not Implemented** - Not yet implemented
- 🔄 **Planned** - Planned for future implementation

## Core Lifecycle Methods

| Method | Status | Implementation Location | Notes |
|--------|--------|------------------------|-------|
| `build/initialize` | ✅ | `MSBuildBspServer.fs` | Initializes server with workspace root |
| `build/initialized` | ✅ | `MSBuildBspServer.fs` | Notification that client finished initialization |
| `build/shutdown` | ✅ | `MSBuildBspServer.fs` | Graceful shutdown |
| `build/exit` | ✅ | `MSBuildBspServer.fs` | Force exit server process |

## Workspace Methods

| Method | Status | Implementation Location | Notes |
|--------|--------|------------------------|-------|
| `workspace/buildTargets` | ✅ | `MSBuildBspServer.fs` | Returns MSBuild project targets |
| `workspace/reload` | ❌ | - | Reload workspace after changes |

## Build Target Methods

| Method | Status | Implementation Location | Notes |
|--------|--------|------------------------|-------|
| `buildTarget/compile` | ✅ | `MSBuildBspServer.fs` | Compiles specified build targets |
| `buildTarget/test` | ❌ | - | Run tests for build targets |
| `buildTarget/run` | ❌ | - | Run executable targets |
| `buildTarget/sources` | ❌ | - | Get source files for targets |
| `buildTarget/inverseSources` | ❌ | - | Find targets containing source file |
| `buildTarget/dependencySources` | ❌ | - | Get dependency source files |
| `buildTarget/dependencyModules` | ❌ | - | Get dependency modules |
| `buildTarget/resources` | ❌ | - | Get resource files |
| `buildTarget/outputPaths` | ❌ | - | Get output paths |
| `buildTarget/cleanCache` | ❌ | - | Clean target cache |

## Debug Methods

| Method | Status | Implementation Location | Notes |
|--------|--------|------------------------|-------|
| `debugSession/start` | ❌ | - | Start debug session |
| `buildTarget/jvmRunEnvironment` | ❌ | - | N/A for .NET |
| `buildTarget/jvmTestEnvironment` | ❌ | - | N/A for .NET |

## Client Notifications (Server → Client)

| Method | Status | Implementation Location | Notes |
|--------|--------|------------------------|-------|
| `build/showMessage` | ⚠️ | `Interfaces.fs` | Interface defined, not used |
| `build/logMessage` | ⚠️ | `Interfaces.fs` | Interface defined, not used |
| `build/publishDiagnostics` | ⚠️ | `Interfaces.fs` | Interface defined, not used |
| `build/taskStart` | ❌ | - | Task progress notifications |
| `build/taskProgress` | ❌ | - | Task progress updates |
| `build/taskFinish` | ❌ | - | Task completion notifications |

## Data Structures Implementation Status

### Core Types

| Type | Status | Implementation Location | Notes |
|------|--------|------------------------|-------|
| `BuildClientCapabilities` | ✅ | `Datatypes.fs` | Client capability declaration |
| `BuildServerCapabilities` | ✅ | `Datatypes.fs` | Server capability declaration |
| `BuildTarget` | ✅ | `Datatypes.fs` | Build target metadata |
| `BuildTargetCapabilities` | ✅ | `Datatypes.fs` | Per-target capabilities |
| `BuildTargetIdentifier` | ✅ | `Datatypes.fs` | Unique target identifier |
| `StatusCode` | ✅ | `Datatypes.fs` | Operation status codes |

### Request/Response Types

| Type | Status | Implementation Location | Notes |
|------|--------|------------------------|-------|
| `InitializeBuildParams` | ✅ | `Datatypes.fs` | Build initialization parameters |
| `InitializeBuildResult` | ✅ | `Datatypes.fs` | Build initialization response |
| `WorkspaceLoadTargetsResult` | ✅ | `Datatypes.fs` | Workspace build targets |
| `CompileParams` | ✅ | `Datatypes.fs` | Compilation request parameters |
| `CompileResult` | ✅ | `Datatypes.fs` | Compilation response |
| `TestParams` | ❌ | - | Test execution parameters |
| `TestResult` | ❌ | - | Test execution response |
| `RunParams` | ❌ | - | Run execution parameters |
| `RunResult` | ❌ | - | Run execution response |
| `SourcesParams` | ❌ | - | Source files request parameters |
| `SourcesResult` | ❌ | - | Source files response |
| `InverseSourcesParams` | ❌ | - | Inverse sources request parameters |
| `InverseSourcesResult` | ❌ | - | Inverse sources response |
| `DependencySourcesParams` | ❌ | - | Dependency sources request parameters |
| `DependencySourcesResult` | ❌ | - | Dependency sources response |
| `DependencyModulesParams` | ❌ | - | Dependency modules request parameters |
| `DependencyModulesResult` | ❌ | - | Dependency modules response |
| `ResourcesParams` | ❌ | - | Resources request parameters |
| `ResourcesResult` | ❌ | - | Resources response |
| `OutputPathsParams` | ❌ | - | Output paths request parameters |
| `OutputPathsResult` | ❌ | - | Output paths response |
| `CleanCacheParams` | ❌ | - | Clean cache request parameters |
| `CleanCacheResult` | ❌ | - | Clean cache response |

### Notification Types

| Type | Status | Implementation Location | Notes |
|------|--------|------------------------|-------|
| `ShowMessageParams` | ✅ | `Datatypes.fs` | Show message notification |
| `LogMessageParams` | ✅ | `Datatypes.fs` | Log message notification |
| `PublishDiagnosticsParams` | ✅ | `Datatypes.fs` | Diagnostics publication |
| `TaskStartParams` | ❌ | - | Task start notification |
| `TaskProgressParams` | ❌ | - | Task progress notification |
| `TaskFinishParams` | ❌ | - | Task finish notification |

### Supporting Types

| Type | Status | Implementation Location | Notes |
|------|--------|------------------------|-------|
| `Position` | ✅ | `Datatypes.fs` | Text position (line/character) |
| `Range` | ✅ | `Datatypes.fs` | Text range (start/end positions) |
| `Location` | ✅ | `Datatypes.fs` | File location with range |
| `Diagnostic` | ✅ | `Datatypes.fs` | Compiler diagnostic message |
| `MessageType` | ✅ | `Datatypes.fs` | Message severity levels |
| `BuildTargetKind` | ✅ | `Datatypes.fs` | Target type enumeration |
| `BuildTargetDataKind` | ✅ | `Datatypes.fs` | Target data type enumeration |
| `SourceItem` | ❌ | - | Source file metadata |
| `SourcesItem` | ❌ | - | Sources collection item |
| `DependencyModule` | ❌ | - | Dependency module metadata |
| `MavenDependencyModule` | ❌ | - | Maven-specific dependency |
| `SbtBuildTarget` | ❌ | - | SBT-specific target data |
| `ScalaBuildTarget` | ❌ | - | Scala-specific target data |
| `JvmBuildTarget` | ❌ | - | JVM-specific target data |
| `CppBuildTarget` | ❌ | - | C++-specific target data |
| `PythonBuildTarget` | ❌ | - | Python-specific target data |
| `TaskId` | ❌ | - | Task identifier |
| `TaskStartData` | ❌ | - | Task start data |
| `TaskProgressData` | ❌ | - | Task progress data |
| `TaskFinishData` | ❌ | - | Task finish data |

### Extension Types (MSBuild-specific)

| Type | Status | Implementation Location | Notes |
|------|--------|------------------------|-------|
| `MSBuildBuildTargetData` | ✅ | `MSBuild.BSP.Abstractions` | MSBuild-specific target metadata |
| `MSBuildDiagnostic` | ✅ | `MSBuild.BSP.Abstractions` | MSBuild diagnostic format |
| `MSBuildTarget` | ✅ | `MSBuild.BSP.Abstractions` | MSBuild target representation |

## Language-Specific Extensions

### C# Build Target Data
| Type | Status | Implementation Location | Notes |
|------|--------|------------------------|-------|
| `CSharpBuildTarget` | ❌ | - | C#-specific build metadata |
| `CSharpOptions` | ❌ | - | C# compiler options |

### .NET-specific Features
| Feature | Status | Implementation Location | Notes |
|---------|--------|------------------------|-------|
| Multi-targeting support | ⚠️ | `MSBuildProviders.fs` | Basic framework detection |
| Package references | ❌ | - | NuGet package metadata |
| Project references | ⚠️ | `MSBuildProviders.fs` | Basic reference detection |
| Analyzer references | ❌ | - | Code analyzer metadata |

## Implementation Priority

### Phase 1: Core Build Operations ✅
- [x] Server lifecycle (initialize, shutdown, exit)
- [x] Basic build target discovery
- [x] Compilation support
- [x] Basic diagnostic reporting

### Phase 2: Enhanced Build Features 🔄
- [ ] Test execution (`buildTarget/test`)
- [ ] Source file discovery (`buildTarget/sources`)
- [ ] Dependency analysis (`buildTarget/dependencySources`)
- [ ] Output path reporting (`buildTarget/outputPaths`)

### Phase 3: Development Experience ❌
- [ ] Progress notifications (`build/taskStart`, `build/taskProgress`, `build/taskFinish`)
- [ ] Run support (`buildTarget/run`)
- [ ] Debug support (`debugSession/start`)
- [ ] Workspace reload (`workspace/reload`)

### Phase 4: Advanced Features ❌
- [ ] Inverse source lookup (`buildTarget/inverseSources`)
- [ ] Resource file handling (`buildTarget/resources`)
- [ ] Cache management (`buildTarget/cleanCache`)
- [ ] Language-specific extensions

## Specification Compliance Summary

- **Total BSP Methods**: 15
- **Implemented**: 4 (27%)
- **Partially Implemented**: 0 (0%)
- **Not Implemented**: 11 (73%)

- **Total Data Types**: ~50
- **Implemented**: ~15 (30%)
- **Partially Implemented**: ~5 (10%)
- **Not Implemented**: ~30 (60%)

## Notes on MSBuild-Specific Adaptations

### Build Target URI Format
We use the format: `file:///path/to/project.csproj#TargetName`
- Path component: MSBuild project file
- Fragment component: MSBuild target name (e.g., "Build", "Test", "Publish")

### Multi-Targeting Support
For projects with `<TargetFrameworks>net6.0;net8.0</TargetFrameworks>`:
- Each framework creates a separate build target
- Target URI includes framework in fragment: `file:///project.csproj#Build:net6.0`

### MSBuild Integration Points
- Uses `Microsoft.Build.Locator` for dynamic MSBuild discovery
- Leverages `Microsoft.Build.Evaluation` for project analysis
- Uses `Microsoft.Build.Execution` for build operations
- Integrates with MSBuild logging infrastructure

## Testing Coverage

| Category | Coverage | Notes |
|----------|----------|-------|
| Core Lifecycle | ✅ Full | All basic server operations tested |
| Build Target Discovery | ⚠️ Basic | Works for simple projects |
| Compilation | ⚠️ Basic | Basic MSBuild compilation |
| Diagnostics | ⚠️ Basic | Error/warning reporting |
| Multi-targeting | ❌ None | Needs comprehensive testing |
| Complex Projects | ❌ None | Solution files, dependencies |

## Future Considerations

### Performance Optimizations
- Incremental compilation support
- Build result caching
- Parallel build execution
- Watch mode for file changes

### Integration Enhancements
- NuGet package resolution
- Analyzer integration
- Code generation support
- MSBuild extension integration

### Specification Extensions
- .NET-specific capabilities
- Project template support
- Debugging protocol integration
- Hot reload support

---

*Last updated: Generated dynamically*
*BSP Specification Version: 2.1.0*
*Implementation Version: 1.0.0*