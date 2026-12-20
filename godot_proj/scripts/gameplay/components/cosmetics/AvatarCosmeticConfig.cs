#define QH_CRASH_REPORTER_ENABLED
using System;
using System.Collections.Generic;
using Godot;
#if !IOS && !DISABLE_STEAMWORKS
using Steamworks;
#endif

[Tool]
[GlobalClass]
public partial class AvatarCosmeticConfig : CosmeticConfig, IPersistentId
{
	[ExportGroup("Avatar", "")]
	[Export(PropertyHint.None, "")]
	public int TargetSize = 1024;

	[Export(PropertyHint.None, "")]
	public int OffsetX = 180;

	[Export(PropertyHint.None, "")]
	public int OffsetY = 180;

	private static readonly Dictionary<ulong, Image> AvatarCache = new Dictionary<ulong, Image>(8);

	private static readonly Dictionary<ulong, (Texture2D, Texture2D)> TextureCache = new Dictionary<ulong, (Texture2D, Texture2D)>(8);

	public override void GetTextures(IEntity entity, Action<Texture2D, Texture2D, Texture2D, Texture2D> callback)
	{
#if !IOS && !DISABLE_STEAMWORKS
		SteamId steamId = GetSteamId(entity);
		if (TextureCache.TryGetValue(steamId.Value, out var textures))
		{
			callback(textures.Item1, textures.Item2, Emission, Normal);
			return;
		}
		LoadSteamAvatar(steamId, delegate(Image image)
		{
			if (image.IsValid())
			{
				Vector2I offset = new Vector2I(OffsetX, 1024 - image.GetWidth() - OffsetY);
				ImageTexture imageTexture = CreateTextureWithOffset(image, TargetSize, offset);
				ImageTexture imageTexture2 = CreateMaskWithOffset(image, TargetSize, offset);
				TextureCache[steamId.Value] = (imageTexture, imageTexture2);
				callback(imageTexture, imageTexture2, Emission, Normal);
			}
		});
#endif
	}

	public override bool IsVisible()
	{
		return base.IsVisible();
	}

#if !IOS && !DISABLE_STEAMWORKS
	private void LoadSteamAvatar(SteamId steamId, Action<Image> onComplete)
	{
		if (!AvatarCache.TryGetValue(steamId.Value, out var avatar))
		{
			Steam.GetUserAvatar(steamId, delegate(Image image)
			{
				if (image.IsValid())
				{
					AvatarCache[steamId.Value] = image;
				}
				onComplete?.Invoke(image);
			});
		}
		else
		{
			onComplete?.Invoke(avatar);
		}
	}
#endif

	private static ImageTexture CreateTexture(Image source)
	{
		return ImageTexture.CreateFromImage(source);
	}

	private static ImageTexture CreateTextureWithOffset(Image smallImage, int targetSize = 1024, Vector2I offset = default(Vector2I))
	{
		smallImage.Convert(Image.Format.Rgba8);
		int smallWidth = smallImage.GetWidth();
		int smallHeight = smallImage.GetHeight();
		Image image = Image.CreateEmpty(targetSize, targetSize, useMipmaps: false, Image.Format.Rgba8);
		image.Fill(Colors.Transparent);
		if (offset == default(Vector2I))
		{
			offset = new Vector2I(0, targetSize - smallHeight);
		}
		image.BlitRect(smallImage, new Rect2I(0, 0, smallWidth, smallHeight), offset);
		return ImageTexture.CreateFromImage(image);
	}

	private static ImageTexture CreateMaskWithOffset(Image smallImage, int targetSize = 1024, Vector2I offset = default(Vector2I))
	{
		smallImage.Convert(Image.Format.Rgba8);
		int smallWidth = smallImage.GetWidth();
		int smallHeight = smallImage.GetHeight();
		Image largeMask = Image.CreateEmpty(targetSize, targetSize, useMipmaps: false, Image.Format.R8);
		largeMask.Fill(Colors.Black);
		if (offset == default(Vector2I))
		{
			offset = new Vector2I(0, targetSize - smallHeight);
		}
		for (int y = 0; y < smallHeight; y++)
		{
			for (int x = 0; x < smallWidth; x++)
			{
				float alpha = smallImage.GetPixel(x, y).A;
				largeMask.SetPixel(x + offset.X, y + offset.Y, new Color(alpha, 0f, 0f));
			}
		}
		return ImageTexture.CreateFromImage(largeMask);
	}

#if !IOS && !DISABLE_STEAMWORKS
	private SteamId GetSteamId(IEntity entity)
	{
		try
		{
			NetworkComponent networkComponent = entity.NetworkComponent;
			if (!networkComponent.IsValid())
			{
				return Steam.UserId;
			}
			NetworkLobbyMember member = Network.LobbyManager.GetMemberByIndex(networkComponent.OwnerIndex);
			if (member != null)
			{
				return member.SteamUserId;
			}
		}
		catch (Exception exception)
		{
			CrashReporter.CaptureException(exception);
		}
		return Steam.UserId;
	}
#endif
}
