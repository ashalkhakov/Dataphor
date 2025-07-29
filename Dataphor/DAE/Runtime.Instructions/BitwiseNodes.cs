/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
#define NILPROPOGATION

namespace Alphora.Dataphor.DAE.Runtime.Instructions
{
	using System; 
	using System.Reflection;

	using Alphora.Dataphor.DAE;
	using Alphora.Dataphor.DAE.Server;
	using Alphora.Dataphor.DAE.Streams;
	using Alphora.Dataphor.DAE.Language;
	using Alphora.Dataphor.DAE.Language.D4;
	using Alphora.Dataphor.DAE.Runtime;
	using Alphora.Dataphor.DAE.Runtime.Data;
	using Alphora.Dataphor.DAE.Runtime.Instructions;
	using Alphora.Dataphor.DAE.Device.Catalog;
	using Schema = Alphora.Dataphor.DAE.Schema;
	using Sigil;

	/// <remarks> operator iBitwiseNot(byte) : byte </remarks>
	public class ByteBitwiseNotNode : UnaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			else
			#endif
				return (byte)~(byte)argument1.AsByte;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Not();
			m.IL.Convert<byte>();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseNot(sbyte) : sbyte </remarks>
    public class SByteBitwiseNotNode : UnaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1)
		{
#if NILPROPOGATION
			if (AArgument1 == null)
				return null;
			else
#endif
				return (sbyte)~(sbyte)AArgument1;
		}
    }
#endif

	/// <remarks> operator iBitwiseNot(short) : short </remarks>
	public class ShortBitwiseNotNode : UnaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			else
			#endif
				return (short)~(short)argument1.AsInt16;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Not();
			m.IL.Convert<short>();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseNot(ushort) : ushort </remarks>
    public class UShortBitwiseNotNode : UnaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1)
		{
#if NILPROPOGATION
			if (AArgument1 == null)
				return null;
			else
#endif
				return (ushort)~(ushort)AArgument1;
		}
    }
#endif

	/// <remarks> operator iBitwiseNot(int) : int </remarks>
	public class IntegerBitwiseNotNode : UnaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			else
			#endif
				return ~(int)argument1.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Not();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseNot(uint) : uint </remarks>
    public class UIntegerBitwiseNotNode : UnaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1)
		{
#if NILPROPOGATION
			if (AArgument1 == null)
				return null;
			else
#endif
				return ~(uint)AArgument1;
		}
    }
#endif

	/// <remarks> operator iBitwiseNot(long) : long </remarks>
	public class LongBitwiseNotNode : UnaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			else
			#endif
				return ~(long)argument1.AsInt64;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Not();
			m.IL.Convert<long>();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseNot(ulong) : ulong </remarks>
    public class ULongBitwiseNotNode : UnaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1)
		{
#if NILPROPOGATION
			if (AArgument1 == null)
				return null;
			else
#endif
				return ~(ulong)AArgument1;
		}
    }
#endif

	/// <remarks> operator iBitwiseAnd(byte, byte) : byte </remarks>
	public class ByteBitwiseAndNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(byte)
					(
						(byte)argument1.AsByte &
						(byte)argument2.AsByte
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.And();
			m.IL.Convert<byte>();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseAnd(sbyte, sbyte) : sbyte </remarks>
    public class SByteBitwiseAndNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(sbyte)
					(
						(sbyte)AArgument1() &
						(sbyte)AArgument2()
					);
		}
    }
#endif

	/// <remarks> operator iBitwiseAnd(short, short) : short </remarks>
	public class ShortBitwiseAndNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(short)
					(
						(short)argument1.AsInt16 &
						(short)argument2.AsInt16
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.And();
			m.IL.Convert<short>();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseAnd(ushort, ushort) : ushort </remarks>
    public class UShortBitwiseAndNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(ushort)
					(
						(ushort)AArgument1() &
						(ushort)AArgument2()
					);
		}
    }
#endif

	/// <remarks> operator iBitwiseAnd(integer, integer) : integer </remarks>
	public class IntegerBitwiseAndNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (int)argument1.AsInt32 & (int)argument2.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.And();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseAnd(uinteger, uinteger) : uinteger </remarks>
    public class UIntegerBitwiseAndNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return (uint)AArgument1() & (uint)AArgument2;
		}
    }
#endif

	/// <remarks> operator iBitwiseAnd(long, long) : long </remarks>
	public class LongBitwiseAndNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (long)argument1.AsInt64 & (long)argument2.AsInt64;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.And();
			m.IL.Convert<long>();
		}
	}

#if UseUnsignedIntegers
	/// <remarks> operator iBitwiseAnd(ulong, ulong) : ulong </remarks>
    public class ULongBitwiseAndNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(ulong)AArgument1() &
						(ulong)AArgument2()
					);
		}
    }
#endif

	/// <remarks> operator iBitwiseOr(byte, byte) : byte </remarks>
	public class ByteBitwiseOrNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(byte)
					(
						(byte)argument1.AsByte |
						(byte)argument2.AsByte
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Or();
			m.IL.Convert<byte>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iBitwiseOr(sbyte, sbyte) : sbyte </remarks>
    public class SByteBitwiseOrNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(sbyte)
					(
						(byte)(sbyte)AArgument1() |
						(byte)(sbyte)AArgument2()
					);
		}
    }
#endif

	/// <remarks> operator iBitwiseOr(short, short) : short </remarks>
	public class ShortBitwiseOrNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(short)
					(
						(ushort)(short)argument1.AsInt16 |
						(ushort)(short)argument2.AsInt16
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Or();
			m.IL.Convert<short>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iBitwiseOr(ushort, ushort) : ushort </remarks>
    public class UShortBitwiseOrNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(ushort)
					(
						(ushort)AArgument1() |
						(ushort)AArgument2()
					);
		}
    }
#endif

	/// <remarks> operator iBitwiseOr(integer, integer) : integer </remarks>
	public class IntegerBitwiseOrNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (int)argument1.AsInt32 | (int)argument2.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Or();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iBitwiseOr(uinteger, uinteger) : uinteger </remarks>
    public class UIntegerBitwiseOrNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(uint)AArgument1() |
						(uint)AArgument2()
					);
		}
    }
#endif

	/// <remarks> operator iBitwiseOr(long, long) : long </remarks>
	public class LongBitwiseOrNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (long)argument1.AsInt64 | (long)argument2.AsInt64;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Or();
			m.IL.Convert<long>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iBitwiseOr(ulong, ulong) : ulong </remarks>
    public class ULongBitwiseOrNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(ulong)AArgument1() |
						(ulong)AArgument2()
					);
		}
    }
#endif

	/// <remarks>operator iBitwiseXor(byte, byte) : byte </remarks>
	public class ByteBitwiseXorNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(byte)
					(
						(byte)argument1.AsByte ^
						(byte)argument2.AsByte
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Xor();
			m.IL.Convert<byte>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks>operator iBitwiseXor(sbyte, sbyte) : sbyte </remarks>
    public class SByteBitwiseXorNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(sbyte)
					(
						(sbyte)AArgument1() ^
						(sbyte)AArgument2()
					);
		}
    }
#endif

	/// <remarks>operator iBitwiseXor(short, short) : short </remarks>
	public class ShortBitwiseXorNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(short)
					(
						(short)argument1.AsInt16 ^
						(short)argument2.AsInt16
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Xor();
			m.IL.Convert<short>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks>operator iBitwiseXor(ushort, ushort) : ushort </remarks>
    public class UShortBitwiseXorNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(ushort)
					(
						(ushort)AArgument1() ^
						(ushort)AArgument2()
					);
		}
    }
#endif

	/// <remarks>operator iBitwiseXor(integer, integer) : integer </remarks>
	public class IntegerBitwiseXorNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (int)argument1.AsInt32 ^ (int)argument2.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Xor();
		}
	}

#if UseUnsignedIntegers
    /// <remarks>operator iBitwiseXor(uinteger, uinteger) : uinteger </remarks>
    public class UIntegerBitwiseXorNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(uint)AArgument1() ^
						(uint)AArgument2()
					);
		}
    }
#endif

	/// <remarks>operator iBitwiseXor(long, long) : long </remarks>
	public class LongBitwiseXorNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (long)argument1.AsInt64 ^ (long)argument2.AsInt64;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Xor();
			m.IL.Convert<long>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks>operator iBitwiseXor(ulong, ulong) : ulong </remarks>
    public class ULongBitwiseXorNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(ulong)AArgument1() ^
						(ulong)AArgument2()
					);
		}
    }
#endif

	/// <remarks> operator iLeftShift(byte, integer) : byte </remarks>
	public class ByteShiftLeftNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(byte)
					(
						(byte)argument1.AsByte <<
						(int)argument2.AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftLeft();
			m.IL.Convert<byte>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iLeftShift(sbyte, integer) : sbyte </remarks>
    public class SByteShiftLeftNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(sbyte)
					(
						(sbyte)AArgument1() <<
						(int)AArgument2
					);
		}
    }
#endif

	/// <remarks> operator iLeftShift(short, integer) : short </remarks>
	public class ShortShiftLeftNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(short)
					(
						(short)argument1.AsInt16 <<
						(int)argument2.AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftLeft();
			m.IL.Convert<short>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iLeftShift(ushort, integer) : ushort </remarks>
    public class UShortShiftLeftNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(ushort)
					(
						(ushort)AArgument1() <<
						(int)AArgument2
					);
		}
    }
#endif

	/// <remarks> operator iLeftShift(integer, integer) : integer </remarks>
	public class IntegerShiftLeftNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (int)argument1.AsInt32 << (int)argument2.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftLeft();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iLeftShift(uinteger, integer) : uinteger </remarks>
    public class UIntegerShiftLeftNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(uint)AArgument1 <<
						(int)AArgument2
					);
		}
    }
#endif

	/// <remarks> operator iLeftShift(long, integer) : long </remarks>
	public class LongShiftLeftNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (long)argument1.AsInt64 << (int)argument2.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftLeft();
			m.IL.Convert<long>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator iLeftShift(ulong, integer) : ulong </remarks>
    public class ULongShiftLeftNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(ulong)AArgument1() <<
						(int)AArgument2
					);
		}
    }
#endif

	/// <remarks> operator >>(byte, integer) : byte </remarks>
	public class ByteShiftRightNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(byte)
					(
						(byte)argument1.AsByte >>
						(int)argument2.AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftRight();
			m.IL.Convert<byte>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator >>(sbyte, integer) : sbyte </remarks>
    public class SByteShiftRightNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(sbyte)
					(
						(sbyte)AArgument1() >>
						(int)AArgument2
					);
		}
    }
#endif

	/// <remarks> operator >>(short, integer) : short </remarks>
	public class ShortShiftRightNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return 
					(short)
					(
						(short)argument1.AsInt16 >>
						(int)argument2.AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftRight();
			m.IL.Convert<short>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator >>(ushort, integer) : ushort </remarks>
    public class UShortShiftRightNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(ushort)
					(
						(ushort)AArgument1() >>
						(int)AArgument2
					);
		}
    }
#endif

	/// <remarks> operator >>(integer, integer) : integer </remarks>
	public class IntegerShiftRightNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (int)argument1.AsInt32 >> (int)argument2.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftRight();
			m.IL.Convert<int>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator >>(uinteger, integer) : uinteger </remarks>
    public class UIntegerShiftRightNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(uint)AArgument1() >>
						(int)AArgument2
					);
		}
    }
#endif

	/// <remarks> operator >>(long, integer) : long </remarks>
	public class LongShiftRightNode : BinaryInstructionNode
    {
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return (long)argument1.AsInt64 >> (int)argument2.AsInt32;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.ShiftRight();
			m.IL.Convert<long>();
		}
	}

#if UseUnsignedIntegers
    /// <remarks> operator >>(ulong, integer) : ulong </remarks>
    public class ULongShiftRightNode : BinaryInstructionNode
    {
		public override object InternalExecute(Program AProgram, object AArgument1, object AArgument2)
		{
#if NILPROPOGATION
			if (AArgument1 == null || AArgument2 == null)
				return null;
			else
#endif
				return 
					(
						(ulong)AArgument1 >>
						(int)AArgument2
					);
		}
    }
#endif
}
