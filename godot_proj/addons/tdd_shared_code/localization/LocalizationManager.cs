#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Godot;
using Godot.Collections;

public partial class LocalizationManager : Node
{
	public delegate void LocaleChanged(string locale);

	public const string DEBUG_LOCALE = "debug";

	public const string VALIDATE_LOCALE = "validate";

	public const string USER_LOCALE_PREFIX = "zuser";

	private const string LatinAmericanSpanishLocale = "es_MX";

	private const string BrazilianPortugueseLocale = "pt_BR";

	public static LocalizationManager Instance;

	public static string OverrideOsLocale;

	private string _cachedUserDataPath;

	private readonly System.Collections.Generic.Dictionary<string, string> _userLanguageNames = new System.Collections.Generic.Dictionary<string, string>();

	public List<string> AvailableLocales { get; } = new List<string>();

	public static event LocaleChanged OnLocalChanged;

	public override void _EnterTree()
	{
		base._EnterTree();
		Instance = this;
	}

	public override void _Notification(int what)
	{
		base._Notification(what);
		if ((long)what == 2010)
		{
			OnLocalChanged?.Invoke(TranslationServer.GetLocale());
		}
	}

	public void LoadUserLocalizations()
	{
		if (Game.Config.AllowUserLocalization && Game.Platform.IsSupportingDirectFileAccess())
		{
			CreateUserDataDirectory();
			CreateTemplateJsonFile();
			LoadJsonFiles();
		}
		UpdateAvailableLocales();
	}

	public bool IsLocaleAvailable(string locale)
	{
		return AvailableLocales.Contains(locale);
	}

	public int GetIndexOfLocale(string locale)
	{
		for (int i = 0; i < AvailableLocales.Count; i++)
		{
			if (AvailableLocales[i].Equals(locale))
			{
				return i;
			}
		}
		return 0;
	}

	public string GetLocaleForIndex(int index)
	{
		if (index < 0 || index >= AvailableLocales.Count)
		{
			return "en";
		}
		return AvailableLocales[index];
	}

	public static string GetComputerLanguage()
	{
		if (!string.IsNullOrEmpty(OverrideOsLocale))
		{
			return OverrideOsLocale;
		}
		return GetBestMatchingLocale(Game.Platform?.GetSystemLocale() ?? OS.GetLocale());
	}

	public static string GetBestMatchingLocale(string osLocale)
	{
		if (string.IsNullOrEmpty(osLocale))
		{
			return "en";
		}
		osLocale = osLocale.Replace('-', '_');
		string[] loadedLocales = TranslationServer.GetLoadedLocales();
		if (osLocale.StartsWith("es_", StringComparison.Ordinal) && !osLocale.StartsWith("es_ES", StringComparison.Ordinal) && System.Array.IndexOf(loadedLocales, "es_MX") >= 0)
		{
			return "es_MX";
		}
		bool isBrazilianLocale = osLocale.StartsWith("pt_BR", StringComparison.Ordinal);
		string bestLocale = "en";
		int bestScore = 0;
		string[] array = loadedLocales;
		foreach (string locale in array)
		{
			if (isBrazilianLocale || !locale.StartsWith("pt_BR", StringComparison.Ordinal))
			{
				int score = TranslationServer.CompareLocales(osLocale, locale);
				if (score > bestScore)
				{
					bestScore = score;
					bestLocale = locale;
				}
			}
		}
		return bestLocale;
	}

	private void CreateUserDataDirectory()
	{
		try
		{
			if (!string.IsNullOrEmpty(_cachedUserDataPath))
			{
				return;
			}
			string rootPath = Game.Platform.GetUserDataPath();
			if (!string.IsNullOrEmpty(rootPath))
			{
				_cachedUserDataPath = rootPath + "/localization";
				if (!DirAccess.DirExistsAbsolute(_cachedUserDataPath))
				{
					DirAccess.MakeDirAbsolute(_cachedUserDataPath);
				}
			}
		}
		catch (Exception)
		{
		}
	}

	private void LoadJsonFiles()
	{
		try
		{
			using DirAccess directory = DirAccess.Open(_cachedUserDataPath);
			directory.ListDirBegin();
			string fileName = directory.GetNext();
			while (!string.IsNullOrEmpty(fileName))
			{
				try
				{
					if (directory.CurrentIsDir() || !fileName.EndsWith(".json"))
					{
						fileName = directory.GetNext();
						continue;
					}
					string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
					if (fileNameWithoutExtension.StartsWith("_"))
					{
						fileName = directory.GetNext();
						continue;
					}
					using Godot.FileAccess file = Godot.FileAccess.Open(_cachedUserDataPath + "/" + fileName, Godot.FileAccess.ModeFlags.Read);
					if (file == null)
					{
						fileName = directory.GetNext();
						continue;
					}
					string locale = "zuser" + fileNameWithoutExtension;
					System.Collections.Generic.Dictionary<string, string>? dictionary = JsonSerializer.Deserialize(file.GetAsText(), LocalizationSourceGenerationContext.Default.DictionaryStringString);
					Translation translation = new Translation
					{
						Locale = locale
					};
					foreach (KeyValuePair<string, string> pair in dictionary)
					{
						translation.AddMessage(new StringName(pair.Key), new StringName(pair.Value));
					}
					TranslationServer.AddTranslation(translation);
					_userLanguageNames[locale] = fileNameWithoutExtension;
					fileName = directory.GetNext();
				}
				catch (Exception)
				{
				}
			}
			directory.ListDirEnd();
		}
		catch (Exception)
		{
		}
	}

	public void UpdateAvailableLocales()
	{
		AvailableLocales.Clear();
		AvailableLocales.Add("en");
		string[] loadedLocales = TranslationServer.GetLoadedLocales();
		foreach (string locale in loadedLocales)
		{
			AvailableLocales.Add(locale);
		}
	}

	private void CreateTemplateJsonFile()
	{
		try
		{
			string[] loadedLocales = TranslationServer.GetLoadedLocales();
			if (loadedLocales.Length == 0)
			{
				return;
			}
			Translation translation = null;
			string[] array = loadedLocales;
			for (int i = 0; i < array.Length; i++)
			{
				Array<Translation> translations = TranslationServer.FindTranslations(array[i], exact: false);
				if (translations != null && translations.Count > 0)
				{
					translation = translations[0];
					break;
				}
			}
			if (!translation.IsValid())
			{
				return;
			}
			System.Collections.Generic.Dictionary<string, string> keys = new System.Collections.Generic.Dictionary<string, string>(256);
			foreach (Variant value in translation.Messages.Keys)
			{
				try
				{
					string key = GetFirstValidString(value.AsStringArray());
					keys[key] = key;
				}
				catch (Exception exception)
				{
					CrashReporter.CaptureException(exception);
				}
			}
			string json = JsonSerializer.Serialize(keys, LocalizationSourceGenerationContext.Default.DictionaryStringString);
			using Godot.FileAccess file = Godot.FileAccess.Open(_cachedUserDataPath + "/_template.json", Godot.FileAccess.ModeFlags.Write);
			file?.StoreString(json);
		}
		catch (Exception)
		{
		}
	}

	public string GetUserLanguageName(string locale)
	{
		return _userLanguageNames.GetValueOrDefault(locale, locale);
	}

	private static string GetFirstValidString(string[] values, string defaultValue = null)
	{
		if (values == null || values.Length == 0)
		{
			return defaultValue;
		}
		foreach (string value in values)
		{
			if (value != null && value.Length > 0)
			{
				return value;
			}
		}
		return defaultValue;
	}
}
