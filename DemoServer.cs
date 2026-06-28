using Opc.Ua;
using Opc.Ua.Server;

namespace OpcUaSample;

/// <summary>
/// A minimal <see cref="StandardServer"/> that registers a single custom node
/// manager (our demo address space) alongside the stack's core managers.
/// </summary>
public sealed class DemoServer : StandardServer
{
    protected override MasterNodeManager CreateMasterNodeManager(
        IServerInternal server, ApplicationConfiguration configuration)
    {
        var nodeManagers = new INodeManager[]
        {
            new DemoNodeManager(server, configuration)
        };
        return new MasterNodeManager(server, configuration, null, nodeManagers);
    }
}
