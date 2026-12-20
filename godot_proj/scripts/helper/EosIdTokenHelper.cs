using System;
using System.Text;
using Epic.OnlineServices;
using Epic.OnlineServices.Connect;

public static class EosIdTokenHelper
{
	public static string CopyIdToken()
	{
		if (!EosManager.IsLoggedIn || EosManager.LocalUser == null)
		{
			return null;
		}
		CopyIdTokenOptions options = new CopyIdTokenOptions
		{
			LocalUserId = EosManager.LocalUser
		};
		if (EosManager.Platform.GetConnectInterface().CopyIdToken(ref options, out var idToken) != Result.Success || !idToken.HasValue)
		{
			return null;
		}
		return idToken.Value.JsonWebToken;
	}

	public static void LogClaims(string token)
	{
		string[] parts = token?.Split('.');
		if (parts == null || parts.Length != 3)
		{
			return;
		}
		try
		{
		}
		catch (FormatException)
		{
		}
	}

	private static string DecodeBase64Url(string value)
	{
		string base64 = value.Replace('-', '+').Replace('_', '/');
		base64 = base64.PadRight(base64.Length + (4 - base64.Length % 4) % 4, '=');
		return Encoding.UTF8.GetString(Convert.FromBase64String(base64));
	}
}
