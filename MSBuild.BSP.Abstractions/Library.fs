namespace MSBuild.BSP.Abstractions

open System
open System.Collections.Generic
open System.Threading.Tasks
open System.Text.Json.Serialization
open Microsoft.Build.Execution
open Microsoft.Build.Framework
open Microsoft.Build.Evaluation
open BuildServerProtocol

type MSBuildDiagnostic =
    {
        File: string
        Line: int
        Column: int
        EndLine: int
        EndColumn: int
        Severity: LoggerVerbosity
        Code: string
        Message: string
        Project: string
    }

type MSBuildTarget =
    {
        ProjectFile: string
        TargetName: string
        Framework: string option
        Configuration: string option
        Platform: string option
    }

type IMSBuildProjectProvider =
    abstract member LoadProject: string -> Project
    abstract member GetProjectTargets: string -> MSBuildTarget[]
    abstract member GetProjectDependencies: string -> string[]
    abstract member GetProjectSources: string -> string[]
    abstract member GetProjectReferences: string -> string[]

type IMSBuildCompiler =
    abstract member CompileProject: string * string[] * IDictionary<string, string> -> Task<MSBuildDiagnostic[]>
    abstract member CompileTarget: MSBuildTarget -> Task<MSBuildDiagnostic[]>

type IMSBuildWorkspaceProvider =
    abstract member DiscoverProjects: string -> string[]
    abstract member GetWorkspaceTargets: unit -> MSBuildTarget[]

type MSBuildBuildTargetData =
    {
        [<JsonPropertyName("projectFile")>]
        ProjectFile: string

        [<JsonPropertyName("framework")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Framework: string option

        [<JsonPropertyName("configuration")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Configuration: string option

        [<JsonPropertyName("platform")>]
        [<JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)>]
        Platform: string option
    }

module MSBuildBSPHelpers =
    let convertToPosition (line: int) (column: int) : Position =
        { Line = line - 1; Character = column - 1 }

    let convertToRange (startLine: int) (startColumn: int) (endLine: int) (endColumn: int) : Range =
        {
            Start = convertToPosition startLine startColumn
            End = convertToPosition endLine endColumn
        }

    let convertDiagnostic (msbuildDiag: MSBuildDiagnostic) : Diagnostic =
        {
            Range = convertToRange msbuildDiag.Line msbuildDiag.Column msbuildDiag.EndLine msbuildDiag.EndColumn
            Severity =
                match msbuildDiag.Severity with
                | LoggerVerbosity.Quiet -> Some MessageType.Error
                | LoggerVerbosity.Minimal -> Some MessageType.Warning
                | LoggerVerbosity.Normal -> Some MessageType.Information
                | LoggerVerbosity.Detailed -> Some MessageType.Log
                | LoggerVerbosity.Diagnostic -> Some MessageType.Log
                | _ -> None
            Code = Some msbuildDiag.Code
            CodeDescription = None
            Source = Some "MSBuild"
            Message = msbuildDiag.Message
            RelatedInformation = None
            DataKind = None
            Data = None
        }

    let convertMSBuildTargetToBuildTarget (msbuildTarget: MSBuildTarget) : BuildTarget =
        let targetId = { Uri = $"file://{msbuildTarget.ProjectFile}#{msbuildTarget.TargetName}" }
        let data = {
            ProjectFile = msbuildTarget.ProjectFile
            Framework = msbuildTarget.Framework
            Configuration = msbuildTarget.Configuration
            Platform = msbuildTarget.Platform
        }

        {
            Id = targetId
            DisplayName = Some $"{System.IO.Path.GetFileNameWithoutExtension(msbuildTarget.ProjectFile)}.{msbuildTarget.TargetName}"
            BaseDirectory = Some (System.IO.Path.GetDirectoryName(msbuildTarget.ProjectFile))
            Tags = [| "library" |]
            Capabilities = { CanCompile = true; CanTest = false; CanRun = false; CanDebug = false }
            LanguageIds = [| "csharp"; "fsharp"; "vb" |]
            Dependencies = [||]
            DataKind = Some BuildTargetDataKind.CSharp
            Data = Some (box data)
        }
