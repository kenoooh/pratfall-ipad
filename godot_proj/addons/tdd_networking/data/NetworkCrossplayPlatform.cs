using System;

[Flags]
public enum NetworkCrossplayPlatform
{
	None = 0,
	Steam = 1,
	PS5 = 2,
	Gdk = 4,
	Switch2 = 8,
	All = Steam | PS5 | Gdk | Switch2
}
