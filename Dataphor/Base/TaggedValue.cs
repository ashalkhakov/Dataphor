using System;
using System.Runtime.InteropServices;
using Cysharp.Text;

namespace Alphora.Dataphor
{
	public struct TaggedValue : ISpanFormattable, IEquatable<TaggedValue>
	{
		public TagKind Tag { get; private set; }
		private object _strObj;
		private Union _union;

		public bool IsNull
		{
			get { return Tag == TagKind.Empty; }
		}

		public enum TagKind
		{
			Empty = 0,
			Object = 1,
			//DBNull = 2,
			Boolean = 3,
			Char = 4,
			SByte = 5,
			Byte = 6,
			Int16 = 7,
			UInt16 = 8,
			Int32 = 9,
			UInt32 = 10,
			Int64 = 11,
			UInt64 = 12,
			Single = 13,
			Double = 14,
			Decimal = 15,
			DateTime = 16,
			String = 18,
			Guid = 19,
			TimeSpan = 20
		}

		public TaggedValue(object value)
		{
			if (value is bool v)
				this = new TaggedValue(v);
			else if (value is byte b)
				this = new TaggedValue(b);
			else if (value is char c)
				this = new TaggedValue(c);
			else if (value is DateTime dt)
				this = new TaggedValue(dt);
			else if (value is decimal dec)
				this = new TaggedValue(dec);
			else if (value is double dbl)
				this = new TaggedValue(dbl);
			else if (value is short s)
				this = new TaggedValue(s);
			else if (value is int i)
				this = new TaggedValue(i);
			else if (value is long l)
				this = new TaggedValue(l);
			else if (value is sbyte sb)
				this = new TaggedValue(sb);
			else if (value is float f)
				this = new TaggedValue(f);
			else if (value is ushort us)
				this = new TaggedValue(us);
			else if (value is uint ui)
				this = new TaggedValue(ui);
			else if (value is ulong ul)
				this = new TaggedValue(ul);
			else if (value is string str)
				this = new TaggedValue(str);
			else if (value is Guid g)
				this = new TaggedValue(g);
			else if (value is TimeSpan ts)
				this = new TaggedValue(ts);
			else
			{
				if (value is TaggedValue)
					throw new NotSupportedException();

				_strObj = value;
				Tag = value == null ? TagKind.Empty : TagKind.Object;
			}
		}

		public static TaggedValue From<T>(T value)
		{
			if (value is bool v)
				return new TaggedValue(v);
			else if (value is byte b)
				return new TaggedValue(b);
			else if (value is char c)
				return new TaggedValue(c);
			else if (value is DateTime dt)
				return new TaggedValue(dt);
			else if (value is decimal dec)
				return new TaggedValue(dec);
			else if (value is double dbl)
				return new TaggedValue(dbl);
			else if (value is short s)
				return new TaggedValue(s);
			else if (value is int i)
				return new TaggedValue(i);
			else if (value is long l)
				return new TaggedValue(l);
			else if (value is sbyte sb)
				return new TaggedValue(sb);
			else if (value is float f)
				return new TaggedValue(f);
			else if (value is ushort us)
				return new TaggedValue(us);
			else if (value is uint ui)
				return new TaggedValue(ui);
			else if (value is ulong ul)
				return new TaggedValue(ul);
			else if (value is string str)
				return new TaggedValue(str);
			else if (value is Guid g)
				return new TaggedValue(g);
			else if (value is TimeSpan ts)
				return new TaggedValue(ts);
			else if (value is TaggedValue tagged)
				return tagged;
			else
				return new TaggedValue(value);
		}

		public static T To<T>(TaggedValue value)
		{
			return (T)Boxed(value);
		}

		public static object Boxed(TaggedValue value)
		{
			if (value.Tag == TagKind.Boolean)
				return value._union.Boolean;
			else if (value.Tag == TagKind.Byte)
				return value._union.Byte;
			else if (value.Tag == TagKind.Char)
				return value._union.Char;
			else if (value.Tag == TagKind.DateTime)
				return value._union.DateTime;
			else if (value.Tag == TagKind.Decimal)
				return value._union.Decimal;
			else if (value.Tag == TagKind.Double)
				return value._union.Double;
			else if (value.Tag == TagKind.Int16)
				return value._union.Int16;
			else if (value.Tag == TagKind.Int32)
				return value._union.Int32;
			else if (value.Tag == TagKind.Int64)
				return value._union.Int64;
			else if (value.Tag == TagKind.SByte)
				return value._union.SByte;
			else if (value.Tag == TagKind.Single)
				return value._union.Single;
			else if (value.Tag == TagKind.UInt16)
				return value._union.UInt16;
			else if (value.Tag == TagKind.UInt32)
				return value._union.UInt32;
			else if (value.Tag == TagKind.UInt64)
				return value._union.UInt64;
			else if (value.Tag == TagKind.String)
				return value._strObj;
			else if (value.Tag == TagKind.Guid)
				return value._strObj;
			else if (value.Tag == TagKind.TimeSpan)
				return value._union.TimeSpan;
			else
				return value._strObj;
		}

		public static string Format(string format, params TaggedValue[] values)
		{
			switch (values.Length)
			{
				case 0:
					return format;
				case 1:
					return ZString.Format(format, values[0]);
				case 2:
					return ZString.Format(format, values[0], values[1]);
				case 3:
					return ZString.Format(format, values[0], values[1], values[2]);
				case 4:
					return ZString.Format(format, values[0], values[1], values[2], values[3]);
				case 5:
					return ZString.Format(format, values[0], values[1], values[2], values[3], values[4]);
				case 6:
					return ZString.Format(format, values[0], values[1], values[2], values[3], values[4], values[5]);
				case 7:
					return ZString.Format(format, values[0], values[1], values[2], values[3], values[4], values[5], values[6]);
				case 8:
					return ZString.Format(format, values[0], values[1], values[2], values[3], values[4], values[5], values[6], values[7]);
				default:
					throw new NotSupportedException();
			}
		}

		public TaggedValue(bool value)
			: this()
		{
			_union = new Union { Boolean = value };
			Tag = TagKind.Boolean;
		}

		public TaggedValue(byte value)
			: this()
		{
			_union = new Union { Byte = value };
			Tag = TagKind.Byte;
		}

		public TaggedValue(sbyte value)
			: this()
		{
			_union = new Union { SByte = value };
			Tag = TagKind.SByte;
		}

		public TaggedValue(short value)
			: this()
		{
			_union = new Union { Int16 = value };
			Tag = TagKind.Int16;
		}

		public TaggedValue(ushort value)
			: this()
		{
			_union = new Union { UInt16 = value };
			Tag = TagKind.UInt16;
		}

		public TaggedValue(int value)
			: this()
		{
			_union = new Union { Int32 = value };
			Tag = TagKind.Int32;
		}

		public TaggedValue(uint value)
			: this()
		{
			_union = new Union { UInt32 = value };
			Tag = TagKind.UInt32;
		}

		public TaggedValue(long value)
			: this()
		{
			_union = new Union { Int64 = value };
			Tag = TagKind.Int64;
		}

		public TaggedValue(ulong value)
			: this()
		{
			_union = new Union { UInt64 = value };
			Tag = TagKind.UInt64;
		}

		public TaggedValue(float value)
			: this()
		{
			_union = new Union { Single = value };
			Tag = TagKind.Single;
		}

		public TaggedValue(double value)
			: this()
		{
			_union = new Union { Double = value };
			Tag = TagKind.Double;
		}

		public TaggedValue(decimal value)
			: this()
		{
			_union = new Union { Decimal = value };
			Tag = TagKind.Decimal;
		}

		public TaggedValue(DateTime value)
			: this()
		{
			_union = new Union { DateTime = value };
			Tag = TagKind.DateTime;
		}

		public TaggedValue(string value)
			: this()
		{
			_strObj = value;
			Tag = value == null ? TagKind.Empty : TagKind.String;
		}

		public TaggedValue(Guid guid)
			: this()
		{
			_strObj = guid;
			Tag = TagKind.Guid;
		}

		public TaggedValue(TimeSpan timeSpan)
			: this()
		{
			_union = new Union { TimeSpan = timeSpan };
			Tag = TagKind.TimeSpan;
		}

		public TaggedValue(char value)
			: this()
		{
			_union.Char = value;
			Tag = TagKind.Char;
		}

		public string ToString(string format, IFormatProvider formatProvider) => ToString();

		public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider)
		{
			switch (Tag)
			{
				case TagKind.Empty:
					return destination.TryWrite($"", out charsWritten);
				case TagKind.Boolean:
					return _union.Boolean.TryFormat(destination, out charsWritten);
				case TagKind.Char:
					return destination.TryWrite($"{_union.Char}", out charsWritten);
				case TagKind.SByte:
					return _union.SByte.TryFormat(destination, out charsWritten);
				case TagKind.Byte:
					return _union.Byte.TryFormat(destination, out charsWritten);
				case TagKind.Int16:
					return _union.Int16.TryFormat(destination, out charsWritten);
				case TagKind.UInt16:
					return _union.UInt16.TryFormat(destination, out charsWritten);
				case TagKind.Int32:
					return _union.Int32.TryFormat(destination, out charsWritten);
				case TagKind.UInt32:
					return _union.UInt32.TryFormat(destination, out charsWritten);
				case TagKind.Int64:
					return _union.Int64.TryFormat(destination, out charsWritten);
				case TagKind.UInt64:
					return _union.UInt64.TryFormat(destination, out charsWritten);
				case TagKind.Single:
					return _union.Single.TryFormat(destination, out charsWritten);
				case TagKind.Double:
					return _union.Double.TryFormat(destination, out charsWritten);
				case TagKind.Decimal:
					return _union.Decimal.TryFormat(destination, out charsWritten);
				case TagKind.DateTime:
					return _union.DateTime.TryFormat(destination, out charsWritten);
				case TagKind.String:
					if (((string)_strObj).TryCopyTo(destination))
					{
						charsWritten = ((string)_strObj).Length;
						return true;
					}
					charsWritten = 0;
					return false;
				case TagKind.Guid:
					return ((Guid)_strObj).TryFormat(destination, out charsWritten);
				case TagKind.TimeSpan:
					return _union.TimeSpan.TryFormat(destination, out charsWritten);
				case TagKind.Object:
					if (_strObj is ISpanFormattable)
					{
						return ((ISpanFormattable)_strObj).TryFormat(destination, out charsWritten, format, provider);
					}
					else
					{
						var s = _strObj.ToString();
						if (s.TryCopyTo(destination))
						{
							charsWritten = s.Length;
							return true;
						}
						charsWritten = 0;
						return false;
					}
			}
			throw new InvalidCastException();
		}

		public override string ToString()
		{
			Span<char> destination = stackalloc char[64];

			if (!TryFormat(destination, out var charsWritten, ReadOnlySpan<char>.Empty, null))
			{
				if (Tag == TagKind.String || Tag == TagKind.Object)
					return _strObj.ToString();

				throw new FormatException();
			}

			return destination.Slice(0, charsWritten).ToString();
		}

		public bool Equals(TaggedValue other)
		{
			if (Tag != other.Tag)
				return false;

			switch (Tag)
			{
				case TagKind.Empty:
					return true;
				case TagKind.Boolean:
					return _union.Boolean == other._union.Boolean;
				case TagKind.Char:
					return _union.Char == other._union.Char;
				case TagKind.SByte:
					return _union.SByte == other._union.SByte;
				case TagKind.Byte:
					return _union.Byte == other._union.Byte;
				case TagKind.Int16:
					return _union.Int16 == other._union.Int16;
				case TagKind.UInt16:
					return _union.UInt16 == other._union.UInt16;
				case TagKind.Int32:
					return _union.Int32 == other._union.Int32;
				case TagKind.UInt32:
					return _union.UInt32 == other._union.UInt32;
				case TagKind.Int64:
					return _union.Int64 == other._union.Int64;
				case TagKind.UInt64:
					return _union.UInt64 == other._union.UInt64;
				case TagKind.Single:
					return _union.Single == other._union.Single;
				case TagKind.Double:
					return _union.Double == other._union.Double;
				case TagKind.Decimal:
					return _union.Decimal == other._union.Decimal;
				case TagKind.DateTime:
					return _union.DateTime == other._union.DateTime;
				case TagKind.String:
					return (string)_strObj == (string)other._strObj;
				case TagKind.Guid:
					return (Guid)_strObj == (Guid)other._strObj;
				case TagKind.TimeSpan:
					return _union.TimeSpan == other._union.TimeSpan;
				case TagKind.Object:
					return _strObj.Equals(other._strObj);
			}

			return false;
		}

		public Type GetStoredType()
		{
			switch (Tag)
			{
				case TagKind.Empty:
					return typeof(object);
				case TagKind.Boolean:
					return typeof(bool);
				case TagKind.Char:
					return typeof(char);
				case TagKind.SByte:
					return typeof(sbyte);
				case TagKind.Byte:
					return typeof(byte);
				case TagKind.Int16:
					return typeof(short);
				case TagKind.UInt16:
					return typeof(ushort);
				case TagKind.Int32:
					return typeof(int);
				case TagKind.UInt32:
					return typeof(uint);
				case TagKind.Int64:
					return typeof(long);
				case TagKind.UInt64:
					return typeof(ulong);
				case TagKind.Single:
					return typeof(float);
				case TagKind.Double:
					return typeof(double);
				case TagKind.Decimal:
					return typeof(decimal);
				case TagKind.DateTime:
					return typeof(DateTime);
				case TagKind.String:
					return typeof(string);
				case TagKind.Guid:
					return typeof(Guid);
				case TagKind.TimeSpan:
					return typeof(TimeSpan);
				case TagKind.Object:
					return typeof(object);
			}

			throw new InvalidOperationException();
		}

		public bool AsBool
		{
			get
			{
				if (Tag != TagKind.Boolean)
					throw new InvalidCastException();
				return _union.Boolean;
			}
		}

		public byte AsByte
		{
			get
			{
				if (Tag != TagKind.Byte)
					throw new InvalidCastException();
				return _union.Byte;
			}
		}

		public sbyte AsSByte
		{
			get
			{
				if (Tag != TagKind.SByte)
					throw new InvalidCastException();
				return _union.SByte;
			}
		}

		public short AsInt16
		{
			get
			{
				if (Tag != TagKind.Int16)
					throw new InvalidCastException();
				return _union.Int16;
			}
		}

		public ushort AsUInt16
		{
			get
			{
				if (Tag != TagKind.UInt16)
					throw new InvalidCastException();
				return _union.UInt16;
			}
		}

		public int AsInt32
		{
			get
			{
				if (Tag != TagKind.Int32)
					throw new InvalidCastException();
				return _union.Int32;
			}
		}

		public uint AsUInt32
		{
			get
			{
				if (Tag != TagKind.UInt32)
					throw new InvalidCastException();
				return _union.UInt32;
			}
		}

		public long AsInt64
		{
			get
			{
				if (Tag != TagKind.Int64)
					throw new InvalidCastException();
				return _union.Int64;
			}
		}

		public ulong UInt64
		{
			get
			{
				if (Tag != TagKind.UInt64)
					throw new InvalidCastException();
				return _union.UInt64;
			}
		}

		public float AsSingle
		{
			get
			{
				if (Tag != TagKind.Single)
					throw new InvalidCastException();
				return _union.Single;
			}
		}

		public double AsDouble
		{
			get
			{
				if (Tag != TagKind.Double)
					throw new InvalidCastException();
				return _union.Double;
			}
		}

		public decimal AsDecimal
		{
			get
			{
				if (Tag != TagKind.Decimal)
					throw new InvalidCastException();
				return _union.Decimal;
			}
		}

		public DateTime AsDateTime
		{
			get
			{
				if (Tag != TagKind.DateTime)
					throw new InvalidCastException();
				return _union.DateTime;
			}
		}

		public string AsString
		{
			get
			{
				if (Tag == TagKind.Empty)
					return null;

				if (Tag != TagKind.String)
					throw new InvalidCastException();
				return (string)_strObj;
			}
		}

		public Guid AsGuid
		{
			get
			{
				if (Tag != TagKind.Guid)
					throw new InvalidCastException();
				return (Guid)_strObj;
			}
		}

		public TimeSpan AsTimeSpan
		{
			get
			{
				if (Tag != TagKind.TimeSpan)
					throw new InvalidCastException();
				return _union.TimeSpan;
			}
		}

		public char AsChar
		{
			get
			{
				if (Tag != TagKind.Char)
					throw new InvalidCastException();
				return _union.Char;
			}
		}

		public object AsObject
		{
			get
			{
				if (Tag == TagKind.Empty)
					return null;
				if (Tag != TagKind.Object)
					throw new InvalidCastException();
				return _strObj;
			}
		}

		#region Implicit casts

		public static implicit operator TaggedValue(bool value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(byte value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(sbyte value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(ushort value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(short value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(uint value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(int value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(long value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(ulong value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(float value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(double value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(decimal value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(DateTime value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(string value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(Guid value)
		{
			return new TaggedValue(value);
		}

		public static implicit operator TaggedValue(TimeSpan value)
		{
			return new TaggedValue(value);
		}

		#endregion Implicit casts

		#region Nested type: Union

		[StructLayout(LayoutKind.Explicit)]
		private struct Union
		{
			[FieldOffset(0)]
			public bool Boolean;

			[FieldOffset(0)]
			public byte Byte;

			[FieldOffset(0)]
			public char Char;

			[FieldOffset(0)]
			public DateTime DateTime;

			[FieldOffset(0)]
			public decimal Decimal;

			[FieldOffset(0)]
			public double Double;

			[FieldOffset(0)]
			public short Int16;

			[FieldOffset(0)]
			public int Int32;

			[FieldOffset(0)]
			public long Int64;

			[FieldOffset(0)]
			public sbyte SByte;

			[FieldOffset(0)]
			public float Single;

			[FieldOffset(0)]
			public ushort UInt16;

			[FieldOffset(0)]
			public uint UInt32;

			[FieldOffset(0)]
			public ulong UInt64;

			[FieldOffset(0)]
			public TimeSpan TimeSpan;
		}

		#endregion Nested type: Union
	}
}
