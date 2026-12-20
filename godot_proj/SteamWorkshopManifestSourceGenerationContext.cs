using System;
using System.CodeDom.Compiler;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(SteamWorkshopManifest))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.15.2217")]
internal class SteamWorkshopManifestSourceGenerationContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<SteamWorkshopManifest>? _SteamWorkshopManifest;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<ulong>? _UInt64;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_WorkshopId = JsonEncodedText.Encode("WorkshopId");

	private static readonly JsonEncodedText PropName_FolderName = JsonEncodedText.Encode("FolderName");

	public JsonTypeInfo<SteamWorkshopManifest> SteamWorkshopManifest => _SteamWorkshopManifest ?? (_SteamWorkshopManifest = (JsonTypeInfo<SteamWorkshopManifest>)base.Options.GetTypeInfo(typeof(SteamWorkshopManifest)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<ulong> UInt64 => _UInt64 ?? (_UInt64 = (JsonTypeInfo<ulong>)base.Options.GetTypeInfo(typeof(ulong)));

	public static SteamWorkshopManifestSourceGenerationContext Default { get; } = new SteamWorkshopManifestSourceGenerationContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<SteamWorkshopManifest> Create_SteamWorkshopManifest(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<SteamWorkshopManifest> jsonTypeInfo))
		{
			JsonObjectInfoValues<SteamWorkshopManifest> objectInfo = new JsonObjectInfoValues<SteamWorkshopManifest>
			{
				ObjectCreator = () => new SteamWorkshopManifest(),
				ObjectWithParameterizedConstructorCreator = null,
				PropertyMetadataInitializer = (JsonSerializerContext _) => SteamWorkshopManifestPropInit(options),
				ConstructorParameterMetadataInitializer = null,
				SerializeHandler = SteamWorkshopManifestSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] SteamWorkshopManifestPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[2];
		JsonPropertyInfoValues<ulong> info0 = new JsonPropertyInfoValues<ulong>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SteamWorkshopManifest),
			Converter = null,
			Getter = (object obj) => ((SteamWorkshopManifest)obj).WorkshopId,
			Setter = delegate(object obj, ulong value)
			{
				((SteamWorkshopManifest)obj).WorkshopId = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "WorkshopId",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<string> info1 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(SteamWorkshopManifest),
			Converter = null,
			Getter = (object obj) => ((SteamWorkshopManifest)obj).FolderName,
			Setter = delegate(object obj, string? value)
			{
				((SteamWorkshopManifest)obj).FolderName = value;
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "FolderName",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		return array;
	}

	private void SteamWorkshopManifestSerializeHandler(Utf8JsonWriter writer, SteamWorkshopManifest? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteNumber(PropName_WorkshopId, value.WorkshopId);
		writer.WriteString(PropName_FolderName, value.FolderName);
		writer.WriteEndObject();
	}

	private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ulong> Create_UInt64(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ulong> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ulong>(options, JsonMetadataServices.UInt64Converter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	public SteamWorkshopManifestSourceGenerationContext()
		: base(null)
	{
	}

	public SteamWorkshopManifestSourceGenerationContext(JsonSerializerOptions options)
		: base(options)
	{
	}

	private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
	{
		JsonConverter converter = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
		if (converter != null)
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, converter);
			return true;
		}
		jsonTypeInfo = null;
		return false;
	}

	private static JsonConverter? GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
	{
		for (int i = 0; i < options.Converters.Count; i++)
		{
			JsonConverter converter = options.Converters[i];
			if (converter != null && converter.CanConvert(type))
			{
				return ExpandConverter(type, converter, options, validateCanConvert: false);
			}
		}
		return null;
	}

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
	{
		if (validateCanConvert && !converter.CanConvert(type))
		{
			throw new InvalidOperationException($"The converter '{converter.GetType()}' is not compatible with the type '{type}'.");
		}
		if (converter is JsonConverterFactory factory)
		{
			converter = factory.CreateConverter(type, options);
			if (converter == null || converter is JsonConverterFactory)
			{
				throw new InvalidOperationException($"The converter '{factory.GetType()}' cannot return null or a JsonConverterFactory instance.");
			}
		}
		return converter;
	}

	public override JsonTypeInfo? GetTypeInfo(Type type)
	{
		base.Options.TryGetTypeInfo(type, out JsonTypeInfo typeInfo);
		return typeInfo;
	}

	JsonTypeInfo? IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
	{
		if (type == typeof(SteamWorkshopManifest))
		{
			return Create_SteamWorkshopManifest(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(ulong))
		{
			return Create_UInt64(options);
		}
		return null;
	}
}
