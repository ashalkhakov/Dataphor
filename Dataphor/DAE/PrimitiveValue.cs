using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Alphora.Dataphor.DAE
{
	/// <summary>
	/// A flat, unboxed representation of a value. This is meant to replace all of the boxing/unboxing conversions.
	/// </summary>
	public readonly struct PrimitiveValue
		: ISpanFormattable
	{
		public enum Tag
		{
			Null,
			Bool,
			Byte,
			Short,
			Int,
			Long,
			Decimal,
			TimeSpan,
			DateTime,
			Guid,
			String,
			ByteArray
		}

		[StructLayout(LayoutKind.Explicit)]
		private struct Union
		{
			[FieldOffset(0)] public bool Bool;
			[FieldOffset(0)] public byte Byte;
			[FieldOffset(0)] public short Short;
			[FieldOffset(0)] public int Int;
			[FieldOffset(0)] public long Long;
			[FieldOffset(0)] public decimal Decimal;
			[FieldOffset(0)] public long TimeSpanTicks;   // TimeSpan as ticks
			[FieldOffset(0)] public long DateTimeTicks;   // DateTime as ticks
			[FieldOffset(0)] public Guid Guid;
		}

		private readonly Union _union;
		private readonly object _ref; // for string, Exception, byte[], object
		private readonly Tag _tag;

		public Tag ValueTag => _tag;
		public bool IsNull => _tag == Tag.Null;

		public static readonly PrimitiveValue Null = new PrimitiveValue();

		public PrimitiveValue(bool value)
		{
			_ref = null;
			_union = default;
			_union.Bool = value;
			_tag = Tag.Bool;
		}
		public PrimitiveValue(byte value)
		{
			_ref = null;
			_union = default;
			_union.Byte = value;
			_tag = Tag.Byte;
		}
		public PrimitiveValue(short value)
		{
			_ref = null;
			_union = default;
			_union.Short = value;
			_tag = Tag.Short;
		}
		public PrimitiveValue(int value)
		{
			_ref = null;
			_union = default;
			_union.Int = value;
			_tag = Tag.Int;
		}
		public PrimitiveValue(long value)
		{
			_ref = null;
			_union = default;
			_union.Long = value;
			_tag = Tag.Long;
		}
		public PrimitiveValue(decimal value)
		{
			_ref = null;
			_union = default;
			_union.Decimal = value;
			_tag = Tag.Decimal;
		}
		public PrimitiveValue(TimeSpan value)
		{
			_ref = null;
			_union = default;
			_union.TimeSpanTicks = value.Ticks;
			_tag = Tag.TimeSpan;
		}
		public PrimitiveValue(DateTime value)
		{
			_ref = null;
			_union = default;
			_union.DateTimeTicks = value.Ticks;
			_tag = Tag.DateTime;
		}
		public PrimitiveValue(Guid value)
		{
			_ref = null;
			_union = default;
			_union.Guid = value;
			_tag = Tag.Guid;
		}
		public PrimitiveValue(string value)
		{
			_union = default;
			_ref = value;
			_tag = Tag.String;
		}
		public PrimitiveValue(byte[] value)
		{
			_union = default;
			_ref = value;
			_tag = Tag.ByteArray;
		}

		// Accessors
		public bool AsBool() => _tag == Tag.Bool ? _union.Bool : throw new InvalidCastException();
		public byte AsByte() => _tag == Tag.Byte ? _union.Byte : throw new InvalidCastException();
		public short AsShort() => _tag == Tag.Short ? _union.Short : throw new InvalidCastException();
		public int AsInt() => _tag == Tag.Int ? _union.Int : throw new InvalidCastException();
		public long AsLong() => _tag == Tag.Long ? _union.Long : throw new InvalidCastException();
		public decimal AsDecimal() => _tag == Tag.Decimal ? _union.Decimal : throw new InvalidCastException();
		public TimeSpan AsTimeSpan() => _tag == Tag.TimeSpan ? new TimeSpan(_union.TimeSpanTicks) : throw new InvalidCastException();
		public DateTime AsDateTime() => _tag == Tag.DateTime ? new DateTime(_union.DateTimeTicks) : throw new InvalidCastException();
		public Guid AsGuid() => _tag == Tag.Guid ? _union.Guid : throw new InvalidCastException();
		public string AsString() =>
			 _tag == Tag.Null ? null
			:  _tag == Tag.String ? (string)_ref!
			: throw new InvalidCastException();

		public byte[] AsByteArray() => _tag == Tag.ByteArray ? (byte[])_ref! : throw new InvalidCastException();

		public object Box => _tag switch
		{
			Tag.Bool => _union.Bool,
			Tag.Byte => _union.Byte,
			Tag.Short => _union.Short,
			Tag.Int => _union.Int,
			Tag.Long => _union.Long,
			Tag.Decimal => _union.Decimal,
			Tag.TimeSpan => new TimeSpan(_union.TimeSpanTicks),
			Tag.DateTime => new DateTime(_union.DateTimeTicks),
			Tag.Guid => _union.Guid,
			Tag.String => _ref,
			Tag.ByteArray => _ref,
			_ => null
		};

		public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format = default, IFormatProvider provider = default)
		{
			charsWritten = 0;

			if (_tag == Tag.Null)
			{
				if (!"<none>".TryCopyTo(destination))
					return false;
				charsWritten = "<none>".Length;
				return true;
			}

			switch (_tag)
			{
				case Tag.Bool:
					return _union.Bool.TryFormat(destination, out charsWritten);
				case Tag.Byte:
					return _union.Byte.TryFormat(destination, out charsWritten, format, provider);
				case Tag.Short:
					return _union.Short.TryFormat(destination, out charsWritten, format, provider);
				case Tag.Int:
					return _union.Int.TryFormat(destination, out charsWritten, format, provider);
				case Tag.Long:
					return _union.Long.TryFormat(destination, out charsWritten, format, provider);
				case Tag.Decimal:
					return _union.Decimal.TryFormat(destination, out charsWritten, format, provider);
				case Tag.TimeSpan:
					return new TimeSpan(_union.TimeSpanTicks).TryFormat(destination, out charsWritten, format, provider);
				case Tag.DateTime:
					return new DateTime(_union.DateTimeTicks).TryFormat(destination, out charsWritten, format, provider);
				case Tag.Guid:
					return _union.Guid.TryFormat(destination, out charsWritten);
				case Tag.String:
					string s = (string)_ref;
					if (s.Length > destination.Length)
						return false;
					s.CopyTo(destination);
					charsWritten += s.Length;
					return true;
				case Tag.ByteArray:
					byte[] arr = (byte[])_ref;

					if (arr.Length * 2 > destination.Length)
						return false;
					for (int i = 0; i < arr.Length; i++)
					{
						if (!arr[i].TryFormat(destination.Slice(charsWritten), out int currentWritten, "X2", provider))
							return false;
						charsWritten += currentWritten;
					}
					return true;
				default:
					return false;
			};
		}

		public string ToString(string format = default, IFormatProvider provider = default)
		{
			return ToStringInternal();
		}

		public override string ToString()
		{
			return ToStringInternal();
		}

		private string ToStringInternal()
		{
			if (_tag == Tag.Null) return "<none>";
			return _tag switch
			{
				Tag.Bool => _union.Bool.ToString(),
				Tag.Byte => _union.Byte.ToString(),
				Tag.Short => _union.Short.ToString(),
				Tag.Int => _union.Int.ToString(),
				Tag.Long => _union.Long.ToString(),
				Tag.Decimal => _union.Decimal.ToString(),
				Tag.TimeSpan => new TimeSpan(_union.TimeSpanTicks).ToString(),
				Tag.DateTime => new DateTime(_union.DateTimeTicks).ToString(),
				Tag.Guid => _union.Guid.ToString(),
				Tag.String => ((string)_ref).ToString(),
				Tag.ByteArray => ((byte[])_ref).ToString(),
				_ => null
			};
		}

		public static PrimitiveValue FromObject(object value)
		{
			if (value == null)
				return Null;
			else if (value is bool boolean)
				return new PrimitiveValue(boolean);
			else if (value is byte byteo)
				return new PrimitiveValue(byteo);
			else if (value is short shorty)
				return new PrimitiveValue(shorty);
			else if (value is int integer)
				return new PrimitiveValue(integer);
			else if (value is long longy)
				return new PrimitiveValue(longy);
			else if (value is decimal dec)
				return new PrimitiveValue(dec);
			else if (value is TimeSpan ts)
				return new PrimitiveValue(ts);
			else if (value is DateTime dt)
				return new PrimitiveValue(dt);
			else if (value is Guid g)
				return new PrimitiveValue(g);
			else if (value is string s)
				return new PrimitiveValue(s);
			else if (value is byte[] bytearr)
				return new PrimitiveValue(bytearr);
			else
				throw new NotSupportedException(nameof(value));
		}

		public TaggedValue ToTaggedValue()
		{
			if (_tag == Tag.Null) return null;
			return _tag switch
			{
				Tag.Bool => _union.Bool,
				Tag.Byte => _union.Byte,
				Tag.Short => _union.Short,
				Tag.Int => _union.Int,
				Tag.Long => _union.Long,
				Tag.Decimal => _union.Decimal,
				Tag.TimeSpan => new TimeSpan(_union.TimeSpanTicks),
				Tag.DateTime => new DateTime(_union.DateTimeTicks),
				Tag.Guid => _union.Guid,
				Tag.String => ((string)_ref),
				Tag.ByteArray => new TaggedValue(_ref),
				_ => null
			};
		}


		public static implicit operator PrimitiveValue(bool value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(byte value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(short value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(int value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(long value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(decimal value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(TimeSpan value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(DateTime value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(Guid value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(string value) => new PrimitiveValue(value);
		public static implicit operator PrimitiveValue(byte[] value) => new PrimitiveValue(value);

		public static explicit operator bool(PrimitiveValue value) => value.AsBool();
		public static explicit operator byte(PrimitiveValue value) => value.AsByte();
		public static explicit operator short(PrimitiveValue value) => value.AsShort();
		public static explicit operator int(PrimitiveValue value) => value.AsInt();
		public static explicit operator long(PrimitiveValue value) => value.AsLong();
		public static explicit operator decimal(PrimitiveValue value) => value.AsDecimal();
		public static explicit operator TimeSpan(PrimitiveValue value) => value.AsTimeSpan();
		public static explicit operator DateTime(PrimitiveValue value) => value.AsDateTime();
		public static explicit operator Guid(PrimitiveValue value) => value.AsGuid();
		public static explicit operator string(PrimitiveValue value) => value.AsString();
		public static explicit operator byte[](PrimitiveValue value) => value.AsByteArray();
	}

	[InlineArray(1)]
	public struct PrimitiveValueCell
	{
		private PrimitiveValue _value;
	}

	[InlineArray(2)]
	public struct PrimitiveValueTuple2
	{
		private PrimitiveValue _value;
	}

	[InlineArray(3)]
	public struct PrimitiveValueTuple3
	{
		private PrimitiveValue _value;
	}

	[InlineArray(4)]
	public struct PrimitiveValueTuple4
	{
		private PrimitiveValue _value;
	}

	[InlineArray(5)]
	public struct PrimitiveValueTuple5
	{
		private PrimitiveValue _value;
	}

	[InlineArray(6)]
	public struct PrimitiveValueTuple6
	{
		private PrimitiveValue _value;
	}

	[InlineArray(7)]
	public struct PrimitiveValueTuple7
	{
		private PrimitiveValue _value;
	}

	[InlineArray(8)]
	public struct PrimitiveValueTuple8
	{
		private PrimitiveValue _value;
	}
}
