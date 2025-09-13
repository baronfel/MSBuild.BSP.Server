namespace BuildServerProtocol

open System.Threading.Tasks
open StreamJsonRpc

type IBuildServer =
    [<JsonRpcMethod("build/initialize")>]
    abstract member InitializeBuild: InitializeBuildParams -> Task<InitializeBuildResult>

    [<JsonRpcMethod("build/initialized")>]
    abstract member BuildInitialized: unit -> Task

    [<JsonRpcMethod("build/shutdown")>]
    abstract member BuildShutdown: unit -> Task<obj>

    [<JsonRpcMethod("build/exit")>]
    abstract member BuildExit: unit -> Task

    [<JsonRpcMethod("workspace/buildTargets")>]
    abstract member WorkspaceBuildTargets: unit -> Task<WorkspaceLoadTargetsResult>

    [<JsonRpcMethod("buildTarget/compile")>]
    abstract member BuildTargetCompile: CompileParams -> Task<CompileResult>

type IBuildClient =
    [<JsonRpcMethod("build/showMessage")>]
    abstract member BuildShowMessage: ShowMessageParams -> Task

    [<JsonRpcMethod("build/logMessage")>]
    abstract member BuildLogMessage: LogMessageParams -> Task

    [<JsonRpcMethod("build/publishDiagnostics")>]
    abstract member BuildPublishDiagnostics: PublishDiagnosticsParams -> Task