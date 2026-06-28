# Sample OPC UA Server (.NET)

A minimal, self-contained **OPC UA server** built on the official
[OPC Foundation .NET Standard stack](https://github.com/OPCFoundation/UA-.NETStandard).
It exposes three variables — one of each basic data type — and updates them with
random values once per second:

| Node (BrowseName) | Data type | Example value |
| ----------------- | --------- | ------------- |
| `RandomDouble`    | `Double`  | `42.137`      |
| `RandomInt`       | `Int32`   | `718`         |
| `RandomBool`      | `Boolean` | `true`        |

They live under `Objects/DemoSignals` in the namespace
`http://atec-2000.org/opcua/sample`.

It's intended as a tiny, readable reference for how an OPC UA server is wired in
.NET: an `ApplicationInstance` for the lifecycle, a `StandardServer`, and a
`CustomNodeManager2` that builds the address space and pushes values.

## Requirements

- [.NET SDK 10.0+](https://dotnet.microsoft.com/download)

## Run

```bash
dotnet run
```

You should see:

```
ATEC-2000 sample OPC UA server is running.
  Endpoint : opc.tcp://0.0.0.0:4840/atec2000/sample/
  Security : None, anonymous (demo)
  Nodes    : DemoSignals/RandomDouble, RandomInt, RandomBool
Press Ctrl+C to stop.
```

The endpoint is:

```
opc.tcp://127.0.0.1:4840/atec2000/sample/
```

> `0.0.0.0` binds all network interfaces so a client on another machine can
> reach it. Change it to `127.0.0.1` in `Program.cs` to keep it local-only.

## Connect a client

Use any OPC UA client, e.g.:

- **[UaExpert](https://www.unified-automation.com/products/development-tools/uaexpert.html)** (free GUI) — add a server with the endpoint URL above, security **None**, **Anonymous** user, then browse to `Objects → DemoSignals` and drag the three variables into the data view to watch them update.
- **[opcua-commander](https://github.com/node-opcua/opcua-commander)** or any `opcua` CLI client.

## Security note

This sample runs with **no security policy** and **anonymous** access on purpose,
so any client can connect with zero setup. That is fine for a public demo on
`localhost`, but **never** expose a configuration like this on a real OT/plant
network. A production server would enable `Basic256Sha256` (or better), require
authenticated users, and manage a certificate trust list.

The server creates its own application instance certificate on first run, stored
under your user profile (`%LocalApplicationData%/ATEC2000-OpcUaSample/pki`), not
in this repository.

## Project layout

```
opcua-dotnet-server/
├── Program.cs                  # config + lifecycle: ApplicationInstance, start/stop
├── DemoServer.cs               # StandardServer  -> registers the node manager
├── DemoNodeManager.cs          # CustomNodeManager2 -> 3 nodes + random updates
├── opcua-sample-server.csproj
├── README.md
└── LICENSE
```

## License

MIT — see [LICENSE](LICENSE).
