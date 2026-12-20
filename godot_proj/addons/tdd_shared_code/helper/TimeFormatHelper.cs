using System;

public static class TimeFormatHelper
{
	public static string FormatMilliseconds(ulong totalMilliseconds)
	{
		ulong hours = totalMilliseconds / 3600000;
		ulong minutes = totalMilliseconds % 3600000 / 60000;
		ulong seconds = totalMilliseconds % 60000 / 1000;
		ulong millis = totalMilliseconds % 1000;
		return string.Create(12, (hours, minutes, seconds, millis), delegate(Span<char> span, (ulong hours, ulong minutes, ulong seconds, ulong millis) state)
		{
			span[0] = (char)(48 + state.hours / 10 % 10);
			span[1] = (char)(48 + state.hours % 10);
			span[2] = ':';
			span[3] = (char)(48 + state.minutes / 10 % 10);
			span[4] = (char)(48 + state.minutes % 10);
			span[5] = ':';
			span[6] = (char)(48 + state.seconds / 10 % 10);
			span[7] = (char)(48 + state.seconds % 10);
			span[8] = '.';
			span[9] = (char)(48 + state.millis / 100);
			span[10] = (char)(48 + state.millis / 10 % 10);
			span[11] = (char)(48 + state.millis % 10);
		});
	}

	public static string FormatSeconds(ulong totalSeconds)
	{
		ulong hours = totalSeconds / 3600;
		ulong minutes = totalSeconds % 3600 / 60;
		ulong seconds = totalSeconds % 60;
		return string.Create(8, (hours, minutes, seconds), delegate(Span<char> span, (ulong hours, ulong minutes, ulong seconds) state)
		{
			span[0] = (char)(48 + state.hours / 10 % 10);
			span[1] = (char)(48 + state.hours % 10);
			span[2] = ':';
			span[3] = (char)(48 + state.minutes / 10 % 10);
			span[4] = (char)(48 + state.minutes % 10);
			span[5] = ':';
			span[6] = (char)(48 + state.seconds / 10 % 10);
			span[7] = (char)(48 + state.seconds % 10);
		});
	}
}
