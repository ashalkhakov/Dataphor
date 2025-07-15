using System;
using Alphora.Dataphor.DAE.Language.D4;
using Cysharp.Text;

/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
namespace Alphora.Dataphor.DAE.Schema
{
	public static class ObjectName
	{
		/// <summary>Removes one level of qualification from the given identifier.</summary>
		public static string Dequalify(string name)
		{
			name = EnsureUnrooted(name);
			int index = name.IndexOf(Keywords.QualifierChar);
			if ((index > 0) && (index < name.Length - 1))
				return name.Substring(index + 1);
			else
				return name;
		}

		public static string EnsureRooted(string name)
		{
			return IsRooted(name) ? name : ZString.Concat(Keywords.QualifierChar, name);
		}

		public static string EnsureUnrooted(string name)
		{
			return IsRooted(name) ? name.Substring(1) : name;
		}

		public static int GetQualifierCount(string name)
		{
			return name.AsSpan().Count(Keywords.QualifierChar);
		}

		/// <summary> Returns true if the given identifier isn't qualified (not including the root).</summary>
		public static bool IsQualified(string name)
		{
			name = EnsureUnrooted(name);
			return name.IndexOf(Keywords.QualifierChar) >= 0;
		}

		public static bool IsRooted(string name)
		{
			return name.IndexOf(Keywords.QualifierChar) == 0;
		}

		/// <summary>Replaces all qualifiers in the given name with an underscore.</summary>
		public static string MangleQualifiers(string name)
		{
			return name.Replace(Keywords.QualifierChar, '_');
		}

		public static bool NamesEqual(string leftName, string rightName)
		{
			if (((leftName.Length > 0) && (leftName[0].Equals(Keywords.QualifierChar))) || ((rightName.Length > 0) && (rightName[0].Equals(Keywords.QualifierChar))))
				return
					MemoryExtensions.CompareTo
					(
						leftName.AsSpan().Slice(leftName.IndexOf(Keywords.QualifierChar) == 0 ? 1 : 0),
						rightName.AsSpan().Slice(rightName.IndexOf(Keywords.QualifierChar) == 0 ? 1 : 0),
						StringComparison.Ordinal
					) == 0;
			else
			{
				int leftIndex = leftName.Length - 1;
				int rightIndex = rightName.Length - 1;

				if (leftIndex >= rightIndex)
				{
					while (true)
					{
						if (rightIndex < 0)
						{
							if ((leftIndex < 0) || leftName[leftIndex].Equals('.'))
								return true;
							else
								return false;
						}

						if (!leftName[leftIndex].Equals(rightName[rightIndex]))
							return false;

						rightIndex--;
						leftIndex--;
					}
				}

				return false;
			}
		}

		/// <summary>Returns the qualifier of the given name.  If the name does not contain a qualifier, the empty string is returned.</summary>
		public static string Qualifier(string name)
		{
			name = EnsureUnrooted(name);
			int index = name.IndexOf(Keywords.QualifierChar);
			if (index >= 0)
				return name.Substring(0, index);
			else
				return String.Empty;
		}

		public static string Qualify(string name, string nameSpace)
		{
			if (IsRooted(name))
				return name.Substring(1);
			else if (nameSpace != String.Empty)
				return ZString.Concat(nameSpace, Keywords.QualifierChar, name);
			else
				return name;
		}

		/// <summary>Returns the given name with the given qualifier removed.  If the name does not begin with the given qualifier, the given name is returned unchanged.  If the name is equal to the given qualifier, the empty string is returned.</summary>
		public static string RemoveQualifier(string name, string qualifier)
		{
			int index = name.IndexOf(qualifier);
			if (index == 0)
				if (name.Length == qualifier.Length)
					return String.Empty;
				else
					return name.Substring(qualifier.Length + 1);
			else
				return name;
		}

		/// <summary>Returns the unqualified identifier.</summary>
		public static string Unqualify(string name)
		{
			int index = name.LastIndexOf(Keywords.QualifierChar);
			if ((index > 0) && (index < name.Length - 1))
				return name.Substring(index + 1);
			else
				return name;
		}
	}
}
