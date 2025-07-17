/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/

using System;
using System.IO;
using System.Text;
using System.Collections;
using System.Collections.Generic;

using Alphora.Dataphor;
using Cysharp.Text;
using Microsoft.Extensions.Primitives;
using System.Reflection;

namespace Alphora.Dataphor.DAE.Connection
{
	public enum SQLIsolationLevel { ReadUncommitted, ReadCommitted, RepeatableRead, Serializable }
	public enum SQLCursorType { Static, Dynamic }
	public enum SQLCursorLocation { Automatic, Client, Server }
	public enum SQLConnectionState { Closed, Idle, Executing, Reading }
	public enum SQLCommandType { Statement, Table }
	public enum SQLLockType { ReadOnly, Optimistic, Pessimistic }

	[Flags]
	public enum SQLCommandBehavior { Default = 0, SchemaOnly = 1, KeyInfo = 2 }
	
	public enum SQLDirection { In, Out, InOut, Result }
	
	public static class SQLUtility
	{
		/// <summary>Returns the set of batches in the given script, delimited by the given terminator.</summary>
		public static List<StringSegment> ProcessBatches(string script, string terminator)
		{
			List<StringSegment> batches = new List<StringSegment>();

			var slice = script.AsSpan();
			var offset = 0;
			var batchStart = 0;
			while (offset < slice.Length)
			{
				var rest = slice.Slice(offset);
				int lineEnd, cursor;

				lineEnd = cursor = rest.IndexOf('\n');

				var line = rest.Slice(0, lineEnd);

				if (line.StartsWith(terminator, StringComparison.OrdinalIgnoreCase))
				{
					batches.Add(new StringSegment(script, batchStart, offset - batchStart));
					batchStart = offset + cursor + 1;
				}

				offset += cursor + 1;
			}

			if (batchStart < slice.Length)
				batches.Add(new StringSegment(script, batchStart, slice.Length - batchStart));

			return batches;
		}

		public static SQLIsolationLevel IsolationLevelToSQLIsolationLevel(IsolationLevel isolationLevel)
		{
			switch (isolationLevel)
			{
				case IsolationLevel.Isolated : return SQLIsolationLevel.Serializable;
				case IsolationLevel.CursorStability : return SQLIsolationLevel.ReadCommitted;
				default : return SQLIsolationLevel.ReadUncommitted;
			}
		}
	}
}
