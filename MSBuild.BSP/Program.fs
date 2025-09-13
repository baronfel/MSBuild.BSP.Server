open System
open System.IO
open System.Threading.Tasks
open Microsoft.Build.Locator
open StreamJsonRpc
open BuildServerProtocol
open MSBuild.BSP.Abstractions
open MSBuild.BSP.Server

[<EntryPoint>]
let main args =
    try
        MSBuildLocator.RegisterDefaults() |> ignore

        let server = new MSBuildBspServer()

        use jsonRpc = JsonRpc.Attach(Console.OpenStandardInput(), Console.OpenStandardOutput(), server)

        jsonRpc.StartListening()

        jsonRpc.Completion.Wait()

        0
    with
    | ex ->
        eprintfn "Error: %s" ex.Message
        1
