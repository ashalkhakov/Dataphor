/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/

using System;
using System.Globalization;

namespace Alphora.Dataphor
{
	/// <summary>
	/// Utility class to perform assembly name parsing.
	/// </summary>
	/// <remarks>
	/// The Silverlight Framework has prevented us from running
	/// Assembly.GetName() or using the AssemblyName constructor
	/// that would perform AssemblyName parsing, so this utility
	/// class performs those security critical tasks.
	/// </remarks>
	public static class AssemblyNameUtility
	{
		public static string GetName(string fullName)
		{
			if (fullName == null)
				throw new ArgumentNullException(nameof(fullName));

			ReadOnlySpan<char> span = fullName.AsSpan();
			int idx = span.IndexOf(',');
			if (idx == -1)
				return fullName;

			return span.Slice(0, idx).ToString();
		}
		
		public static Version GetVersion(string fullName)
		{
			if (string.IsNullOrEmpty(fullName))
				throw new ArgumentNullException(nameof(fullName));

			ReadOnlySpan<char> span = fullName.AsSpan();
			const string versionPrefix = "Version=";
			var idx = span.IndexOf(versionPrefix, StringComparison.OrdinalIgnoreCase);
			if (idx == -1)
				throw new ArgumentException("Invalid Assembly Name Format");

			// Move past 'Version='
			span = span.Slice(idx + versionPrefix.Length);

			// Find end of version (comma or end)
			var end = span.IndexOf(',');
			ReadOnlySpan<char> versionSpan = end == -1 ? span : span.Slice(0, end);
			versionSpan = versionSpan.Trim();

			var firstDot = versionSpan.IndexOf('.');
			if (firstDot == -1)
				throw new ArgumentException("Invalid Assembly Name Format");
			var secondDot = versionSpan.Slice(firstDot + 1).IndexOf('.');
			if (secondDot == -1)
				throw new ArgumentException("Invalid Assembly Name Format");
			secondDot += firstDot + 1;
			var thirdDot = versionSpan.Slice(secondDot + 1).IndexOf('.');
			if (thirdDot == -1)
				throw new ArgumentException("Invalid Assembly Name Format");
			thirdDot += secondDot + 1;

			// Extract components
			if (!int.TryParse(versionSpan.Slice(0, firstDot), CultureInfo.InvariantCulture, out var major))
				throw new ArgumentException("Invalid Assembly Name Format");
			if (!int.TryParse(versionSpan.Slice(firstDot + 1, secondDot - firstDot - 1), CultureInfo.InvariantCulture, out var minor))
				throw new ArgumentException("Invalid Assembly Name Format");
			if (!int.TryParse(versionSpan.Slice(secondDot + 1, thirdDot - secondDot - 1), CultureInfo.InvariantCulture, out var build))
				throw new ArgumentException("Invalid Assembly Name Format");
			if (!int.TryParse(versionSpan.Slice(thirdDot + 1), CultureInfo.InvariantCulture, out var revision))
				throw new ArgumentException("Invalid Assembly Name Format");

			return new Version(major, minor, build, revision);
		}
	}
}
