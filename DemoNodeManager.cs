using Opc.Ua;
using Opc.Ua.Server;

namespace OpcUaSample;

/// <summary>
/// Builds a tiny address space and pushes random values into it once per second:
///
///   Objects/
///     DemoSignals/
///       RandomDouble   (Double)
///       RandomInt      (Int32)
///       RandomBool     (Boolean)
/// </summary>
public sealed class DemoNodeManager : CustomNodeManager2
{
    private const string NamespaceUri = "http://atec-2000.org/opcua/sample";

    private readonly Random _rng = new();
    private BaseDataVariableState? _randomDouble;
    private BaseDataVariableState? _randomInt;
    private BaseDataVariableState? _randomBool;
    private Timer? _timer;

    public DemoNodeManager(IServerInternal server, ApplicationConfiguration configuration)
        : base(server, configuration, NamespaceUri)
    {
    }

    public override void CreateAddressSpace(IDictionary<NodeId, IList<IReference>> externalReferences)
    {
        lock (Lock)
        {
            // Make sure the standard Objects folder can reference our root.
            if (!externalReferences.TryGetValue(ObjectIds.ObjectsFolder, out var references))
                externalReferences[ObjectIds.ObjectsFolder] = references = new List<IReference>();

            // Root folder: Objects/DemoSignals
            var root = CreateFolder(null, "DemoSignals");
            root.AddReference(ReferenceTypeIds.Organizes, true, ObjectIds.ObjectsFolder);
            references.Add(new NodeStateReference(ReferenceTypeIds.Organizes, false, root.NodeId));

            // One variable per data type.
            _randomDouble = CreateVariable(root, "RandomDouble", DataTypeIds.Double, 0.0);
            _randomInt = CreateVariable(root, "RandomInt", DataTypeIds.Int32, 0);
            _randomBool = CreateVariable(root, "RandomBool", DataTypeIds.Boolean, false);

            AddPredefinedNode(SystemContext, root);
        }

        // Refresh all three values every second.
        _timer = new Timer(_ => UpdateValues(), null, TimeSpan.Zero, TimeSpan.FromSeconds(1));
    }

    private void UpdateValues()
    {
        var now = DateTime.UtcNow;
        lock (Lock)
        {
            SetValue(_randomDouble, Math.Round(_rng.NextDouble() * 100.0, 3), now);
            SetValue(_randomInt, _rng.Next(0, 1001), now);
            SetValue(_randomBool, _rng.Next(2) == 1, now);
        }
    }

    private void SetValue(BaseDataVariableState? variable, object value, DateTime timestamp)
    {
        if (variable is null) return;
        variable.Value = value;
        variable.StatusCode = StatusCodes.Good;
        variable.Timestamp = timestamp;
        variable.ClearChangeMasks(SystemContext, false);
    }

    private FolderState CreateFolder(NodeState? parent, string name)
    {
        var folder = new FolderState(parent)
        {
            SymbolicName = name,
            NodeId = new NodeId(name, NamespaceIndex),
            BrowseName = new QualifiedName(name, NamespaceIndex),
            DisplayName = new LocalizedText(name),
            TypeDefinitionId = ObjectTypeIds.FolderType,
            ReferenceTypeId = ReferenceTypeIds.Organizes,
            EventNotifier = EventNotifiers.None
        };
        parent?.AddChild(folder);
        return folder;
    }

    private BaseDataVariableState CreateVariable(
        NodeState parent, string name, NodeId dataType, object initialValue)
    {
        var variable = new BaseDataVariableState(parent)
        {
            SymbolicName = name,
            NodeId = new NodeId(name, NamespaceIndex),
            BrowseName = new QualifiedName(name, NamespaceIndex),
            DisplayName = new LocalizedText(name),
            TypeDefinitionId = VariableTypeIds.BaseDataVariableType,
            ReferenceTypeId = ReferenceTypeIds.Organizes,
            DataType = dataType,
            ValueRank = ValueRanks.Scalar,
            AccessLevel = AccessLevels.CurrentRead,
            UserAccessLevel = AccessLevels.CurrentRead,
            Historizing = false,
            Value = initialValue,
            StatusCode = StatusCodes.Good,
            Timestamp = DateTime.UtcNow
        };
        parent.AddChild(variable);
        return variable;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _timer?.Dispose();
        base.Dispose(disposing);
    }
}
