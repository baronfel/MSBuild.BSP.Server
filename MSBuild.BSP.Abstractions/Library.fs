namespace MSBuild.BSP.Abstractions

open System.Collections.Generic
open System.Threading.Tasks
open System.Text.Json.Serialization
open Microsoft.Build.Framework
open Microsoft.Build.Evaluation
open BuildServerProtocol

type Severity =
| Information = 0
| Warning = 1
| Error = 2

type MSBuildDiagnostic =
    {
        File: string | null
        Line: int
        Column: int
        EndLine: int
        EndColumn: int
        Severity: Severity
        Code: string | null
        Message: string
        Project: string | null
    }

type MSBuildTarget =
    {
        ProjectFile: string
        TargetNames: string []
        GlobalProperties: IDictionary<string, string>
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

        [<JsonPropertyName("globalProperties")>]
        GlobalProperties: IDictionary<string, string>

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
                | Severity.Error -> Some MessageType.Error
                | Severity.Warning -> Some MessageType.Warning
                | Severity.Information -> Some MessageType.Information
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
        let targetId = { Uri = $"file://{msbuildTarget.ProjectFile}#{msbuildTarget.TargetNames}" }
        let data = {
            ProjectFile = msbuildTarget.ProjectFile
            GlobalProperties = msbuildTarget.GlobalProperties
        }

        {
            Id = targetId
            DisplayName = Some $"{System.IO.Path.GetFileNameWithoutExtension(msbuildTarget.ProjectFile)}.{msbuildTarget.TargetNames}"
            BaseDirectory = Some (System.IO.Path.GetDirectoryName(msbuildTarget.ProjectFile))
            Tags = [| "library" |]
            Capabilities = { CanCompile = true; CanTest = false; CanRun = false; CanDebug = false }
            LanguageIds = [| "csharp"; "fsharp"; "vb" |]
            Dependencies = [||]
            DataKind = Some BuildTargetDataKind.CSharp
            Data = Some (box data)
        }
