using System;
using System.IO;
using Godot;

public static class PratfallSerializationTest
{
	public static void Run(SceneTree tree)
	{
		SerializationSelfTest test = new SerializationSelfTest();
		test.Check<NetworkMessageHeader>("NetworkMessageHeader");
		test.Check<ChangeAuthorityNetworkMessage>("ChangeAuthorityNetworkMessage");
		test.Check<ChangeAuthorityResponseNetworkMessage>("ChangeAuthorityResponseNetworkMessage");
		test.Check<FrameCompressedNetworkMessage>("FrameCompressedNetworkMessage");
		test.Check<FrameNetworkMessage>("FrameNetworkMessage");
		test.Check<HandshakeRequestNetworkMessage>("HandshakeRequestNetworkMessage", partialRead: true);
		test.Check<HandshakeResponseNetworkMessage>("HandshakeResponseNetworkMessage");
		test.Check<InvalidNetworkMessage>("InvalidNetworkMessage");
		test.Check<KickMemberNetworkMessage>("KickMemberNetworkMessage");
		test.Check<MemberJoinedNetworkMessage>("MemberJoinedNetworkMessage");
		test.Check<PingNetworkMessage>("PingNetworkMessage");
		test.Check<RequestFullFrameNetworkMessage>("RequestFullFrameNetworkMessage");
		test.Check<VoiceDataNetworkMessage>("VoiceDataNetworkMessage");
		test.Check<NetworkSpawnData>("NetworkSpawnData");
		test.Check<NetworkPath>("NetworkPath");
		test.Check<NetworkLobbyMemberData>("NetworkLobbyMemberData");
		test.Check<GamePlatformUser>("GamePlatformUser");
		test.Check<NetworkComponentDestroyEvent>("NetworkComponentDestroyEvent");
		test.Check<NetworkEvent>("NetworkEvent");
		test.Check<NetworkEventInt>("NetworkEventInt");
		test.Check<NetworkEventFloat>("NetworkEventFloat");
		test.Check<NetworkEventVector3>("NetworkEventVector3");
		test.Check<NetworkEventVector3I>("NetworkEventVector3I");
		test.Check<NetworkEventBool>("NetworkEventBool");
		test.Check<NetworkEventString>("NetworkEventString");
		test.Check<NetworkEventUlong>("NetworkEventUlong");
		test.Check<NetworkEventByte>("NetworkEventByte");
		test.Check<NetworkEventNetworkPath>("NetworkEventNetworkPath");
		test.Check<NetworkEventNetworkId>("NetworkEventNetworkId");
		test.Check<CustomGameManager.CustomGameSettingsNetworkEvent>("CustomGameSettingsNetworkEvent");
		test.Check<NetworkBatKnockbackEvent>("NetworkBatKnockbackEvent");
		test.Check<NetworkBranchGenerationEvent>("NetworkBranchGenerationEvent");
		test.Check<NetworkChangeFloorEvent>("NetworkChangeFloorEvent");
		test.Check<NetworkDamageEvent>("NetworkDamageEvent");
		test.Check<NetworkDiggingMineExplodeEvent>("NetworkDiggingMineExplodeEvent");
		test.Check<NetworkEmoteEvent>("NetworkEmoteEvent");
		test.Check<NetworkExplodePoopEvent>("NetworkExplodePoopEvent");
		test.Check<NetworkGenerateBranchEvent>("NetworkGenerateBranchEvent");
		test.Check<NetworkGroupUnregisterEvent>("NetworkGroupUnregisterEvent");
		test.Check<NetworkHitscanHitEvent>("NetworkHitscanHitEvent");
		test.Check<NetworkHitscanImpulseEvent>("NetworkHitscanImpulseEvent");
		test.Check<NetworkInteractionEvent>("NetworkInteractionEvent");
		test.Check<NetworkKnockbackFromPickaxeEvent>("NetworkKnockbackFromPickaxeEvent");
		test.Check<NetworkLaserEvent>("NetworkLaserEvent");
		test.Check<NetworkLoadLevelEvent>("NetworkLoadLevelEvent");
		test.Check<NetworkMaterialBootApplyEvent>("NetworkMaterialBootApplyEvent");
		test.Check<NetworkMaterialBootStartEvent>("NetworkMaterialBootStartEvent");
		test.Check<NetworkPlayerBuffStartEvent>("NetworkPlayerBuffStartEvent");
		test.Check<NetworkPlayerCatchEvent>("NetworkPlayerCatchEvent");
		test.Check<NetworkPlayerToastEvent>("NetworkPlayerToastEvent");
		test.Check<NetworkRequestReviveEvent>("NetworkRequestReviveEvent");
		test.Check<NetworkDigOutEvent>("NetworkDigOutEvent");
		test.Check<NetworkShovelPositionEvent>("NetworkShovelPositionEvent");
		test.Check<NetworkSpawnGoldCoinEvent>("NetworkSpawnGoldCoinEvent");
		test.Check<NetworkTriggerContactEvent>("NetworkTriggerContactEvent");
		test.Check<NetworkVendingMachineEvent>("NetworkVendingMachineEvent");
		test.CheckVar("NetworkVarBool", () => new NetworkVarBool());
		test.CheckVar("NetworkVarByte", () => new NetworkVarByte(0));
		test.CheckVar("NetworkVarShort", () => new NetworkVarShort(0));
		test.CheckVar("NetworkVarUShort", () => new NetworkVarUShort(0));
		test.CheckVar("NetworkVarInt", () => new NetworkVarInt());
		test.CheckVar("NetworkVarUInt", () => new NetworkVarUInt());
		test.CheckVar("NetworkVarULong", () => new NetworkVarULong(0uL));
		test.CheckVar("NetworkVarFloat", () => new NetworkVarFloat());
		test.CheckVar("NetworkVarDouble", () => new NetworkVarDouble());
		test.CheckVar("NetworkVarString", () => new NetworkVarString());
		test.CheckVar("NetworkVarVector2I", () => new NetworkVarVector2I());
		test.CheckVar("NetworkVarVector3I", () => new NetworkVarVector3I());
		test.CheckVar("NetworkVarVector2", () => new NetworkVarVector2());
		test.CheckVar("NetworkVarVector3", () => new NetworkVarVector3());
		test.CheckVar("NetworkVarQuaternion", () => new NetworkVarQuaternion());
		test.CheckVar("NetworkVarTransform3D", () => new NetworkVarTransform3D());
		test.CheckVar("NetworkVarNetworkId", () => new NetworkVarNetworkId());
		test.CheckVar("NetworkVarOwnerIndex", () => new NetworkVarOwnerIndex(0));
		test.CheckVar("NetworkVarByteArray", () => new NetworkVarByteArray());
		test.CheckVar("NetworkVarPositionCompressed", () => new NetworkVarPositionCompressed());
		test.CheckVar("NetworkVarVelocityCompressed", () => new NetworkVarVelocityCompressed());
		test.CheckVar("NetworkVarAngularVelocityCompressed", () => new NetworkVarAngularVelocityCompressed());
		test.CheckVar("NetworkVarQuaternionCompressed", () => new NetworkVarQuaternionCompressed());
		test.CheckEquality("Bool", new NetworkVarBool(), a: true, aCopy: true, b: false);
		test.CheckEquality<byte>("Byte", new NetworkVarByte(0), 3, 3, 7);
		test.CheckEquality<short>("Short", new NetworkVarShort(0), -3, -3, 7);
		test.CheckEquality<ushort>("UShort", new NetworkVarUShort(0), 3, 3, 7);
		test.CheckEquality("Int", new NetworkVarInt(), -300000, -300000, 7);
		test.CheckEquality("UInt", new NetworkVarUInt(), 300000u, 300000u, 7u);
		test.CheckEquality("ULong", new NetworkVarULong(0uL), 3000000000uL, 3000000000uL, 7uL);
		test.CheckEquality("Float", new NetworkVarFloat(), 1.5f, 1.5f, 2.5f);
		test.CheckEquality("Double", new NetworkVarDouble(), 1.5, 1.5, 2.5);
		test.CheckEquality("FloatNaN", new NetworkVarFloat(), float.NaN, float.NaN, 2.5f);
		test.CheckEquality("DoubleNaN", new NetworkVarDouble(), double.NaN, double.NaN, 2.5);
		test.CheckEquality("String", new NetworkVarString(), "abc", "ab" + "c", "abd");
		test.CheckEquality("Vector2I", new NetworkVarVector2I(), new Vector2I(1, 2), new Vector2I(1, 2), new Vector2I(2, 1));
		test.CheckEquality("Vector3I", new NetworkVarVector3I(), new Vector3I(1, 2, 3), new Vector3I(1, 2, 3), new Vector3I(3, 2, 1));
		test.CheckEquality("Vector2", new NetworkVarVector2(), new Vector2(1f, 2f), new Vector2(1f, 2f), new Vector2(2f, 1f));
		test.CheckEquality("Vector3", new NetworkVarVector3(), new Vector3(1f, 2f, 3f), new Vector3(1f, 2f, 3f), new Vector3(3f, 2f, 1f));
		test.CheckEquality("Quaternion", new NetworkVarQuaternion(), new Quaternion(0f, 0f, 0f, 1f), new Quaternion(0f, 0f, 0f, 1f), new Quaternion(0f, 1f, 0f, 0f));
		test.CheckEquality("Transform3D", new NetworkVarTransform3D(), new Transform3D(Basis.Identity, new Vector3(1f, 2f, 3f)), new Transform3D(Basis.Identity, new Vector3(1f, 2f, 3f)), new Transform3D(Basis.Identity, new Vector3(3f, 2f, 1f)));
		test.CheckEquality("NetworkId", new NetworkVarNetworkId(), new NetworkId(5u), new NetworkId(5u), new NetworkId(6u));
		test.CheckEquality<byte>("OwnerIndex", new NetworkVarOwnerIndex(0), 1, 1, 2);
		test.CheckEquality("PositionCompressed", new NetworkVarPositionCompressed(), new Vector3(1f, 2f, 3f), new Vector3(1f, 2f, 3f), new Vector3(3f, 2f, 1f));
		test.CheckEquality("VelocityCompressed", new NetworkVarVelocityCompressed(), new Vector3(1f, 2f, 3f), new Vector3(1f, 2f, 3f), new Vector3(3f, 2f, 1f));
		test.CheckEquality("ByteArray", new NetworkVarByteArray(), new byte[2] { 1, 2 }, new byte[2] { 1, 2 }, new byte[2] { 2, 1 }, "1,1,1");
		CheckCompression(test);
		WarnAboutMissingTypes();
		test.Finish();
		tree.Quit();
	}

	private static void CheckCompression(SerializationSelfTest test)
	{
		Vector3[] array = new Vector3[10]
		{
			new Vector3(0f, 0f, -1f),
			new Vector3(0f, 0f, 1f),
			new Vector3(1f, 0f, 0f),
			new Vector3(-1f, 0f, 0f),
			new Vector3(0f, 1f, 0f),
			new Vector3(0f, -1f, 0f),
			new Vector3(0f, 0.6f, -0.8f),
			new Vector3(0.6f, 0f, -0.8f),
			new Vector3(0.3f, -0.2f, -0.9f).Normalized(),
			new Vector3(-0.5f, 0.5f, 0.7071f).Normalized()
		};
		for (int i = 0; i < array.Length; i++)
		{
			Vector3 direction = array[i];
			(ushort, ushort) encoded = NetworkCompression.EncodeOctahedral(direction);
			Vector3 decoded = NetworkCompression.DecodeOctahedral(encoded.Item1, encoded.Item2);
			float dot = direction.Dot(decoded);
			test.Expect($"Octahedral {direction}", dot > 0.9999f, $"{decoded} dot {dot:F6}");
		}
		(ushort, ushort) zero = NetworkCompression.EncodeOctahedral(Vector3.Zero);
		test.Expect("Octahedral zero vector", NetworkCompression.DecodeOctahedral(zero.Item1, zero.Item2).IsFinite(), "decodes to a finite vector");
		Vector3 angularZero = NetworkCompression.DecompressAngularVelocity(NetworkCompression.CompressAngularVelocity(Vector3.Zero));
		test.Expect("AngularVelocity zero", angularZero == Vector3.Zero, angularZero.ToString());
		Vector3 vector = new Vector3(3.3f, -5.1f, 9.9f);
		Vector3 angularDecoded = NetworkCompression.DecompressAngularVelocity(NetworkCompression.CompressAngularVelocity(vector));
		Vector3 angularError = (vector - angularDecoded).Abs();
		float angularStep = 0.019569471f;
		test.Expect("AngularVelocity round trip", angularError.X <= angularStep * 0.51f && angularError.Y <= angularStep * 0.51f && angularError.Z <= angularStep * 0.51f, angularDecoded.ToString());
		Vector3 velocityZero = NetworkCompression.DecompressVelocity(NetworkCompression.CompressVelocity(Vector3.Zero));
		test.Expect("Velocity zero", velocityZero == Vector3.Zero, velocityZero.ToString());
		Vector3 vector2 = new Vector3(12.34f, -56.78f, 0.01f);
		Vector3 velocityError = (vector2 - NetworkCompression.DecompressVelocity(NetworkCompression.CompressVelocity(vector2))).Abs();
		float velocityStep = 0.003051851f;
		test.Expect("Velocity round trip", velocityError.X <= velocityStep && velocityError.Y <= velocityStep && velocityError.Z <= velocityStep, velocityError.ToString());
		float byteWorst = 0f;
		float ushortWorst = 0f;
		for (int j = 0; j <= 1000; j++)
		{
			float value = (float)j * 0.01f;
			byteWorst = Mathf.Max(byteWorst, Mathf.Abs(value - NetworkCompression.DecodeFromByte(NetworkCompression.EncodeToByte(value, 10f), 10f)));
			ushortWorst = Mathf.Max(ushortWorst, Mathf.Abs(value - NetworkCompression.DecodeFromUshort(NetworkCompression.EncodeToUshort(value, 10f), 10f)));
		}
		test.Expect("Byte rounding", byteWorst <= 0.02f, $"worst error {byteWorst:F6}");
		test.Expect("Ushort rounding", ushortWorst <= 7.782101E-05f, $"worst error {ushortWorst:F8}");
		Quaternion identity = NetworkCompression.DecompressQuaternion(NetworkCompression.CompressQuaternion(Quaternion.Identity));
		test.Expect("Quaternion identity", identity == Quaternion.Identity, identity.ToString());
		Quaternion[] array2 = new Quaternion[7]
		{
			new Quaternion(0f, 0f, 0f, -1f),
			new Quaternion(Vector3.Up, 1f),
			new Quaternion(Vector3.Right, -2.5f),
			new Quaternion(new Vector3(1f, 2f, 3f).Normalized(), 0.7f),
			new Quaternion(new Vector3(-3f, 1f, 0.5f).Normalized(), 3f),
			new Quaternion(0.5f, 0.5f, 0.5f, 0.5f),
			new Quaternion(0.7071068f, 0f, 0f, 0.7071068f)
		};
		for (int i = 0; i < array2.Length; i++)
		{
			Quaternion rotation = array2[i];
			Quaternion decoded2 = NetworkCompression.DecompressQuaternion(NetworkCompression.CompressQuaternion(rotation));
			double dot2 = Math.Min(1.0, Math.Abs((double)rotation.Normalized().Dot(decoded2)));
			double angle = 2.0 * Math.Acos(dot2) * 180.0 / Math.PI;
			test.Expect($"Quaternion {rotation}", angle < 0.25, $"error {angle:F4} deg");
		}
		Vector3 min = new Vector3(-1000f, -4000f, -1000f);
		Vector3 max = new Vector3(1000f, 100f, 1000f);
		Vector3 vector3 = new Vector3(123.456f, -3210.987f, -999.5f);
		Vector3 positionError = (vector3 - NetworkCompression.DecompressPosition(NetworkCompression.CompressPosition(vector3, min, max), min, max)).Abs();
		Vector3 positionStep = (max - min) / 1048575f;
		test.Expect("Position round trip", positionError.X <= positionStep.X && positionError.Y <= positionStep.Y && positionError.Z <= positionStep.Z, positionError.ToString());
	}

	private static void WarnAboutMissingTypes()
	{
		string source = (File.Exists(ProjectSettings.GlobalizePath("res://scripts/debug/PratfallSerializationTest.cs")) ? File.ReadAllText(ProjectSettings.GlobalizePath("res://scripts/debug/PratfallSerializationTest.cs")) : null);
		if (source == null)
		{
			return;
		}
		Type[] types = typeof(PratfallSerializationTest).Assembly.GetTypes();
		foreach (Type type in types)
		{
			if (!type.IsAbstract && !type.IsGenericTypeDefinition && (!type.IsNotPublic || type.IsNestedPublic) && ((typeof(ISerializationCallbackReceiver).IsAssignableFrom(type) && type.IsValueType) || (typeof(NetworkVarBase).IsAssignableFrom(type) && !type.IsGenericType)))
			{
				string name = type.Name;
				if (!(name == "NetworkVarNode") && !(name == "NetworkVarNetworkComponent") && !source.Contains(type.Name))
				{
					Log.Always("[sertest] not in the list: " + type.FullName, Log.LogLevel.Info, null, "C:\\Dev\\pratfall\\Project\\scripts\\debug\\PratfallSerializationTest.cs", 247);
				}
			}
		}
	}
}
