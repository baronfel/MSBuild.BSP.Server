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

        /// Computes a common set of 'pivots' for the given project
        member _.GetProjectTargets(projectPath: string) =
            let project = projectCollection.LoadProject(projectPath)
            // the common pivots are Platform, Configuration, TargetFrameworks and RuntimeIdentifiers
            let platforms = 
                [|"AnyCPU"|] // technically we should read the "AvailablePlatforms" property, but we're being a little opinionated
            let configurations = 
                match project.GetPropertyValue("Configurations") with
                | null | "" -> [|"Debug"; "Release"|]
                | configurations -> configurations.Split(';')
            let frameworks =
                match project.GetPropertyValue("TargetFrameworks"), project.GetPropertyValue("TargetFramework") with
                | null, null -> [||]
                | null, framework -> [| framework |]
                | frameworks, _ -> frameworks.Split(';')
            let runtimeIdentifiers =
                match project.GetPropertyValue("RuntimeIdentifiers"), project.GetPropertyValue("RuntimeIdentifier") with
                | null, null -> [||]
                | null, rid -> [| rid |]
                | rids, _ -> rids.Split(';')

            // Create a target for each combination of the pivots
            
            let targetLists = 
                [|
                    [||] // the project's default target
                    [|"Build"|]
                    [|"Rebuild"|]
                    [|"Clean"|]
                    [|"Publish"|]
                |]

            let createTarget (targetNames: string[], platform: string, configuration: string, framework: string option, rid: string option) =
                let globalProperties = Dictionary<string, string>(4)
                globalProperties.["Configuration"] <- configuration
                globalProperties.["Platform"] <- platform
                framework |> Option.iter (fun f -> globalProperties.["TargetFramework"] <- f)
                rid |> Option.iter (fun r -> globalProperties.["RuntimeIdentifier"] <- r)

                {
                    ProjectFile = projectPath
                    TargetNames = targetNames
                    GlobalProperties = globalProperties
                }
            
            let targets =
                [| 
                    for platform in platforms do
                        for configuration in configurations do
                            for targetNames in targetLists do
                                if frameworks.Length = 0 && runtimeIdentifiers.Length = 0 then
                                    yield createTarget (targetNames, platform, configuration, None, None)
                                elif frameworks.Length > 0 && runtimeIdentifiers.Length = 0 then
                                    for framework in frameworks do
                                        yield createTarget (targetNames, platform, configuration, Some framework, None)
                                elif frameworks.Length = 0 && runtimeIdentifiers.Length > 0 then
                                    for rid in runtimeIdentifiers do
                                        yield createTarget (targetNames, platform, configuration, None, Some rid)
                                else
                                    for framework in frameworks do
                                        for rid in runtimeIdentifiers do
                                            yield createTarget (targetNames, platform, configuration, Some framework, Some rid)
                |]
            targets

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
                let logger = new MSBuildDiagnosticsLogger()

                let buildParameters = BuildParameters()
                buildParameters.Loggers <- [| logger :> ILogger |]

                let buildRequest = BuildRequestData(projectPath, properties, null, targets, null)
                let buildManager = BuildManager.DefaultBuildManager

                try
                    let result = buildManager.Build(buildParameters, buildRequest)
                    return logger.Diagnostics
                with
                | ex ->
                    let diagnostic = {
                        File = projectPath
                        Line = 1
                        Column = 1
                        EndLine = 1
                        EndColumn = 1
                        Severity = Severity.Error
                        Code = "MSB0001"
                        Message = ex.Message
                        Project = projectPath
                    }
                    return [| diagnostic |]
            }

        member this.CompileTarget(target: MSBuildTarget) =
            (this :> IMSBuildCompiler).CompileProject(target.ProjectFile, target.TargetNames, target.GlobalProperties)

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