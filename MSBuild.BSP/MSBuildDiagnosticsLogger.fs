namespace MSBuild.BSP

open System
open System.Collections.Generic
open Microsoft.Build.Framework
open MSBuild.BSP.Abstractions

type MSBuildDiagnosticsLogger() =
    let mutable verbosity = LoggerVerbosity.Normal
    let mutable parameters = ""
    let diagnostics = List<MSBuildDiagnostic>()

    member _.Diagnostics = diagnostics.ToArray()

    member _.ClearDiagnostics() = diagnostics.Clear()

    interface ILogger with
        member _.Verbosity
            with get() = verbosity
            and set(value) = verbosity <- value

        member _.Parameters
            with get() = parameters
            and set(value) = parameters <- value

        member _.Initialize(eventSource: IEventSource) =
            eventSource.ErrorRaised.Add(fun args ->
                let diagnostic = {
                    File = args.File
                    Line = args.LineNumber
                    Column = args.ColumnNumber
                    EndLine = args.EndLineNumber
                    EndColumn = args.EndColumnNumber
                    Severity = Severity.Error
                    Code = args.Code
                    Message = args.Message
                    Project = args.ProjectFile
                }
                diagnostics.Add(diagnostic)
            )

            eventSource.WarningRaised.Add(fun args ->
                let diagnostic = {
                    File = args.File
                    Line = args.LineNumber
                    Column = args.ColumnNumber
                    EndLine = args.EndLineNumber
                    EndColumn = args.EndColumnNumber
                    Severity = Severity.Warning
                    Code = args.Code
                    Message = args.Message
                    Project = args.ProjectFile
                }
                diagnostics.Add(diagnostic)
            )

        member _.Shutdown() = ()