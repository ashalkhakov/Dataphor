/*
    Dataphor
    © Copyright 2000-2010 Alphora
    This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/

using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Threading;

using NUnit.Framework;

using Alphora.Dataphor;
using Cysharp.Text;

namespace Alphora.Dataphor.Common.Tests
{
	[TestFixture]
	public class FixedSizeCacheTest
	{
		[SetUp]
		public void TestSetUp()
		{
			FTestEntry = 0;
		}

		[Test]
		public void Add()
		{
			int LCacheSize = 5;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);
			for (int i = 1; i <= FTestCache.Size; i++)
			{
				FTestCache.Add(GetKey(i), GetValue(i));
				Assert.That(i == FTestCache.Count);
				Assert.That(FTestCache[GetKey(i)] == GetValue(i));
				Assert.That(FTestCache.ContainsKey(GetKey(i)));

				Assert.That(ValidateCutoff());
			}
			Assert.That(5 == FTestCache.Count);

			FTestCache.Add(GetKey(FTestCache.Size + 1), GetValue(FTestCache.Size + 1));
			Assert.That(LCacheSize == FTestCache.Count);
			Assert.That(ValidateCutoff());
			Assert.That(ValidateList());
		}

		[Test]
		public void ClearAndCount()
		{
			int LCacheSize = 5;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);
			for (int i = 1; i <= FTestCache.Size; i++)
			{
				FTestCache.Add(GetKey(i), GetValue(i));
				Assert.That(i == FTestCache.Count);
			}
			Assert.That(LCacheSize == FTestCache.Count);

			FTestCache.Clear();
			Assert.That(0 == FTestCache.Count);
			Assert.That(ValidateList());
		}

		[Test]
		public void ContainsKey()
		{
			int LCacheSize = 5;
			int LTestCacheItem = 3;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);

			Assert.That(!FTestCache.ContainsKey(GetKey(LTestCacheItem)));

			for (int i = 1; i <= FTestCache.Size; i++)
				FTestCache.Add(GetKey(i), GetValue(i));

			Assert.That(FTestCache.ContainsKey(GetKey(LTestCacheItem)));

			FTestCache.Clear();
			Assert.That(!FTestCache.ContainsKey(GetKey(LTestCacheItem)));
			Assert.That(ValidateList());
		}

		[Test]
		public void Reference()
		{
			string LReference = null;
			int LCacheSize = 2;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);
			for (int i = 1; i <= FTestCache.Size; i++)
			{
				LReference = FTestCache.Reference(GetKey(i), GetValue(i));
				Assert.That(i == FTestCache.Count);
				Assert.That(FTestCache.ContainsKey(GetKey(i)));
				Assert.That(FTestCache[GetKey(i)] == GetValue(i));
				Assert.That(LReference == null);
			}
			Assert.That(LCacheSize == FTestCache.Count);

			LReference = FTestCache.Reference(GetKey(1), GetValue(1));

			Assert.That(LReference == null);

			LReference = null;
			LCacheSize = 5;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);
			for (int i = 1; i <= FTestCache.Size; i++)
			{
				LReference = FTestCache.Reference(GetKey(i), GetValue(i));
				Assert.That(i == FTestCache.Count);
				Assert.That(FTestCache.ContainsKey(GetKey(i)));
				Assert.That(FTestCache[GetKey(i)] == GetValue(i));
				Assert.That(LReference == null);
			}
			Assert.That(LCacheSize == FTestCache.Count);

			LReference = FTestCache.Reference(GetKey(FTestCache.Size + 1), GetValue(FTestCache.Size + 1));
			Assert.That(LCacheSize == FTestCache.Count);
			Assert.That(LReference != null);
			Assert.That(ValidateList());
		}

		[Test]
		public void Remove()
		{
			int LCacheSize = 5;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);
			for (int i = 1; i <= FTestCache.Size; i++)
				FTestCache.Add(GetKey(i), GetValue(i));

			int LTestKey = 3;
			FTestCache.Remove(GetKey(LTestKey));
			Assert.That(!FTestCache.ContainsKey(GetValue(LTestKey)));
			Assert.That(LCacheSize - 1 == FTestCache.Count);

			LTestKey = 1;
			FTestCache.Remove(GetKey(LTestKey));
			Assert.That(!FTestCache.ContainsKey(GetValue(LTestKey)));
			Assert.That(LCacheSize - 2 == FTestCache.Count);

			LTestKey = 5;
			FTestCache.Remove(GetKey(LTestKey));
			Assert.That(!FTestCache.ContainsKey(GetValue(LTestKey)));
			Assert.That(LCacheSize - 3 == FTestCache.Count);
			Assert.That(ValidateList());
		}

		[Test]
		public void Size()
		{
			FTestCache = new FixedSizeCache<string, string>(5);
			Assert.That(5 == FTestCache.Size);
			Assert.That(ValidateList());
		}

		[Test]
		public void IIEnumerable()
		{
			int LCacheSize = 5;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);
			for (int i = 1; i <= FTestCache.Size; i++)
				FTestCache.Add(GetKey(i), GetValue(i));

			int LValueIndex = 0;
			foreach (string LValue in (IEnumerable<string>)FTestCache)
			{
				LValueIndex++;
				Assert.That(GetValue(LValueIndex) == LValue);
			}

			Assert.That(FTestCache.Size == LValueIndex);

			LValueIndex = 0;
			foreach (FixedSizeCache<string, string>.Entry LEntry in (IEnumerable)FTestCache)
			{
				LValueIndex++;
				Assert.That(GetValue(LValueIndex) == LEntry.Value);
			}

			Assert.That(FTestCache.Size == LValueIndex);
		}

		[Test]
		public void IIndexor()
		{
			int LCacheSize = 5;
			FTestCache = new FixedSizeCache<string, string>(LCacheSize);

			Assert.That(FTestCache[GetKey(0)] == null);

			for (int i = 1; i <= FTestCache.Size; i++)
				FTestCache.Add(GetKey(i), GetValue(i));

			for (int j = 1; j <= FTestCache.Size; j++)
				Assert.That(GetValue(j) == FTestCache[GetKey(j)]);

			Assert.That(FTestCache[GetKey(FTestCache.Size + 1)] == null);
		}

		[Test]
		public void InternalAdd()
		{
			try
			{
				ReflectionPermission LReflectionPermission = new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess | ReflectionPermissionFlag.AllFlags);
				LReflectionPermission.Assert();

				int LPreCutoffCount;
				FixedSizeCache<string, string>.Entry LHead;
				FixedSizeCache<string, string>.Entry LCutoff;
				FixedSizeCache<string, string>.Entry LTail;

				FTestCache = new FixedSizeCache<string, string>(7);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				Assert.That(0 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());
				Assert.That(LHead == null);
				Assert.That(LCutoff == null);
				Assert.That(LTail == null);

				IncrementTestEntry();

				string LKey = GetKey(1);
				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				FixedSizeCache<string, string>.Entry LEntry1 = LHead;

				Assert.That(1 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LKey == LHead.Key);
				Assert.That(LKey == LCutoff.Key);
				Assert.That(LKey == LTail.Key);

				Assert.That(GetPrior(LHead) == null);
				Assert.That(GetNext(LHead) == null);

				Assert.That(!GetPreCutoff(LHead));

				IncrementTestEntry();

				LKey = GetKey(2);
				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				FixedSizeCache<string, string>.Entry LEntry2 = GetEntry(2);

				Assert.That(2 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead == LEntry2);
				Assert.That(LCutoff == LEntry2);
				Assert.That(GetNext(LEntry2) == null);
				Assert.That(LEntry1 == GetPrior(LEntry2));
				Assert.That(!GetPreCutoff(LEntry2));

				Assert.That(LTail == LEntry1);
				Assert.That(LEntry2 == GetNext(LEntry1));
				Assert.That(GetPrior(LEntry1) == null);
				Assert.That(!GetPreCutoff(LEntry1));

				IncrementTestEntry();

				LKey = GetKey(3);
				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				FixedSizeCache<string, string>.Entry LEntry3 = GetEntry(3);

				Assert.That(3 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead == LEntry3);
				Assert.That(LCutoff == LEntry3);
				Assert.That(GetNext(LEntry3) == null);
				Assert.That(LEntry2 == GetPrior(LEntry3));
				Assert.That(!GetPreCutoff(LEntry3));

				Assert.That(LEntry3 == GetNext(LEntry2));
				Assert.That(LEntry1 == GetPrior(LEntry2));
				Assert.That(!GetPreCutoff(LEntry2));

				Assert.That(LTail == LEntry1);
				Assert.That(LEntry2 == GetNext(LEntry1));
				Assert.That(GetPrior(LEntry1) == null);
				Assert.That(!GetPreCutoff(LEntry1));

				IncrementTestEntry();

				LKey = GetKey(4);
				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				FixedSizeCache<string, string>.Entry LEntry4 = GetEntry(4);

				Assert.That(4 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead == LEntry4);
				Assert.That(GetNext(LEntry4) == null);
				Assert.That(LEntry3 == GetPrior(LEntry4));
				Assert.That(GetPreCutoff(LEntry4));

				Assert.That(LCutoff == LEntry3);
				Assert.That(LEntry4 == GetNext(LEntry3));
				Assert.That(LEntry2 == GetPrior(LEntry3));
				Assert.That(!GetPreCutoff(LEntry3));

				Assert.That(LEntry3 == GetNext(LEntry2));
				Assert.That(LEntry1 == GetPrior(LEntry2));
				Assert.That(!GetPreCutoff(LEntry2));

				Assert.That(LTail == LEntry1);
				Assert.That(LEntry2 == GetNext(LEntry1));
				Assert.That(GetPrior(LEntry1) == null);
				Assert.That(!GetPreCutoff(LEntry1));

				IncrementTestEntry();

				LKey = GetKey(5);
				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				FixedSizeCache<string, string>.Entry LEntry5 = GetEntry(5);

				Assert.That(5 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead == LEntry4);
				Assert.That(GetNext(LEntry4) == null);
				Assert.That(LEntry5 == GetPrior(LEntry4));
				Assert.That(GetPreCutoff(LEntry4));

				Assert.That(LCutoff == LEntry5);
				Assert.That(LEntry4 == GetNext(LEntry5));
				Assert.That(LEntry3 == GetPrior(LEntry5));
				Assert.That(!GetPreCutoff(LEntry5));

				Assert.That(LEntry5 == GetNext(LEntry3));
				Assert.That(LEntry2 == GetPrior(LEntry3));
				Assert.That(!GetPreCutoff(LEntry3));

				Assert.That(LEntry3 == GetNext(LEntry2));
				Assert.That(LEntry1 == GetPrior(LEntry2));
				Assert.That(!GetPreCutoff(LEntry2));

				Assert.That(LTail == LEntry1);
				Assert.That(LEntry2 == GetNext(LEntry1));
				Assert.That(GetPrior(LEntry1) == null);
				Assert.That(!GetPreCutoff(LEntry1));

				IncrementTestEntry();

				LKey = GetKey(6);
				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				FixedSizeCache<string, string>.Entry LEntry6 = GetEntry(6);

				Assert.That(6 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead == LEntry4);
				Assert.That(GetNext(LEntry4) == null);
				Assert.That(LEntry6 == GetPrior(LEntry4));
				Assert.That(GetPreCutoff(LEntry4));

				Assert.That(LCutoff == LEntry6);
				Assert.That(LEntry4 == GetNext(LEntry6));
				Assert.That(LEntry5 == GetPrior(LEntry6));
				Assert.That(!GetPreCutoff(LEntry6));

				Assert.That(LEntry6 == GetNext(LEntry5));
				Assert.That(LEntry3 == GetPrior(LEntry5));
				Assert.That(!GetPreCutoff(LEntry5));

				Assert.That(LEntry5 == GetNext(LEntry3));
				Assert.That(LEntry2 == GetPrior(LEntry3));
				Assert.That(!GetPreCutoff(LEntry3));

				Assert.That(LEntry3 == GetNext(LEntry2));
				Assert.That(LEntry1 == GetPrior(LEntry2));
				Assert.That(!GetPreCutoff(LEntry2));

				IncrementTestEntry();

				LKey = GetKey(7);
				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();
				FixedSizeCache<string, string>.Entry LEntry7 = GetEntry(7);

				Assert.That(7 == FTestCache.Count);
				Assert.That(2 == PreCutoffCount());

				Assert.That(LHead == LEntry4);
				Assert.That(GetNext(LEntry4) == null);
				Assert.That(LEntry7 == GetPrior(LEntry4));
				Assert.That(GetPreCutoff(LEntry4));

				Assert.That(LEntry4 == GetNext(LEntry7));
				Assert.That(LEntry6 == GetPrior(LEntry7));
				Assert.That(GetPreCutoff(LEntry7));

				Assert.That(LCutoff == LEntry6);
				Assert.That(LEntry7 == GetNext(LEntry6));
				Assert.That(LEntry5 == GetPrior(LEntry6));
				Assert.That(!GetPreCutoff(LEntry6));

				Assert.That(LEntry6 == GetNext(LEntry5));
				Assert.That(LEntry3 == GetPrior(LEntry5));
				Assert.That(!GetPreCutoff(LEntry5));

				Assert.That(LEntry5 == GetNext(LEntry3));
				Assert.That(LEntry2 == GetPrior(LEntry3));
				Assert.That(!GetPreCutoff(LEntry3));

				Assert.That(LEntry3 == GetNext(LEntry2));
				Assert.That(LEntry1 == GetPrior(LEntry2));
				Assert.That(!GetPreCutoff(LEntry2));
				Assert.That(LTail == LEntry1);
				Assert.That(LEntry2 == GetNext(LEntry1));
				Assert.That(GetPrior(LEntry1) == null);
				Assert.That(!GetPreCutoff(LEntry1));

				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(25);

				//disregarding CorrelatedReferencePeriod
				while (TestEntry < FTestCache.Size)
				{
					IncrementTestEntry();
					LPreCutoffCount = (int)(TestEntry * FixedSizeCache<string, string>.DefaultCutoff);
					Assert.That(LPreCutoffCount == PreCutoffCount());

					LHead = GetHead();
					LCutoff = GetCutoff();
					LTail = GetTail();

					if (LPreCutoffCount == 0)
					{
						if (TestEntry == 1)
						{
							Assert.That(CompareEntry(TestEntry, LHead));
							Assert.That(CompareEntry(TestEntry, LCutoff));
							Assert.That(CompareEntry(TestEntry, LTail));
							Assert.That(!GetPreCutoff(TestEntry));
						}
						else
						{
							Assert.That(CompareEntry(TestEntry, LHead));
							Assert.That(CompareEntry(TestEntry, LCutoff));
							Assert.That(!CompareEntry(TestEntry, LTail));
							Assert.That(!GetPreCutoff(TestEntry));
						}
					}
					else if (((TestEntry - 1) % 3) == 0)
					{
						if (LPreCutoffCount == 1)
							Assert.That(CompareEntry(TestEntry, LHead));
						else
							Assert.That(!CompareEntry(TestEntry, LHead));
						Assert.That(!CompareEntry(TestEntry, LCutoff));
						Assert.That(!CompareEntry(TestEntry, LTail));
						Assert.That(GetPreCutoff(TestEntry));
					}
					else
					{
						Assert.That(!CompareEntry(TestEntry, LHead));
						Assert.That(CompareEntry(TestEntry, LCutoff));
						Assert.That(!CompareEntry(TestEntry, LTail));
						Assert.That(!GetPreCutoff(TestEntry));
					}
				}

				Assert.That(ValidateList());
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		[Test]
		public void InternalReference()
		{
			try
			{
				ReflectionPermission LReflectionPermission = new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess | ReflectionPermissionFlag.AllFlags);
				LReflectionPermission.Assert();

				// Entries don't get promoted until Correlated Period is exceeded and when they do they are promoted to Head
				FTestCache = new FixedSizeCache<string, string>(25);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();
				FixedSizeCache<string, string>.Entry LEntry = GetPrior(GetHead());
				Assert.That(GetHead() != LEntry);
				int LLocation = GetLocation(LEntry);
				for (int i = (FTestCache.Size - GetLastAccess(LEntry)); i < FixedSizeCache<string, string>.DefaultCorrelatedReferencePeriod; i++)
				{
					FTestCache.Reference(LEntry.Key, LEntry.Value);
					Assert.That(LLocation == GetLocation(LEntry));
				}

				FTestCache.Reference(LEntry.Key, LEntry.Value);
				Assert.That(LLocation != GetLocation(LEntry));
				Assert.That(GetHead() == LEntry);
				Assert.That(ValidateList());

				// Entries PreCutoff get demoted to not PreCutoff 
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(25);
				while (TestEntry < FTestCache.Size)
				{
					IncrementTestEntry();
					Assert.That(ValidateCutoff());
				}

				LEntry = GetHead();
				FixedSizeCache<string, string>.Entry LReferenced;
				FixedSizeCache<string, string>.Entry LTail;

				Assert.That(GetPreCutoff(LEntry));
				int LPreCutoffCount = PreCutoffCount();
				int LMoveCount = 0;
				while (LMoveCount < LPreCutoffCount)
				{
					LTail = GetTail();
					if (LEntry == LTail)
						LReferenced = LTail.GetType().GetField(CNextName, CFieldFlags).GetValue(LTail) as FixedSizeCache<string, string>.Entry;
					else
						LReferenced = LTail;
					Assert.That(ValidateCutoff());
					Assert.That(!GetPreCutoff(LReferenced));
					FTestCache.Reference(LReferenced.Key, LReferenced.Value);
					if (GetPreCutoff(LReferenced))
						LMoveCount++;
				}
				Assert.That(!GetPreCutoff(LEntry));
				Assert.That(ValidateList());
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		[Test]
		public void InternalRemove()
		{
			try
			{

				//add four remove middle
				//add four remove tail

				ReflectionPermission LReflectionPermission = new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess | ReflectionPermissionFlag.AllFlags);
				LReflectionPermission.Assert();

				FixedSizeCache<string, string>.Entry LHead;
				FixedSizeCache<string, string>.Entry LCutoff;
				FixedSizeCache<string, string>.Entry LTail;

				//add one remove one
				FTestCache = new FixedSizeCache<string, string>(2);
				IncrementTestEntry();

				FTestCache.Remove(GetKey(1));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(0 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead == null);
				Assert.That(LCutoff == null);
				Assert.That(LTail == null);

				//add two remove head								   
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(2);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				string LKey = GetKey(2);

				FTestCache.Remove(LKey);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(1 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(1));
				Assert.That(LCutoff.Key == GetKey(1));
				Assert.That(LTail.Key == GetKey(1));

				Assert.That(GetNext(LHead) == null);
				Assert.That(GetPrior(LHead) == null);
				Assert.That(!GetPreCutoff(LHead));

				//add two remove tail
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(2);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				LKey = GetKey(1);

				FTestCache.Remove(LKey);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(1 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(2));
				Assert.That(LCutoff.Key == GetKey(2));
				Assert.That(LTail.Key == GetKey(2));

				//add three remove head, head
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(3);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				LKey = GetKey(3);

				FTestCache.Remove(LKey);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(2 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(2));
				Assert.That(LCutoff.Key == GetKey(2));
				Assert.That(GetNext(LHead) == null);
				Assert.That(LTail == GetPrior(LHead));
				Assert.That(!GetPreCutoff(LHead));

				Assert.That(LTail.Key == GetKey(1));
				Assert.That(LHead == GetNext(LTail));
				Assert.That(GetPrior(LTail) == null);
				Assert.That(!GetPreCutoff(LTail));

				FTestCache.Remove(GetKey(2));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(1 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(1));
				Assert.That(LCutoff.Key == GetKey(1));
				Assert.That(LTail.Key == GetKey(1));

				//add three remove head, tail
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(3);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				LKey = GetKey(3);

				FTestCache.Remove(LKey);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(2 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(2));
				Assert.That(LCutoff.Key == GetKey(2));
				Assert.That(LTail.Key == GetKey(1));

				FTestCache.Remove(GetKey(1));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(1 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(2));
				Assert.That(LCutoff.Key == GetKey(2));
				Assert.That(LTail.Key == GetKey(2));

				//add three remove tail, middle
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(3);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				LKey = GetKey(1);

				FTestCache.Remove(LKey);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(2 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(3));
				Assert.That(LCutoff.Key == GetKey(3));
				Assert.That(GetNext(LHead) == null);
				Assert.That(LTail == GetPrior(LHead));
				Assert.That(!GetPreCutoff(LHead));

				Assert.That(LTail.Key == GetKey(2));
				Assert.That(LHead == GetNext(LTail));
				Assert.That(GetPrior(LTail) == null);
				Assert.That(!GetPreCutoff(LTail));

				FTestCache.Remove(GetKey(2));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(1 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(3));
				Assert.That(LCutoff.Key == GetKey(3));
				Assert.That(LTail.Key == GetKey(3));

				//add three remove tail, head
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(3);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				LKey = GetKey(1);

				FTestCache.Remove(LKey);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(2 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(3));
				Assert.That(LCutoff.Key == GetKey(3));
				Assert.That(LTail.Key == GetKey(2));

				FTestCache.Remove(GetKey(3));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(1 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(2));
				Assert.That(LCutoff.Key == GetKey(2));
				Assert.That(LTail.Key == GetKey(2));

				//add four remove head
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(4);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetHead().Key);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(3 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());


				Assert.That(LHead.Key == GetKey(3));
				Assert.That(LCutoff.Key == GetKey(3));
				Assert.That(GetNext(LHead) == null);
				//Assert.That(LTail, GetPrior(LHead));
				//Assert.False(GetPreCutoff(LHead));

				//Assert.That(LTail.Key, GetKey(2));
				//Assert.That(LHead, GetNext(LTail));
				//Assert.IsNull(GetPrior(LTail));
				//Assert.False(GetPreCutoff(LTail));


				//add four remove tail
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(4);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetTail().Key);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(3 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(4));
				Assert.That(LCutoff.Key == GetKey(4));
				Assert.That(LTail.Key == GetKey(2));

				//add four remove cutoff
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(4);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetCutoff().Key);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(3 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(4));
				Assert.That(LCutoff.Key == GetKey(4));
				Assert.That(LTail.Key == GetKey(1));

				//add four remove middle
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(4);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetKey(2));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(3 == FTestCache.Count);
				Assert.That(0 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(4));
				Assert.That(LCutoff.Key == GetKey(4));
				Assert.That(LTail.Key == GetKey(1));

				//add five remove head
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(5);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetHead().Key);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(4 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(5));
				Assert.That(LCutoff.Key == GetKey(3));
				Assert.That(LTail.Key == GetKey(1));

				//add five remove tail
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(5);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetTail().Key);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(4 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(4));
				Assert.That(LCutoff.Key == GetKey(5));
				Assert.That(LTail.Key == GetKey(2));

				//add five remove cutoff
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(5);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetCutoff().Key);

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(4 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(4));
				Assert.That(LCutoff.Key == GetKey(3));
				Assert.That(LTail.Key == GetKey(1));

				//add five remove middle, next to cutoff
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(5);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetKey(3));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(4 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(4));
				Assert.That(LCutoff.Key == GetKey(5));
				Assert.That(LTail.Key == GetKey(1));

				//add five remove middle, next to tail
				TestSetUp();
				FTestCache = new FixedSizeCache<string, string>(5);
				while (TestEntry < FTestCache.Size)
					IncrementTestEntry();

				FTestCache.Remove(GetKey(3));

				LHead = GetHead();
				LCutoff = GetCutoff();
				LTail = GetTail();

				Assert.That(4 == FTestCache.Count);
				Assert.That(1 == PreCutoffCount());

				Assert.That(LHead.Key == GetKey(4));
				Assert.That(LCutoff.Key == GetKey(5));
				Assert.That(LTail.Key == GetKey(1));

				//FTestCache = new FixedSizeCache<string, string>(2);
				//while (TestEntry < FTestCache.Size)
				//    IncrementTestEntry();


				//FTestCache = new FixedSizeCache<string, string>(25);
				//while (TestEntry < FTestCache.Size)		 				 
				//    IncrementTestEntry();

				//FTestCache.Remove(GetHead().Key);
				//Assert.That(ValidateList());

				//FTestCache.Remove(GetCutoff().Key);
				//Assert.That(ValidateList());

				//FTestCache.Remove(GetTail().Key);
				//Assert.That(ValidateList());	 

				//while (FTestCache.Count > 0)
				//{
				//    FTestCache.Remove(GetCutoff().Key);
				//    Assert.That(ValidateList());
				//}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		[Test]
		public void RandomAccess()
		{
			try
			{
				ReflectionPermission LReflectionPermission = new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess | ReflectionPermissionFlag.AllFlags);
				LReflectionPermission.Assert();

				new RandomFixedSizeCacheAccess(new FixedSizeCache<string, string>(50), 50, 100000, 100).Run();
				Assert.That(ValidateList());
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		//[Test]
		//public void ConcurrentAccess()
		//{
		//    try
		//    {
		//        ReflectionPermission LReflectionPermission = new ReflectionPermission(ReflectionPermissionFlag.RestrictedMemberAccess | ReflectionPermissionFlag.AllFlags);
		//        LReflectionPermission.Assert();

		//        FTestCache = new FixedSizeCache<string, string>(50);
		//        RandomFixedSizeCacheAccess LRandomFixedSizeCacheAccess;
		//        Thread LThread;
		//        Thread[] LThreads = new Thread[5];
		//        TimeSpan LWaitTime = new TimeSpan(0, 0, 30);
		//        for (int i = 0; i < 5; i++)
		//        {
		//            LRandomFixedSizeCacheAccess = new RandomFixedSizeCacheAccess(FTestCache, 50, 100000, 100);
		//            LThread = new Thread(new ThreadStart(LRandomFixedSizeCacheAccess.Run));
		//            LThreads[i] = LThread;
		//            LThread.Start();
		//        }
		//        LThreads[4].Join(LWaitTime);
		//        bool LDeadlock = false;
		//        foreach (Thread LRunningThread in LThreads)
		//        {
		//            if (LRunningThread.ThreadState != ThreadState.Stopped)
		//            {
		//                LDeadlock = true;
		//                LRunningThread.Abort();
		//            }
		//            if (LDeadlock)
		//                throw new Exception("Deadlock");
		//        }
		//    }
		//    finally
		//    {
		//        CodeAccessPermission.RevertAssert();
		//    }

		//}

		#region Helpers

		private FixedSizeCache<string, string> FTestCache;

		private bool ValidateCutoff()
		{
			FixedSizeCache<string, string>.Entry LEntry = GetHead();
			for (int i = 0; i < PreCutoffCount(); i++)
				LEntry = GetPrior(LEntry);

			return GetCutoff() == LEntry;
		}

		private int FTestEntry = 0;
		private void IncrementTestEntry()
		{
			FTestEntry++;
			FTestCache.Add(GetKey(FTestEntry), GetValue(FTestEntry));
		}
		private int TestEntry
		{ get { return FTestEntry; } }

		private static string FromTemplate(string AValue, string ATemplate)
		{
			return ZString.Format(ATemplate, AValue);
		}

		private const string CKeyTemplate = "Key{0}";
		public static string GetKey(string AKey)
		{
			return FromTemplate(AKey, CKeyTemplate);
		}

		public static string GetKey(int AKey)
		{
			return GetKey(AKey.ToString());
		}

		private const string CValueTemplate = "Value{0}";
		public static string GetValue(string AValue)
		{
			return FromTemplate(AValue, CValueTemplate);
		}

		public static string GetValue(int AValue)
		{
			return GetValue(AValue.ToString());
		}

		private bool CompareEntry(int ANumber, FixedSizeCache<string, string>.Entry AEntry)
		{
			if (AEntry == null || GetKey(ANumber) != AEntry.Key || GetValue(ANumber) != AEntry.Value)
				return false;
			return true;
		}

		const BindingFlags CFieldFlags = BindingFlags.Instance | BindingFlags.NonPublic;
		const string CHeadName = "_lRUHead";
		private Type FFixedSizeCacheType;
		private FixedSizeCache<string, string>.Entry GetHead()
		{
			if (FFixedSizeCacheType == null)
				FFixedSizeCacheType = FTestCache.GetType();

			return FFixedSizeCacheType.GetField(CHeadName, CFieldFlags).GetValue(FTestCache) as FixedSizeCache<string, string>.Entry;
		}

		const string CCutoffName = "_lRUCutoff";
		private FixedSizeCache<string, string>.Entry GetCutoff()
		{
			if (FFixedSizeCacheType == null)
				FFixedSizeCacheType = FTestCache.GetType();

			return FFixedSizeCacheType.GetField(CCutoffName, CFieldFlags).GetValue(FTestCache) as FixedSizeCache<string, string>.Entry;
		}

		const string CTailName = "_lRUTail";
		private FixedSizeCache<string, string>.Entry GetTail()
		{
			if (FFixedSizeCacheType == null)
				FFixedSizeCacheType = FTestCache.GetType();

			return FFixedSizeCacheType.GetField(CTailName, CFieldFlags).GetValue(FTestCache) as FixedSizeCache<string, string>.Entry;
		}

		const string CPriorName = "_prior";
		private FixedSizeCache<string, string>.Entry GetEntry(int AKey)
		{
			FixedSizeCache<string, string>.Entry LEntry = GetHead();
			FixedSizeCache<string, string>.Entry LPrior = LEntry.GetType().GetField(CPriorName, CFieldFlags).GetValue(LEntry) as FixedSizeCache<string, string>.Entry;
			while (LEntry.Key != GetKey(AKey) && LPrior != null)
			{
				LEntry = LPrior;
				LPrior = LEntry.GetType().GetField(CPriorName, CFieldFlags).GetValue(LEntry) as FixedSizeCache<string, string>.Entry;
			}
			return LEntry;
		}

		private FixedSizeCache<string, string>.Entry GetPrior(FixedSizeCache<string, string>.Entry AEntry)
		{
			return AEntry.GetType().GetField(CPriorName, CFieldFlags).GetValue(AEntry) as FixedSizeCache<string, string>.Entry;
		}

		const string CFNextName = "_next";
		private FixedSizeCache<string, string>.Entry GetNext(FixedSizeCache<string, string>.Entry AEntry)
		{
			return AEntry.GetType().GetField(CFNextName, CFieldFlags).GetValue(AEntry) as FixedSizeCache<string, string>.Entry;
		}

		const string CPreCutoffName = "_preCutoff";
		private bool GetPreCutoff(FixedSizeCache<string, string>.Entry AEntry)
		{
			return (bool)AEntry.GetType().GetField(CPreCutoffName, CFieldFlags).GetValue(AEntry);
		}
		private bool GetPreCutoff(int AKey)
		{
			return GetPreCutoff(GetEntry(AKey));

		}

		const string CLastAccessName = "_lastAccess";
		private int GetLastAccess(FixedSizeCache<string, string>.Entry AEntry)
		{
			return (int)AEntry.GetType().GetField(CLastAccessName, CFieldFlags).GetValue(AEntry);
		}

		const string CPreCutoffCountName = "_lRUPreCutoffCount";
		private int PreCutoffCount()
		{
			if (FFixedSizeCacheType == null)
				FFixedSizeCacheType = FTestCache.GetType();

			return (int)FFixedSizeCacheType.GetField(CPreCutoffCountName, CFieldFlags).GetValue(FTestCache);
		}

		const string CNextName = "_next";
		private bool ValidateList()
		{
			FixedSizeCache<string, string>.Entry LEntry = GetHead();
			FixedSizeCache<string, string>.Entry LPrior = LEntry == null ? null : LEntry.GetType().GetField(CPriorName, CFieldFlags).GetValue(LEntry) as FixedSizeCache<string, string>.Entry;
			FixedSizeCache<string, string>.Entry LNext = LEntry == null ? null : LEntry.GetType().GetField(CNextName, CFieldFlags).GetValue(LEntry) as FixedSizeCache<string, string>.Entry;

			if (LNext != null)
				return false;

			for (int i = 1; i < FTestCache.Count; i++)
			{
				if (LPrior == null)
					return false;
				Assert.That(LEntry.Key.Replace("Key", "Value") == LEntry.Value);
				Assert.That(FTestCache[LEntry.Key] == LEntry.Value);
				Assert.That(LEntry.Key.Replace("Key", "Value") == FTestCache[LEntry.Key]);

				LNext = LEntry;
				LEntry = LPrior;
				if (LEntry.GetType().GetField(CNextName, CFieldFlags).GetValue(LEntry) != LNext)
					return false;

				LPrior = LEntry.GetType().GetField(CPriorName, CFieldFlags).GetValue(LEntry) as FixedSizeCache<string, string>.Entry;
			}

			if (LPrior != null)
				return false;

			LNext = LEntry;
			LEntry = LPrior;
			if (LEntry != null && LEntry.GetType().GetField(CNextName, CFieldFlags).GetValue(LEntry) != LNext)
				return false;

			return true;
		}

		private int GetLocation(FixedSizeCache<string, string>.Entry AEntry)
		{
			FixedSizeCache<string, string>.Entry LEntry = GetHead();
			FixedSizeCache<string, string>.Entry LPrior = LEntry.GetType().GetField(CPriorName, CFieldFlags).GetValue(LEntry) as FixedSizeCache<string, string>.Entry;
			int i;
			for (i = 0; i < FTestCache.Size; i++)
			{
				if (LEntry == AEntry)
					return i;

				LEntry = LPrior;
				LPrior = LEntry.GetType().GetField(CPriorName, CFieldFlags).GetValue(LEntry) as FixedSizeCache<string, string>.Entry;
			}

			if (LEntry == AEntry)
				return i;
			else
				throw new Exception("Entry not in list");
		}

		#endregion
	}

	public class RandomFixedSizeCacheAccess
	{
		public RandomFixedSizeCacheAccess(FixedSizeCache<string, string> AFixedSizeCache, int AIterations, int AAccessCount, int ASeed)
		{
			FFixedSizeCache = AFixedSizeCache;
			FIterations = AIterations;
			FAccessCount = AAccessCount;
			FSeed = ASeed;
		}

		FixedSizeCache<string, string> FFixedSizeCache;
		int FIterations;
		int FAccessCount;
		int FSeed;

		public void Run()
		{
			Random LRandom = new Random();
			for (int j = 0; j < FIterations; j++)
			{
				int LEntry;
				for (int i = 0; i < FAccessCount; i++)
				{
					LEntry = LRandom.Next(1, FSeed);
					switch (LRandom.Next(1, 10))
					{
						case 1:
						case 2:
						case 3:
							FFixedSizeCache.Add(FixedSizeCacheTest.GetKey(LEntry), FixedSizeCacheTest.GetValue(LEntry));
							break;
						case 4:
						case 5:
						case 6:
							FFixedSizeCache[FixedSizeCacheTest.GetKey(LEntry)] = FixedSizeCacheTest.GetValue(LRandom.Next(1, FSeed));
							break;
						case 8:
							FFixedSizeCache.Reference(FixedSizeCacheTest.GetKey(LEntry), FixedSizeCacheTest.GetValue(LEntry));
							break;
						default:
							FFixedSizeCache.Remove(FixedSizeCacheTest.GetKey(LEntry));
							break;
					}
				}
			}
		}
	}
}
