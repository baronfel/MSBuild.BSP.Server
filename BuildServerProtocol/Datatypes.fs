namespace BuildServerProtocol

open System
open System.Text.Json.Serialization

type BuildClientCapabilities =
    {
        [<JsonPropertyName("languageIds")>]
        LanguageIds: string[]
    }

type InitializeBuildParams =
    {
        [<JsonPropertyName("displayName")>]
        DisplayName: string

        [<JsonPropertyName("version")>]
        Version: string

        [<JsonPropertyName("bspVersion")>]
        BspVersion: string

        [<JsonPropertyName("rootUri")>]
        RootUri: string

        [<JsonPropertyName("capabilities")>]
        Capabilities: BuildClientCapabilities

        [<JsonPropertyName("data")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Data: obj option
    }

type BuildServerCapabilities =
    {
        [<JsonPropertyName("compileProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        CompileProvider: bool option

        [<JsonPropertyName("testProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        TestProvider: bool option

        [<JsonPropertyName("runProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        RunProvider: bool option

        [<JsonPropertyName("debugProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        DebugProvider: bool option

        [<JsonPropertyName("inverseSourcesProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        InverseSourcesProvider: bool option

        [<JsonPropertyName("dependencySourcesProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        DependencySourcesProvider: bool option

        [<JsonPropertyName("dependencyModulesProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        DependencyModulesProvider: bool option

        [<JsonPropertyName("resourcesProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        ResourcesProvider: bool option

        [<JsonPropertyName("outputPathsProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        OutputPathsProvider: bool option

        [<JsonPropertyName("buildTargetChangedProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        BuildTargetChangedProvider: bool option

        [<JsonPropertyName("jvmRunEnvironmentProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        JvmRunEnvironmentProvider: bool option

        [<JsonPropertyName("jvmTestEnvironmentProvider")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        JvmTestEnvironmentProvider: bool option

        [<JsonPropertyName("canReload")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        CanReload: bool option
    }

type InitializeBuildResult =
    {
        [<JsonPropertyName("displayName")>]
        DisplayName: string

        [<JsonPropertyName("version")>]
        Version: string

        [<JsonPropertyName("bspVersion")>]
        BspVersion: string

        [<JsonPropertyName("capabilities")>]
        Capabilities: BuildServerCapabilities

        [<JsonPropertyName("data")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Data: obj option
    }

type BuildTargetIdentifier =
    {
        [<JsonPropertyName("uri")>]
        Uri: string
    }

type BuildTargetKind =
    | Application = 1
    | Library = 2
    | Test = 3

[<JsonConverter(typeof<JsonStringEnumConverter>)>]
type BuildTargetDataKind =
    | Sbt = 1
    | Scala = 2
    | Jvm = 3
    | Cpp = 4
    | Python = 5
    | CSharp = 6

type BuildTargetCapabilities =
    {
        [<JsonPropertyName("canCompile")>]
        CanCompile: bool

        [<JsonPropertyName("canTest")>]
        CanTest: bool

        [<JsonPropertyName("canRun")>]
        CanRun: bool

        [<JsonPropertyName("canDebug")>]
        CanDebug: bool
    }

type BuildTarget =
    {
        [<JsonPropertyName("id")>]
        Id: BuildTargetIdentifier

        [<JsonPropertyName("displayName")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        DisplayName: string option

        [<JsonPropertyName("baseDirectory")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        BaseDirectory: string option

        [<JsonPropertyName("tags")>]
        Tags: string[]

        [<JsonPropertyName("capabilities")>]
        Capabilities: BuildTargetCapabilities

        [<JsonPropertyName("languageIds")>]
        LanguageIds: string[]

        [<JsonPropertyName("dependencies")>]
        Dependencies: BuildTargetIdentifier[]

        [<JsonPropertyName("dataKind")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        DataKind: BuildTargetDataKind option

        [<JsonPropertyName("data")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Data: obj option
    }

type WorkspaceLoadTargetsResult =
    {
        [<JsonPropertyName("targets")>]
        Targets: BuildTarget[]
    }

type CompileParams =
    {
        [<JsonPropertyName("targets")>]
        Targets: BuildTargetIdentifier[]

        [<JsonPropertyName("originId")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        OriginId: string option

        [<JsonPropertyName("arguments")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Arguments: string[] option
    }

type StatusCode =
    | Ok = 1
    | Error = 2
    | Cancelled = 3

type CompileResult =
    {
        [<JsonPropertyName("originId")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        OriginId: string option

        [<JsonPropertyName("statusCode")>]
        StatusCode: StatusCode

        [<JsonPropertyName("dataKind")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        DataKind: string option

        [<JsonPropertyName("data")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Data: obj option
    }

type MessageType =
    | Error = 1
    | Warning = 2
    | Information = 3
    | Log = 4

type Position =
    {
        [<JsonPropertyName("line")>]
        Line: int

        [<JsonPropertyName("character")>]
        Character: int
    }

type Range =
    {
        [<JsonPropertyName("start")>]
        Start: Position

        [<JsonPropertyName("end")>]
        End: Position
    }

type Location =
    {
        [<JsonPropertyName("uri")>]
        Uri: string

        [<JsonPropertyName("range")>]
        Range: Range
    }

type Diagnostic =
    {
        [<JsonPropertyName("range")>]
        Range: Range

        [<JsonPropertyName("severity")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Severity: MessageType option

        [<JsonPropertyName("code")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Code: string option

        [<JsonPropertyName("codeDescription")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        CodeDescription: string option

        [<JsonPropertyName("source")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Source: string option

        [<JsonPropertyName("message")>]
        Message: string

        [<JsonPropertyName("relatedInformation")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        RelatedInformation: obj[] option

        [<JsonPropertyName("dataKind")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        DataKind: string option

        [<JsonPropertyName("data")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Data: obj option
    }

type PublishDiagnosticsParams =
    {
        [<JsonPropertyName("textDocument")>]
        TextDocument: obj

        [<JsonPropertyName("buildTarget")>]
        BuildTarget: BuildTargetIdentifier

        [<JsonPropertyName("originId")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        OriginId: string option

        [<JsonPropertyName("diagnostics")>]
        Diagnostics: Diagnostic[]

        [<JsonPropertyName("reset")>]
        Reset: bool
    }

type LogMessageParams =
    {
        [<JsonPropertyName("type")>]
        Type: MessageType

        [<JsonPropertyName("task")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Task: obj option

        [<JsonPropertyName("originId")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        OriginId: string option

        [<JsonPropertyName("message")>]
        Message: string
    }

type ShowMessageParams =
    {
        [<JsonPropertyName("type")>]
        Type: MessageType

        [<JsonPropertyName("task")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Task: obj option

        [<JsonPropertyName("originId")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        OriginId: string option

        [<JsonPropertyName("message")>]
        Message: string
    }
