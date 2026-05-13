using System;
using System.Drawing;
using System.IO;

namespace GestureControlUI;

internal static class UiAssets
{
	internal static Image? LoadLogoImage()
	{
		string logoPath = Path.Combine(AppContext.BaseDirectory, "assets", "motionai.png");
		if (!File.Exists(logoPath))
		{
			return null;
		}

		try
		{
			using Image source = Image.FromFile(logoPath);
			return new Bitmap(source);
		}
		catch
		{
			return null;
		}
	}
}
