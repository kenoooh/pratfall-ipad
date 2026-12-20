using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks.Ugc;
#endif

[JsonSourceGenerationOptions(WriteIndented = true, PropertyNameCaseInsensitive = true)]
[JsonSerializable(typeof(ModManifest))]
[JsonSerializable(typeof(List<string>))]
[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.15.2217")]
internal class ModManifestSourceGenerationContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	private JsonTypeInfo<bool>? _Boolean;

	private JsonTypeInfo<ModManifest>? _ModManifest;

	private JsonTypeInfo<List<string>>? _ListString;

	private JsonTypeInfo<string>? _String;

	private JsonTypeInfo<string[]>? _StringArray;

	private static readonly JsonSerializerOptions s_defaultOptions = new JsonSerializerOptions
	{
		PropertyNameCaseInsensitive = true,
		WriteIndented = true
	};

	private static readonly JsonEncodedText PropName_Name = JsonEncodedText.Encode("Name");

	private static readonly JsonEncodedText PropName_Version = JsonEncodedText.Encode("Version");

	private static readonly JsonEncodedText PropName_Description = JsonEncodedText.Encode("Description");

	private static readonly JsonEncodedText PropName_Author = JsonEncodedText.Encode("Author");

	private static readonly JsonEncodedText PropName_Tags = JsonEncodedText.Encode("Tags");

	private static readonly JsonEncodedText PropName_PackageName = JsonEncodedText.Encode("PackageName");

	private static readonly JsonEncodedText PropName_SkipRootSceneLoad = JsonEncodedText.Encode("SkipRootSceneLoad");

	private static readonly JsonEncodedText PropName_Assembly = JsonEncodedText.Encode("Assembly");

	private static readonly JsonEncodedText PropName_AutoLoad = JsonEncodedText.Encode("AutoLoad");

	public JsonTypeInfo<bool> Boolean => _Boolean ?? (_Boolean = (JsonTypeInfo<bool>)base.Options.GetTypeInfo(typeof(bool)));

	public JsonTypeInfo<ModManifest> ModManifest => _ModManifest ?? (_ModManifest = (JsonTypeInfo<ModManifest>)base.Options.GetTypeInfo(typeof(ModManifest)));

	public JsonTypeInfo<List<string>> ListString => _ListString ?? (_ListString = (JsonTypeInfo<List<string>>)base.Options.GetTypeInfo(typeof(List<string>)));

	public JsonTypeInfo<string> String => _String ?? (_String = (JsonTypeInfo<string>)base.Options.GetTypeInfo(typeof(string)));

	public JsonTypeInfo<string[]> StringArray => _StringArray ?? (_StringArray = (JsonTypeInfo<string[]>)base.Options.GetTypeInfo(typeof(string[])));

	public static ModManifestSourceGenerationContext Default { get; } = new ModManifestSourceGenerationContext(new JsonSerializerOptions(s_defaultOptions));

	protected override JsonSerializerOptions? GeneratedSerializerOptions { get; } = s_defaultOptions;

	private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<bool> jsonTypeInfo))
		{
			jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private JsonTypeInfo<ModManifest> Create_ModManifest(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<ModManifest> jsonTypeInfo))
		{
			JsonObjectInfoValues<ModManifest> objectInfo = new JsonObjectInfoValues<ModManifest>
			{
				ObjectCreator = null,
				ObjectWithParameterizedConstructorCreator = (object[] args) => new ModManifest
				{
					Name = (string)args[0],
					Version = (string)args[1],
					Description = (string)args[2],
					Author = (string)args[3],
					Tags = (string[])args[4],
					PackageName = (string)args[5],
					SkipRootSceneLoad = (bool)args[6],
					Assembly = (string)args[7],
					AutoLoad = (bool)args[8]
				},
				PropertyMetadataInitializer = (JsonSerializerContext _) => ModManifestPropInit(options),
				ConstructorParameterMetadataInitializer = ModManifestCtorParamInit,
				SerializeHandler = ModManifestSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private static JsonPropertyInfo[] ModManifestPropInit(JsonSerializerOptions options)
	{
		JsonPropertyInfo[] array = new JsonPropertyInfo[17];
		JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).Name,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Name",
			JsonPropertyName = null
		};
		array[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
		JsonPropertyInfoValues<string> info1 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).Version,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Version",
			JsonPropertyName = null
		};
		array[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
		JsonPropertyInfoValues<string> info2 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).Description,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Description",
			JsonPropertyName = null
		};
		array[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
		JsonPropertyInfoValues<string> info3 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).Author,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Author",
			JsonPropertyName = null
		};
		array[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
		JsonPropertyInfoValues<string[]> info4 = new JsonPropertyInfoValues<string[]>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).Tags,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Tags",
			JsonPropertyName = null
		};
		array[4] = JsonMetadataServices.CreatePropertyInfo(options, info4);
		JsonPropertyInfoValues<string> info5 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).PackageName,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "PackageName",
			JsonPropertyName = null
		};
		array[5] = JsonMetadataServices.CreatePropertyInfo(options, info5);
		JsonPropertyInfoValues<bool> info6 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).SkipRootSceneLoad,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SkipRootSceneLoad",
			JsonPropertyName = null
		};
		array[6] = JsonMetadataServices.CreatePropertyInfo(options, info6);
		JsonPropertyInfoValues<string> info7 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).Assembly,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Assembly",
			JsonPropertyName = null
		};
		array[7] = JsonMetadataServices.CreatePropertyInfo(options, info7);
		JsonPropertyInfoValues<bool> info8 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = (object obj) => ((ModManifest)obj).AutoLoad,
			Setter = delegate
			{
				throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode.");
			},
			IgnoreCondition = null,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "AutoLoad",
			JsonPropertyName = null
		};
		array[8] = JsonMetadataServices.CreatePropertyInfo(options, info8);
		JsonPropertyInfoValues<string> info9 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "Directory",
			JsonPropertyName = null
		};
		array[9] = JsonMetadataServices.CreatePropertyInfo(options, info9);
		JsonPropertyInfoValues<string> info10 = new JsonPropertyInfoValues<string>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "DirectoryName",
			JsonPropertyName = null
		};
		array[10] = JsonMetadataServices.CreatePropertyInfo(options, info10);
		JsonPropertyInfoValues<bool> info11 = new JsonPropertyInfoValues<bool>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "IsSteamWorkshopMod",
			JsonPropertyName = null
		};
		array[11] = JsonMetadataServices.CreatePropertyInfo(options, info11);
		JsonPropertyInfoValues<SteamWorkshopManifest> info12 = new JsonPropertyInfoValues<SteamWorkshopManifest>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SteamWorkshopManifest",
			JsonPropertyName = null
		};
		array[12] = JsonMetadataServices.CreatePropertyInfo(options, info12);
#if !IOS && !DISABLE_STEAMWORKS
		JsonPropertyInfoValues<Item> info13 = new JsonPropertyInfoValues<Item>
#else
		JsonPropertyInfoValues<object> info13 = new JsonPropertyInfoValues<object>
#endif
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "SteamWorkshopItem",
			JsonPropertyName = null
		};
		array[13] = JsonMetadataServices.CreatePropertyInfo(options, info13);
		JsonPropertyInfoValues<Node> info14 = new JsonPropertyInfoValues<Node>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "RootNode",
			JsonPropertyName = null
		};
		array[14] = JsonMetadataServices.CreatePropertyInfo(options, info14);
		JsonPropertyInfoValues<AssemblyLoadContext> info15 = new JsonPropertyInfoValues<AssemblyLoadContext>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LoadedAssemblyLoadContext",
			JsonPropertyName = null
		};
		array[15] = JsonMetadataServices.CreatePropertyInfo(options, info15);
		JsonPropertyInfoValues<Assembly> info16 = new JsonPropertyInfoValues<Assembly>
		{
			IsProperty = true,
			IsPublic = true,
			IsVirtual = false,
			DeclaringType = typeof(ModManifest),
			Converter = null,
			Getter = null,
			Setter = null,
			IgnoreCondition = JsonIgnoreCondition.Always,
			HasJsonInclude = false,
			IsExtensionData = false,
			NumberHandling = null,
			PropertyName = "LoadedAssembly",
			JsonPropertyName = null
		};
		array[16] = JsonMetadataServices.CreatePropertyInfo(options, info16);
		return array;
	}

	private void ModManifestSerializeHandler(Utf8JsonWriter writer, ModManifest? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartObject();
		writer.WriteString(PropName_Name, value.Name);
		writer.WriteString(PropName_Version, value.Version);
		writer.WriteString(PropName_Description, value.Description);
		writer.WriteString(PropName_Author, value.Author);
		writer.WritePropertyName(PropName_Tags);
		StringArraySerializeHandler(writer, value.Tags);
		writer.WriteString(PropName_PackageName, value.PackageName);
		writer.WriteBoolean(PropName_SkipRootSceneLoad, value.SkipRootSceneLoad);
		writer.WriteString(PropName_Assembly, value.Assembly);
		writer.WriteBoolean(PropName_AutoLoad, value.AutoLoad);
		writer.WriteEndObject();
	}

	private static JsonParameterInfoValues[] ModManifestCtorParamInit()
	{
		return new JsonParameterInfoValues[9]
		{
			new JsonParameterInfoValues
			{
				Name = "Name",
				ParameterType = typeof(string),
				Position = 0
			},
			new JsonParameterInfoValues
			{
				Name = "Version",
				ParameterType = typeof(string),
				Position = 1
			},
			new JsonParameterInfoValues
			{
				Name = "Description",
				ParameterType = typeof(string),
				Position = 2
			},
			new JsonParameterInfoValues
			{
				Name = "Author",
				ParameterType = typeof(string),
				Position = 3
			},
			new JsonParameterInfoValues
			{
				Name = "Tags",
				ParameterType = typeof(string[]),
				Position = 4
			},
			new JsonParameterInfoValues
			{
				Name = "PackageName",
				ParameterType = typeof(string),
				Position = 5
			},
			new JsonParameterInfoValues
			{
				Name = "SkipRootSceneLoad",
				ParameterType = typeof(bool),
				Position = 6
			},
			new JsonParameterInfoValues
			{
				Name = "Assembly",
				ParameterType = typeof(string),
				Position = 7
			},
			new JsonParameterInfoValues
			{
				Name = "AutoLoad",
				ParameterType = typeof(bool),
				Position = 8
			}
		};
	}

	private JsonTypeInfo<List<string>> Create_ListString(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<List<string>> jsonTypeInfo))
		{
			JsonCollectionInfoValues<List<string>> info = new JsonCollectionInfoValues<List<string>>
			{
				ObjectCreator = () => new List<string>(),
				SerializeHandler = ListStringSerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateListInfo<List<string>, string>(options, info);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void ListStringSerializeHandler(Utf8JsonWriter writer, List<string>? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Count; i++)
		{
			writer.WriteStringValue(value[i]);
		}
		writer.WriteEndArray();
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

	private JsonTypeInfo<string[]> Create_StringArray(JsonSerializerOptions options)
	{
		if (!TryGetTypeInfoForRuntimeCustomConverter(options, out JsonTypeInfo<string[]> jsonTypeInfo))
		{
			JsonCollectionInfoValues<string[]> info = new JsonCollectionInfoValues<string[]>
			{
				ObjectCreator = null,
				SerializeHandler = StringArraySerializeHandler
			};
			jsonTypeInfo = JsonMetadataServices.CreateArrayInfo(options, info);
			jsonTypeInfo.NumberHandling = null;
		}
		jsonTypeInfo.OriginatingResolver = this;
		return jsonTypeInfo;
	}

	private void StringArraySerializeHandler(Utf8JsonWriter writer, string[]? value)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		writer.WriteStartArray();
		for (int i = 0; i < value.Length; i++)
		{
			writer.WriteStringValue(value[i]);
		}
		writer.WriteEndArray();
	}

	public ModManifestSourceGenerationContext()
		: base(null)
	{
	}

	public ModManifestSourceGenerationContext(JsonSerializerOptions options)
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
		if (type == typeof(bool))
		{
			return Create_Boolean(options);
		}
		if (type == typeof(ModManifest))
		{
			return Create_ModManifest(options);
		}
		if (type == typeof(List<string>))
		{
			return Create_ListString(options);
		}
		if (type == typeof(string))
		{
			return Create_String(options);
		}
		if (type == typeof(string[]))
		{
			return Create_StringArray(options);
		}
		return null;
	}
}
