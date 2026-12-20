using System;
using Godot;

[Tool]
[GlobalClass]
public partial class FlagCosmeticConfig : CosmeticConfig, IPersistentId
{
	[Export(PropertyHint.None, "")]
	public int TargetSize = 1024;

	[Export(PropertyHint.None, "")]
	public int OffsetX = 180;

	[Export(PropertyHint.None, "")]
	public int OffsetY = 180;

	[Export(PropertyHint.None, "")]
	public Texture2D SampleFlag;

	public static Texture2D GetFlagWithRegion(string region)
	{
		if (string.IsNullOrEmpty(region))
		{
			return null;
		}
		region = region.Replace("/", "");
		region = region.Replace(".", "");
		string path = "res://assets/textures/kenney_flag-pack/Large (2×)/" + region + ".png";
		if (!ResourceLoader.Exists(path))
		{
			return null;
		}
		return GD.Load<Texture2D>(path);
	}

	public override void GetTextures(IEntity entity, Action<Texture2D, Texture2D, Texture2D, Texture2D> callback)
	{
		if (!SampleFlag.IsValid() || !(entity is Player player))
		{
			return;
		}
		Image image = SampleFlag.GetImage();
		if (player.IsValid())
		{
			Texture2D texture = GetFlagWithRegion(player.GetFlagRegion());
			if (texture.IsValid())
			{
				image = texture.GetImage();
			}
		}
		if (image.IsValid())
		{
			Vector2I offset = new Vector2I(OffsetX, 1024 - image.GetWidth() - OffsetY);
			ImageTexture avatar = CreateTextureWithOffset(image, TargetSize, offset);
			ImageTexture mask = CreateMaskWithOffset(image, TargetSize, offset);
			callback(avatar, mask, Emission, Normal);
		}
	}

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
				if (x != 0 && y != 0 && x != smallWidth - 1 && y != smallHeight - 1)
				{
					float alpha = smallImage.GetPixel(x, y).A;
					largeMask.SetPixel(x + offset.X, y + offset.Y, new Color(alpha, 0f, 0f));
				}
			}
		}
		return ImageTexture.CreateFromImage(largeMask);
	}
}
