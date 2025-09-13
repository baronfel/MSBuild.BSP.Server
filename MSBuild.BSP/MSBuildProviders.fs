module MSBuild.BSP.Providers

open System
open System.Collections.Generic
open System.IO
open System.Threading.Tasks
open Microsoft.Build.Evaluation
open Microsoft.Build.Execution
open Microsoft.Build.Framework
open Microsoft.Build.Logging
open MSBuild.BSP.Abstractions

type MSBuildProjectProvider(rootDirectory: string) =
    let projectCollection = new ProjectCollection()

    interface IMSBuildProjectProvider with
        member _.LoadProject(projectPath: string) =
            projectCollection.LoadProject(projectPath)

        member _.GetProjectTargets(projectPath: string) =
            let project = projectCollection.LoadProject(projectPath)
            let frameworks =
                match project.GetPropertyValue("TargetFrameworks") with
                | "" -> [| project.GetPropertyValue("TargetFramework") |]
                | frameworks -> frameworks.Split(';')

            frameworks
            |> Array.filter (not << String.IsNullOrEmpty)
            |> Array.map (fun framework ->
                {
                    ProjectFile = projectPath
                    TargetName = "Build"
                    Framework = if String.IsNullOrEmpty(framework) then None else Some framework
                    Configuration = Some "Debug"
                    Platform = Some "AnyCPU"
                })

        member _.GetProjectDependencies(projectPath: string) =
            let project = projectCollection.LoadProject(projectPath)
            project.GetItems("ProjectReference")
            |> Seq.map (fun item -> Path.GetFullPath(Path.Combine(Path.GetDirectoryName(projectPath), item.EvaluatedInclude)))
            |> Seq.toArray

        member _.GetProjectSources(projectPath: string) =
            let project = projectCollection.LoadProject(projectPath)
            project.GetItems("Compile")
            |> Seq.map (fun item -> Path.GetFullPath(Path.Combine(Path.GetDirectoryName(projectPath), item.EvaluatedInclude)))
            |> Seq.toArray

        member _.GetProjectReferences(projectPath: string) =
            let project = projectCollection.LoadProject(projectPath)
            project.GetItems("Reference")
            |> Seq.map (fun item -> item.EvaluatedInclude)
            |> Seq.toArray

type MSBuildCompiler() =
    interface IMSBuildCompiler with
        member _.CompileProject(projectPath: string, targets: string[], properties: IDictionary<string, string>) =
            task {
                let diagnostics = new List<MSBuildDiagnostic>()

                let logger = new ConsoleLogger(LoggerVerbosity.Normal)
                let buildParameters = new BuildParameters()
                buildParameters.Loggers <- [| logger |]

                let buildRequest = new BuildRequestData(projectPath, properties, null, targets, null)
                let buildManager = BuildManager.DefaultBuildManager

                try
                    let result = buildManager.Build(buildParameters, buildRequest)

                    return diagnostics.ToArray()
                with
                | ex ->
                    let diagnostic = {
                        File = projectPath
                        Line = 1
                        Column = 1
                        EndLine = 1
                        EndColumn = 1
                        Severity = LoggerVerbosity.Quiet
                        Code = "MSB0001"
                        Message = ex.Message
                        Project = projectPath
                    }
                    diagnostics.Add(diagnostic)
                    return diagnostics.ToArray()
            }

        member this.CompileTarget(target: MSBuildTarget) =
            let properties = new Dictionary<string, string>()

            target.Framework |> Option.iter (fun f -> properties.["TargetFramework"] <- f)
            target.Configuration |> Option.iter (fun c -> properties.["Configuration"] <- c)
            target.Platform |> Option.iter (fun p -> properties.["Platform"] <- p)

            (this :> IMSBuildCompiler).CompileProject(target.ProjectFile, [| target.TargetName |], properties)

type MSBuildWorkspaceProvider(rootDirectory: string) =
    interface IMSBuildWorkspaceProvider with
        member _.DiscoverProjects(rootDirectory: string) =
            let patterns = [| "*.csproj"; "*.fsproj"; "*.vbproj" |]
            patterns
            |> Array.collect (fun pattern ->
                Directory.GetFiles(rootDirectory, pattern, SearchOption.AllDirectories))
            |> Array.distinct

        member this.GetWorkspaceTargets() =
            let projects = (this :> IMSBuildWorkspaceProvider).DiscoverProjects(rootDirectory)
            let projectProvider = new MSBuildProjectProvider(rootDirectory) :> IMSBuildProjectProvider

            projects
            |> Array.collect (fun project -> projectProvider.GetProjectTargets(project))