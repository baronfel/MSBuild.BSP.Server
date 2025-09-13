module MSBuild.BSP.Server

open System
open System.IO
open System.Threading.Tasks
open BuildServerProtocol
open MSBuild.BSP.Abstractions
open MSBuild.BSP.Providers

type MSBuildBspServer() =
    let mutable rootDirectory = ""
    let mutable workspaceProvider: IMSBuildWorkspaceProvider option = None
    let mutable projectProvider: IMSBuildProjectProvider option = None
    let mutable compiler: IMSBuildCompiler option = None
    let mutable isInitialized = false

    let ensureInitialized() =
        if not isInitialized then
            invalidOp "Server not initialized. Call InitializeBuild first."

    interface IBuildServer with
        member _.InitializeBuild(parameters: InitializeBuildParams) =
            task {
                rootDirectory <- Uri(parameters.RootUri).LocalPath
                workspaceProvider <- Some (new MSBuildWorkspaceProvider(rootDirectory) :> IMSBuildWorkspaceProvider)
                projectProvider <- Some (new MSBuildProjectProvider(rootDirectory) :> IMSBuildProjectProvider)
                compiler <- Some (new MSBuildCompiler() :> IMSBuildCompiler)
                isInitialized <- true

                return {
                    DisplayName = "MSBuild BSP Server"
                    Version = "1.0.0"
                    BspVersion = "2.1.0"
                    Capabilities = {
                        CompileProvider = Some true
                        TestProvider = None
                        RunProvider = None
                        DebugProvider = None
                        InverseSourcesProvider = None
                        DependencySourcesProvider = None
                        DependencyModulesProvider = None
                        ResourcesProvider = None
                        OutputPathsProvider = None
                        BuildTargetChangedProvider = None
                        JvmRunEnvironmentProvider = None
                        JvmTestEnvironmentProvider = None
                        CanReload = Some true
                    }
                    Data = None
                }
            }

        member _.BuildInitialized() =
            Task.CompletedTask

        member _.BuildShutdown() =
            task {
                isInitialized <- false
                return box ()
            }

        member _.BuildExit() =
            task {
                Environment.Exit(0)
            }

        member _.WorkspaceBuildTargets() =
            task {
                ensureInitialized()
                let workspace = workspaceProvider.Value
                let targets = workspace.GetWorkspaceTargets()

                let buildTargets =
                    targets
                    |> Array.map MSBuildBSPHelpers.convertMSBuildTargetToBuildTarget

                return { Targets = buildTargets }
            }

        member _.BuildTargetCompile(parameters: CompileParams) =
            task {
                ensureInitialized()
                let comp = compiler.Value
                let allDiagnostics = new System.Collections.Generic.List<MSBuildDiagnostic>()

                for targetId in parameters.Targets do
                    try
                        let uri = Uri(targetId.Uri)
                        let projectPath = uri.LocalPath.Split('#').[0]
                        let targetName = if uri.LocalPath.Contains('#') then uri.LocalPath.Split('#').[1] else "Build"

                        let target = {
                            ProjectFile = projectPath
                            TargetName = targetName
                            Framework = None
                            Configuration = Some "Debug"
                            Platform = Some "AnyCPU"
                        }

                        let! diagnostics = comp.CompileTarget(target)
                        allDiagnostics.AddRange(diagnostics)
                    with
                    | ex ->
                        let diagnostic = {
                            File = ""
                            Line = 1
                            Column = 1
                            EndLine = 1
                            EndColumn = 1
                            Severity = Microsoft.Build.Framework.LoggerVerbosity.Quiet
                            Code = "BSP0001"
                            Message = $"Failed to compile target {targetId.Uri}: {ex.Message}"
                            Project = targetId.Uri
                        }
                        allDiagnostics.Add(diagnostic)

                let hasErrors = allDiagnostics |> Seq.exists (fun d -> d.Severity = Microsoft.Build.Framework.LoggerVerbosity.Quiet)

                return {
                    OriginId = parameters.OriginId
                    StatusCode = if hasErrors then StatusCode.Error else StatusCode.Ok
                    DataKind = None
                    Data = None
                }
            }