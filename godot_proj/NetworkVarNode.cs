using System;
using Godot;

public class NetworkVarNode(Node value = null) : NetworkVar<Node>(value)
{
	private NetworkId _pendingReferenceId = NetworkId.Invalid;

	private string _pendingPath;

	public NetworkComponent ReferenceNetworkComponent { get; set; }

	public override NetworkVarType GetVarType()
	{
		return NetworkVarType.Node;
	}

	public override void Serialize(ByteBufferWriter writer)
	{
		NetworkId referenceNetworkId = ReferenceNetworkComponent?.NetworkId ?? NetworkId.Invalid;
		writer.Write(referenceNetworkId);
		writer.Write(Network.ComponentManager.GetNetworkPath(_value, referenceNetworkId));
	}

	public override void Deserialize(ByteBufferReader reader)
	{
		NetworkId referenceNetworkId = reader.ReadNetworkId();
		if (!ReferenceNetworkComponent.IsValid() || ReferenceNetworkComponent.NetworkId != referenceNetworkId)
		{
			ReferenceNetworkComponent = Network.ComponentManager.GetNetworkComponent(referenceNetworkId);
		}
		string path = reader.ReadString();
		_stagedValue = Network.ComponentManager.GetNodeFromNetworkPath<Node>(path, ReferenceNetworkComponent);
		if (_stagedValue == null && referenceNetworkId.IsValid() && !path.IsNullOrEmpty() && !ReferenceNetworkComponent.IsValid())
		{
			_pendingReferenceId = referenceNetworkId;
			_pendingPath = path;
			Network.ComponentManager.AddPendingNodeReference(referenceNetworkId, this);
		}
		else
		{
			_pendingReferenceId = NetworkId.Invalid;
			_pendingPath = null;
		}
	}

	public void ResolvePendingReference(NetworkComponent component)
	{
		if (base.IsAlive && component.IsValid() && !(_pendingReferenceId != component.NetworkId))
		{
			string path = _pendingPath;
			_pendingReferenceId = NetworkId.Invalid;
			_pendingPath = null;
			Node node = Network.ComponentManager.GetNodeFromNetworkPath<Node>(path, component);
			if (node.IsValid())
			{
				ReferenceNetworkComponent = component;
				_stagedValue = node;
				ApplyData();
			}
		}
	}
}
public class NetworkVarNode<T> : NetworkVarNode where T : Node
{
	public new event Action<T> OnValueChanged;

	public new event Action<T> OnRemoteValueChanged;

	public NetworkVarNode(T value = null)
		: base(value)
	{
	}

	protected override void TriggerOnValueChanged(Node value)
	{
		if (base.IsAlive)
		{
			T convertedValue = _value as T;
			OnValueChanged?.Invoke(convertedValue);
		}
	}

	protected override void TriggerAllOnValueChangedActions(Node value)
	{
		if (base.IsAlive)
		{
			T convertedValue = _value as T;
			OnValueChanged?.Invoke(convertedValue);
			OnRemoteValueChanged?.Invoke(convertedValue);
		}
	}
}
