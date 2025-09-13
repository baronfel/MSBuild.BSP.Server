open System
open System.IO
open System.Threading.Tasks
open Microsoft.Build.Locator
open StreamJsonRpc
open BuildServerProtocol
open MSBuild.BSP.Abstractions
open MSBuild.BSP.Server
open Nerdbank.Streams

[<EntryPoint>]
let main args =
    try
        MSBuildLocator.RegisterDefaults() |> ignore

        let server = new MSBuildBspServer()

        use duplexStream = FullDuplexStream.Splice(Console.OpenStandardInput(), Console.OpenStandardOutput())
        let rpc = new JsonRpc(duplexStream)
        rpc.AddLocalRpcTarget(server, JsonRpcTargetOptions(UseSingleObjectParameterDeserialization = true)) |> ignore
        rpc.StartListening()
        rpc.Completion.Wait()

        0
    with
    | ex ->
        eprintfn "Error: %s" ex.Message
        1
