/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
#define NILPROPOGATION

using System;

namespace Alphora.Dataphor.DAE.Runtime.Instructions
{
	using Alphora.Dataphor.DAE.Compiling;
	using Alphora.Dataphor.DAE.Compiling.Visitors;
	using Alphora.Dataphor.DAE.Runtime;
	using Sigil;
	using System.Linq;

	// TODO: Nil handling in aggregate operators

	// TimeSpan Selectors
	/// <remarks>operator System.TimeSpan.Ticks(ATicks : Long) : TimeSpan;</remarks>
	public class SystemTimeSpanTicksSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return new TimeSpan((long)argument.AsInt64);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(long) }));
		}
	}

	/// <remarks>operator System.TimeSpan.Milliseconds(AMilliseconds : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanMillisecondsSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromMilliseconds((double)(decimal)argument.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromMilliseconds", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.Seconds(ASeconds : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanSecondsSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromSeconds((double)(decimal)argument.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromSeconds", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.Minutes(AMinutes : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanMinutesSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromMinutes((double)(decimal)argument.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromMinutes", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.Hours(AMinutes : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanHoursSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromHours((double)(decimal)argument.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromHours", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.Days(ADays : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanDaysSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromDays((double)(decimal)argument.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromDays", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpan(ADays : Integer, AHours : Integer, AMinutes : Integer, ASeconds : Integer, AMilliseconds : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanMillisecondsSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if 
			(
				(arguments[0].IsNull) ||
				(arguments[1].IsNull) ||
				(arguments[2].IsNull) ||
				(arguments[3].IsNull) ||
				(arguments[4].IsNull)
			)
				return null;
			else
			#endif
				return 
					new TimeSpan
					(
						(int)arguments[0].AsInt32,
						(int)arguments[1].AsInt32,
						(int)arguments[2].AsInt32,
						(int)arguments[3].AsInt32
					).Add(TimeSpan.FromTicks((long)(TimeSpan.TicksPerMillisecond * (double)(decimal)arguments[4].AsDecimal)));
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocal(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.LoadLocal(arguments[2]);
			m.IL.LoadLocal(arguments[3]);
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int) }));
			m.NativeToAddress(typeof(TimeSpan));
			m.IL.LoadLocal(arguments[4]);
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.LoadConstant((double)TimeSpan.TicksPerMillisecond);
			m.IL.Multiply();
			m.IL.Convert<long>();
			m.IL.Call(typeof(TimeSpan).GetMethod("FromTicks", new[] { typeof(long) }));
			m.IL.Call(typeof(TimeSpan).GetMethod("Add", new[] { typeof(TimeSpan) }));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpan(ADays : Integer, AHours : Integer, AMinutes : Integer, ASeconds : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanSecondsSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if 
			(
				(arguments[0].IsNull) ||
				(arguments[1].IsNull) ||
				(arguments[2].IsNull) ||
				(arguments[3].IsNull)
			)
				return null;
			else
			#endif
				return 
					new TimeSpan
					(
						(int)arguments[0].AsInt32,
						(int)arguments[1].AsInt32,
						(int)arguments[2].AsInt32,
						(int)arguments[3].AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpan(ADays : Integer, AHours : Integer, AMinutes : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanMinutesSelectorNode : TernaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2, TaggedValue argument3)
		{
			#if NILPROPOGATION
			if 
			(
				(argument1.IsNull) ||
				(argument2.IsNull) ||
				(argument3.IsNull)
			)
				return null;
			else
			#endif
				return 
					new TimeSpan
					(
						(int)argument1.AsInt32,
						(int)argument2.AsInt32,
						(int)argument3.AsInt32,
						0
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant(0);
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpan(ADays : Integer, AHours : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanHoursSelectorNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if 
			(
				(argument1.IsNull) ||
				(argument2.IsNull)
			)
				return null;
			else
			#endif
				return 
					new TimeSpan
					(
						(int)argument1.AsInt32,
						(int)argument2.AsInt32,
						0,
						0
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant(0);
			m.IL.LoadConstant(0);
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpan(ADays : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanDaysSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if 
			(
				(argument.IsNull)
			)
				return null;
			else
			#endif
				return 
					new TimeSpan
					(
						(int)argument.AsInt32,
						0,
						0,
						0,
						0
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant(0);
			m.IL.LoadConstant(0);
			m.IL.LoadConstant(0);
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}

	// TimeSpan Accessors
	/// <remarks>operator System.TimeSpan.TicksReadTicks(AValue : TimeSpan) : Long;</remarks>
	public class SystemTimeSpanTicksReadTicksNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return ((TimeSpan)argument.AsTimeSpan).Ticks;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Ticks", new Type[0]));
		}
	}

	/// <remarks>operator System.TimeSpan.TicksWriteTicks(AValue : TimeSpan, ATicks : Long) : TimeSpan;</remarks>
	public class SystemTimeSpanTicksWriteTicksNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return new TimeSpan((long)argument2.AsInt64);
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(long) }));
		}
	}

	/// <remarks>operator System.TimeSpan.MillisecondsReadMilliseconds(AValue : TimeSpan) : Decimal;</remarks>
	public class SystemTimeSpanMillisecondsReadMillisecondsNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			else
			#endif
				return (decimal)((TimeSpan)argument.AsTimeSpan).TotalMilliseconds;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_TotalMilliseconds", new Type[0]));
			m.IL.Call(typeof(Decimal).GetMethod("op_Explicit", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.MillisecondsWriteMilliseconds(AValue : TimeSpan, AMilliseconds : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanMillisecondsWriteMillisecondsNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromTicks((long)((decimal)argument2.AsDecimal * TimeSpan.TicksPerMillisecond));
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant((int)TimeSpan.TicksPerMillisecond);
			m.IL.NewObject(typeof(Decimal).GetConstructor(new[] { typeof(int) }));
			m.IL.Call(typeof(Decimal).GetMethod("op_Multiply", new[] { typeof(decimal), typeof(decimal) }));
			m.IL.Call(MethodInfoStatics.DecimalToInt64Conversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromTicks", new[] { typeof(long) }));
		}
	}

	/// <remarks>operator System.TimeSpan.SecondsReadSeconds(AValue : TimeSpan) : Decimal;</remarks>
	public class SystemTimeSpanSecondsReadSecondsNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return (decimal)((TimeSpan)argument.AsTimeSpan).TotalSeconds;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_TotalSeconds", new Type[0]));
			m.IL.Call(typeof(Decimal).GetMethod("op_Explicit", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.SecondsWriteSeconds(AValue : TimeSpan, ASeconds : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanSecondsWriteSecondsNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromSeconds((double)(decimal)argument2.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromSeconds", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.MinutesReadMinutes(AValue : TimeSpan) : Decimal;</remarks>
	public class SystemTimeSpanMinutesReadMinutesNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return (decimal)((TimeSpan)argument.AsTimeSpan).TotalMinutes;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_TotalMinutes", new Type[0]));
			m.IL.Call(typeof(Decimal).GetMethod("op_Explicit", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.MinutesWriteMinutes(AValue : TimeSpan, AMinutes : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanMinutesWriteMinutesNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromMinutes((double)(decimal)argument2.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromMinutes", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.HoursReadHours(AValue : TimeSpan) : Decimal;</remarks>
	public class SystemTimeSpanHoursReadHoursNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return (decimal)((TimeSpan)argument.AsTimeSpan).TotalHours;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_TotalHours", new Type[0]));
			m.IL.Call(typeof(Decimal).GetMethod("op_Explicit", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.HoursWriteHours(AValue : TimeSpan, AHours : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanHoursWriteHoursNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromHours((double)(decimal)argument2.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromHours", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.DaysReadDays(AValue : TimeSpan) : Decimal;</remarks>
	public class SystemTimeSpanDaysReadDaysNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return (decimal)((TimeSpan)argument.AsTimeSpan).TotalDays;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_TotalDays", new Type[0]));
			m.IL.Call(typeof(Decimal).GetMethod("op_Explicit", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.DaysWriteDays(AValue : TimeSpan, ADays : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanDaysWriteDaysNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return TimeSpan.FromDays((double)(decimal)argument2.AsDecimal);
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.Call(typeof(TimeSpan).GetMethod("FromDays", new[] { typeof(double) }));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanReadDay(AValue : TimeSpan) : Integer;</remarks>
	public class SystemTimeSpanTimeSpanReadDayNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((TimeSpan)argument.AsTimeSpan).Days;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Days", new Type[0]));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanWriteDay(AValue : TimeSpan, ADay : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanWriteDayNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (int)argument2.AsInt32);
		}

		public static TimeSpan StaticExecute(TimeSpan timeSpan, int day)
		{
			return new TimeSpan
				(
					timeSpan.Ticks +
						(
							(day - timeSpan.Days) *
							TimeSpan.TicksPerDay
						)
				);
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanReadHour(AValue : TimeSpan) : Integer;</remarks>
	public class SystemTimeSpanTimeSpanReadHourNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((TimeSpan)argument.AsTimeSpan).Hours;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Hours", new Type[0]));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanWriteHour(AValue : TimeSpan, AHour : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanWriteHourNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (int)argument2.AsInt32);
		}

		public static TimeSpan StaticExecute(TimeSpan timeSpan, int hour)
		{
			return new TimeSpan
				(
					timeSpan.Ticks +
						(
							(hour - timeSpan.Hours) *
							TimeSpan.TicksPerHour
						)
				);
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanReadMinute(AValue : TimeSpan) : Integer;</remarks>
	public class SystemTimeSpanTimeSpanReadMinuteNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((TimeSpan)argument.AsTimeSpan).Minutes;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Minutes", new Type[0]));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanWriteMinute(AValue : TimeSpan, AMinute : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanWriteMinuteNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (int)argument2.AsInt32);
		}

		public static TimeSpan StaticExecute(TimeSpan timeSpan, int minute)
		{
			return new TimeSpan
				(
					timeSpan.Ticks +
						(
							(minute - timeSpan.Minutes) *
							TimeSpan.TicksPerMinute
						)
				);
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanReadSecond(AValue : TimeSpan) : Integer;</remarks>
	public class SystemTimeSpanTimeSpanReadSecondNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((TimeSpan)argument.AsTimeSpan).Seconds;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Seconds", new Type[0]));
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanWriteSecond(AValue : TimeSpan, ASecond : Integer) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanWriteSecondNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (int)argument2.AsInt32);
		}

		public static TimeSpan StaticExecute(TimeSpan timeSpan, int second)
		{
			return new TimeSpan
				(
					timeSpan.Ticks +
						(
							(second - timeSpan.Seconds) *
							TimeSpan.TicksPerSecond
						)
				);
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanReadMillisecond(AValue : TimeSpan) : Decimal;</remarks>
	public class SystemTimeSpanTimeSpanReadMillisecondNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument.AsTimeSpan);
		}

		public static decimal StaticExecute(TimeSpan argument1)
		{
			return argument1.Ticks % TimeSpan.TicksPerSecond / (decimal)TimeSpan.TicksPerMillisecond;
		}
	}

	/// <remarks>operator System.TimeSpan.TimeSpanWriteMillisecond(AValue : TimeSpan, AMillisecond : Decimal) : TimeSpan;</remarks>
	public class SystemTimeSpanTimeSpanWriteMillisecondNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (decimal)argument2.AsDecimal);
		}

		public static TimeSpan StaticExecute(TimeSpan timeSpan, decimal millisecond)
		{
			return new TimeSpan
				(
					(long)
					(
						(timeSpan.Ticks / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond) +
						millisecond * TimeSpan.TicksPerMillisecond
					)
				);
		}
	}

	// DateTime Selectors
	/// <remarks>operator System.DateTime.Ticks(ATicks : Long) : DateTime;</remarks>
	public class SystemDateTimeTicksSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((long)argument.AsInt64);
		}

		public static DateTime StaticExecute(long ticks)
		{
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator System.DateTime.DateTime(AYears : Integer, AMonths : Integer, ADays : Integer, AHours : Integer, AMinutes : Integer, ASeconds : Integer, AMilliseconds : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if 
			(
				(arguments[0].IsNull) ||
				(arguments[1].IsNull) ||
				(arguments[2].IsNull) ||
				(arguments[3].IsNull) ||
				(arguments[4].IsNull) ||
				(arguments[5].IsNull) ||
				(arguments[6].IsNull)
			)
				return null;
			else
			#endif
				return 
					new DateTime
					(
						(int)arguments[0].AsInt32,
						(int)arguments[1].AsInt32,
						(int)arguments[2].AsInt32,
						(int)arguments[3].AsInt32,
						(int)arguments[4].AsInt32,
						(int)arguments[5].AsInt32,
						(int)arguments[6].AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.NewObject(typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}

	/// <remarks>operator System.DateTime.DateTime(AYears : Integer, AMonths : Integer, ADays : Integer, AHours : Integer, AMinutes : Integer, ASeconds : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeSecondsSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if 
			(
				(arguments[0].IsNull) ||
				(arguments[1].IsNull) ||
				(arguments[2].IsNull) ||
				(arguments[3].IsNull) ||
				(arguments[4].IsNull) ||
				(arguments[5].IsNull)
			)
				return null;
			else
			#endif
				return 
					new DateTime
					(
						(int)arguments[0].AsInt32,
						(int)arguments[1].AsInt32,
						(int)arguments[2].AsInt32,
						(int)arguments[3].AsInt32,
						(int)arguments[4].AsInt32,
						(int)arguments[5].AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.NewObject(typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}
	
	/// <remarks>operator System.DateTime.DateTime(AYears : Integer, AMonths : Integer, ADays : Integer, AHours : Integer, AMinutes : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeMinutesSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if 
			(
				(arguments[0].IsNull) ||
				(arguments[1].IsNull) ||
				(arguments[2].IsNull) ||
				(arguments[3].IsNull) ||
				(arguments[4].IsNull)
			)
				return null;
			else
			#endif
				return 
					new DateTime
					(
						(int)arguments[0].AsInt32,
						(int)arguments[1].AsInt32,
						(int)arguments[2].AsInt32,
						(int)arguments[3].AsInt32,
						(int)arguments[4].AsInt32,
						0,
						0
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant(0);
			m.IL.LoadConstant(0);
			m.IL.NewObject(typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}
	
	/// <remarks>operator System.DateTime.DateTime(AYears : Integer, AMonths : Integer, ADays : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeDaysSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if 
			(
				(arguments[0].IsNull) ||
				(arguments[1].IsNull) ||
				(arguments[2].IsNull)
			)
				return null;
			else
			#endif
				return 
					new DateTime
					(
						(int)arguments[0].AsInt32,
						(int)arguments[1].AsInt32,
						(int)arguments[2].AsInt32
					);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.NewObject(typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int) }));
		}
	}

	// Explicit Cast Operators
	/// <remarks>operator System.DateTime.DateTime(ATimeSpan : TimeSpan) : DateTime;</remarks>
	public class SystemDateTimeDateTimeNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument.AsTimeSpan);
		}

		public static DateTime StaticExecute(TimeSpan timeSpan)
		{
			long ticks = timeSpan.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	// DateTime Accessors
	/// <remarks>operator System.DateTime.TicksReadTicks(AValue : DateTime) : Long;</remarks>
	public class SystemDateTimeTicksReadTicksNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Ticks;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Ticks", new Type[0]));
		}
	}

	/// <remarks>operator System.DateTime.TicksWriteTicks(AValue : DateTime, ATicks : Long) : DateTime;</remarks>
	public class SystemDateTimeTicksWriteTicksNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return StaticExecute((long)argument2.AsInt64);
		}

		public static DateTime StaticExecute(long ticks)
		{
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			EmitCallStaticExecute(m);
		}
	}

	/// <remarks>operator System.DateTime.DateTimeReadYear(AValue : DateTime) : Integer;</remarks>
	public class SystemDateTimeDateTimeReadYearNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Year;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Year", new Type[0]));
		}
	}

	/// <remarks>operator System.DateTime.DateTimeWriteYear(AValue : DateTime, AYear : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeWriteYearNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime dateTime, int year)
		{
			return new DateTime
				(
					year,
					dateTime.Month,
					dateTime.Day
				).AddTicks(dateTime.TimeOfDay.Ticks);
		}
	}

	/// <remarks>operator System.DateTime.DateTimeReadMonth(AValue : DateTime) : Integer;</remarks>
	public class SystemDateTimeDateTimeReadMonthNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Month;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Month", new Type[0]));
		}
	}

	/// <remarks>operator System.DateTime.DateTimeWriteMonth(AValue : DateTime, AMonth : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeWriteMonthNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime dateTime, int month)
		{
			return new DateTime
				(
					dateTime.Year,
					month,
					dateTime.Day
				).AddTicks(dateTime.TimeOfDay.Ticks);
		}
	}

	/// <remarks>operator System.DateTime.DateTimeReadDay(AValue : DateTime) : Integer;</remarks>
	public class SystemDateTimeDateTimeReadDayNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Day;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Day", new Type[0]));
		}
	}

	/// <remarks>operator System.DateTime.DateTimeWriteDay(AValue : DateTime, ADay : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeWriteDayNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime dateTime, int day)
		{
			return new DateTime
				(
					dateTime.Year,
					dateTime.Month,
					day
				).AddTicks(dateTime.TimeOfDay.Ticks);
		}
	}

	/// <remarks>operator System.DateTime.DateTimeReadHour(AValue : DateTime) : Integer;</remarks>
	public class SystemDateTimeDateTimeReadHourNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Hour;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Hour", new Type[0]));
		}
	}

	/// <remarks>operator System.DateTime.DateTimeWriteHour(AValue : DateTime, AHour : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeWriteHourNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime dateTime, int hour)
		{
			return new DateTime
				(
					dateTime.Ticks +
						(
							(hour - dateTime.Hour) *
							TimeSpan.TicksPerHour
						)
				);
		}
	}

	/// <remarks>operator System.DateTime.DateTimeReadMinute(AValue : DateTime) : Integer;</remarks>
	public class SystemDateTimeDateTimeReadMinuteNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Minute;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Minute", new Type[0]));
		}
	}

	/// <remarks>operator System.DateTime.DateTimeWriteMinute(AValue : DateTime, AMinute : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeWriteMinuteNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime dateTime, int minute)
		{
			return new DateTime
				(
					dateTime.Ticks +
						(
							(minute - dateTime.Minute) *
							TimeSpan.TicksPerMinute
						)
				);
		}
	}

	/// <remarks>operator System.DateTime.DateTimeReadSecond(AValue : DateTime) : Integer;</remarks>
	public class SystemDateTimeDateTimeReadSecondNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Second;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Second", new Type[0]));
		}
	}

	/// <remarks>operator System.DateTime.DateTimeWriteSecond(AValue : DateTime, ASecond : Integer) : DateTime;</remarks>
	public class SystemDateTimeDateTimeWriteSecondNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime dateTime, int second)
		{
			return new DateTime
				(
					dateTime.Ticks +
						(
							(second - dateTime.Second) *
							TimeSpan.TicksPerSecond
						)
				);
		}
	}

	/// <remarks>operator System.DateTime.DateTimeReadMillisecond(AValue : DateTime) : Decimal;</remarks>
	public class SystemDateTimeDateTimeReadMillisecondNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument.AsDateTime);
		}

		public static decimal StaticExecute(DateTime dateTime)
		{
			return dateTime.Ticks % TimeSpan.TicksPerSecond / (decimal)TimeSpan.TicksPerMillisecond;
		}
	}

	/// <remarks>operator System.DateTime.DateTimeWriteMillisecond(AValue : DateTime, AMillisecond : Decimal) : DateTime;</remarks>
	public class SystemDateTimeDateTimeWriteMillisecondNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return ExecuteStatic((DateTime)argument1.AsDateTime, (decimal)argument2.AsDecimal);
		}

		public static DateTime ExecuteStatic(DateTime dateTime, decimal millisecond)
		{
			return new DateTime
				(
					(dateTime.Ticks / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond) +
					(long)(millisecond * TimeSpan.TicksPerMillisecond)
				);
		}
	}

	/// <remarks>operator System.Date.Ticks(ATicks : Long) : Date;</remarks>
	public class SystemDateTicksSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((long)argument.AsInt64);
		}

		public static DateTime StaticExecute(long ticks)
		{
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerDay));
		}
	}

	/// <remarks>operator System.Date.TicksReadTicks(AValue : Date) : Long;</remarks>
	public class SystemDateTicksReadTicksNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Ticks;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Ticks", new Type[0]));
		}
	}

	/// <remarks>operator System.Date.TicksWriteTicks(AValue : Date, ATicks : Long) : Date;</remarks>
	public class SystemDateTicksWriteTicksNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return StaticExecute((long)argument2.AsInt64);
		}

		public static DateTime StaticExecute(long ticks)
		{
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerDay));
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			EmitCallStaticExecute(m);
		}
	}

	/// <remarks>operator System.Time.Ticks(ATicks : Long) : Time;</remarks>
	public class SystemTimeTicksSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((long)argument.AsInt64);
		}

		public static DateTime StaticExecute(long ticks)
		{
			long timeTicks = ticks % TimeSpan.TicksPerDay;
			return new DateTime(timeTicks - (timeTicks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator System.Time.Time(AHours : Integer, AMinutes : Integer, ASeconds : Integer, AMilliseconds : Decimal) : Time;</remarks>
	public class SystemTimeTimeMillisecondsSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if 
			(
				(arguments[0].IsNull) ||
				(arguments[1].IsNull) ||
				(arguments[2].IsNull) ||
				(arguments[3].IsNull)
			)
				return null;
			else
			#endif
				return 
					new DateTime
					(
						1,
						1,
						1,
						(int)arguments[0].AsInt32,
						(int)arguments[1].AsInt32,
						(int)arguments[2].AsInt32
					).Add(TimeSpan.FromTicks((long)(TimeSpan.TicksPerMillisecond * (double)(decimal)arguments[3].AsDecimal)));
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant(1);
			m.IL.LoadConstant(1);
			m.IL.LoadConstant(1);
			m.IL.LoadLocal(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.LoadLocal(arguments[2]);
			m.IL.NewObject(typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }));
			m.NativeToAddress(typeof(DateTime));
			m.IL.LoadLocal(arguments[3]);
			m.IL.Call(MethodInfoStatics.DecimalToDoubleConversion);
			m.IL.LoadConstant((double)TimeSpan.TicksPerMillisecond);
			m.IL.Multiply();
			m.IL.Convert<long>();
			m.IL.Call(typeof(TimeSpan).GetMethod("FromTicks", new[] { typeof(long) }));
			m.IL.Call(typeof(DateTime).GetMethod("Add", new[] { typeof(TimeSpan) }));
		}
	}

	/// <remarks>operator System.Time.Time(AHours : Integer, AMinutes : Integer, ASeconds : Integer) : Time;</remarks>
	public class SystemTimeTimeSecondsSelectorNode : TernaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2, TaggedValue argument3)
		{
			#if NILPROPOGATION
			if 
			(
				(argument1.IsNull) ||
				(argument2.IsNull) ||
				(argument3.IsNull)
			)
				return null;
			else
			#endif
				return 
					new DateTime
					(
						1,
						1,
						1,
						(int)argument1.AsInt32,
						(int)argument2.AsInt32,
						(int)argument3.AsInt32,
						0
					);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant(1);
			m.IL.LoadConstant(1);
			m.IL.LoadConstant(1);
			m.IL.LoadLocal(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.LoadLocal(arguments[2]);
			m.IL.LoadConstant(0);
			m.IL.NewObject(typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}

	/// <remarks>operator System.Time.Time(AHours : Integer, AMinutes : Integer) : Time;</remarks>
	public class SystemTimeTimeMinutesSelectorNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if 
			(
				(argument1.IsNull) ||
				(argument2.IsNull)
			)
				return null;
			else
			#endif
				return 
					new DateTime
					(
						1,
						1,
						1,
						(int)argument1.AsInt32,
						(int)argument2.AsInt32,
						0,
						0
					);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadConstant(1);
			m.IL.LoadConstant(1);
			m.IL.LoadConstant(1);
			m.IL.LoadLocal(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.LoadConstant(0);
			m.IL.LoadConstant(0);
			m.IL.NewObject(typeof(DateTime).GetConstructor(new[] { typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int), typeof(int) }));
		}
	}

	// Time Accessors
	/// <remarks>operator System.Time.TicksReadTicks(AValue : Time) : Long;</remarks>
	public class SystemTimeTicksReadTicksNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Ticks;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Ticks", new Type[0]));
		}
	}

	/// <remarks>operator System.Time.TicksWriteTicks(AValue : Time, ATicks : Long) : Time;</remarks>
	public class SystemTimeTicksWriteTicksNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			else
			#endif
				return StaticExecute((long)argument2.AsInt64);
		}

		public static DateTime StaticExecute(long ticks)
		{
			long timeTicks = ticks % TimeSpan.TicksPerDay;
			return new DateTime(timeTicks - (timeTicks % TimeSpan.TicksPerSecond));
		}

		public override bool CanEmitIL => true;

		protected override bool ShouldIgnoreArgument(PlanNode node)
		{
			return node == Nodes[0];
		}

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			EmitCallStaticExecute(m);
		}
	}

	/// <remarks>operator System.Time.TimeReadHour(AValue : Time) : Integer;</remarks>
	public class SystemTimeTimeReadHourNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Hour;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Hour", new Type[0]));
		}
	}

	/// <remarks>operator System.Time.TimeWriteHour(AValue : Time, AHour : Integer) : Time;</remarks>
	public class SystemTimeTimeWriteHourNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime time, int hour)
		{
			return new DateTime
				(
					time.Ticks +
						(
							(hour - time.Hour) *
							TimeSpan.TicksPerHour
						)
				);
		}
	}

	/// <remarks>operator System.Time.TimeReadMinute(AValue : Time) : Integer;</remarks>
	public class SystemTimeTimeReadMinuteNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Minute;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Minute", new Type[0]));
		}
	}

	/// <remarks>operator System.Time.TimeWriteMinute(AValue : Time, AMinute : Integer) : Time;</remarks>
	public class SystemTimeTimeWriteMinuteNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime time, int minute)
		{
			return new DateTime
				(
					time.Ticks +
						(
							(minute - time.Minute) *
							TimeSpan.TicksPerMinute
						)
				);
		}
	}

	/// <remarks>operator System.Time.TimeReadSecond(AValue : Time) : Integer;</remarks>
	public class SystemTimeTimeReadSecondNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Second;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Second", new Type[0]));
		}
	}

	/// <remarks>operator System.Time.TimeWriteSecond(AValue : Time, ASecond : Integer) : Time;</remarks>
	public class SystemTimeTimeWriteSecondNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (int)argument2.AsInt32);
		}

		public static DateTime StaticExecute(DateTime time, int second)
		{
			return new DateTime
				(
					time.Ticks +
						(
							(second - time.Second) *
							TimeSpan.TicksPerSecond
						)
				);
		}
	}

	/// <remarks>operator System.Time.TimeReadMillisecond(AValue : Time) : Decimal;</remarks>
	public class SystemTimeTimeReadMillisecondNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument.AsDateTime);
		}

		public static decimal StaticExecute(DateTime time)
		{
			return time.Ticks % TimeSpan.TicksPerSecond / (decimal)TimeSpan.TicksPerMillisecond;
		}
	}

	/// <remarks>operator System.Time.TimeWriteMillisecond(AValue : Time, AMillisecond : Decimal) : Time;</remarks>
	public class SystemTimeTimeWriteMillisecondNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (decimal)argument2.AsDecimal);
		}

		public static DateTime StaticExecute(DateTime time, decimal millisecond)
		{
			return new DateTime
				(
					(time.Ticks / TimeSpan.TicksPerSecond * TimeSpan.TicksPerSecond) +
					(long)(millisecond * TimeSpan.TicksPerMillisecond)
				);
		}
	}

	// Conversions		
	/// <remarks>operator ToTimeSpan(AString : String) : TimeSpan;</remarks>
	public class StringToTimeSpanNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return TimeSpanAsStringSelectorNode.StringToTimeSpan((String)argument.AsString);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpanAsStringSelectorNode).GetMethod("StringToTimeSpan", new[] { typeof(string) }));
		}
	}

	/// <remarks>operator ToDateTime(AString : string) : DateTime;</remarks>
	public class StringToDateTimeNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((String)argument.AsString);
		}

		public static DateTime StaticExecute(string ticksString)
		{
			long ticks = DateTime.Parse(ticksString).Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator ToDate(AString : string) : Date;</remarks>
	public class StringToDateNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return DateTime.Parse((string)argument.AsString).Date;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("Parse", new[] { typeof(string) }));
			var dateTimeLocal = m.StoreLocal(typeof(DateTime));
			m.IL.LoadLocalAddress(dateTimeLocal);
			m.IL.Call(typeof(DateTime).GetMethod("get_Date", new Type[0]));
		}
	}

	/// <remarks>operator ToTime(AString : string) : Time;</remarks>
	public class StringToTimeNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((String)argument.AsString);
		}

		public static DateTime StaticExecute(string argument1)
		{
			// TODO: the following isn't globalization-proof; should not depend on locale-specific date formatting
			long ticks = DateTime.Parse("1/1/0001 " + argument1).Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator ToString(ATimeSpan : TimeSpan) : String;</remarks>
	public class TimeSpanToStringNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return TimeSpanAsStringSelectorNode.TimeSpanToString((TimeSpan)argument.AsTimeSpan);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpanAsStringSelectorNode).GetMethod("TimeSpanToString", new[] { typeof(TimeSpan) }));
		}
	}

	/// <remarks>operator ToString(ADateTime : DateTime) : String;</remarks>
	public class DateTimeToStringNode : UnaryInstructionNode
	{
		private const string FormatString = "G";

		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).ToString(FormatString);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.LoadConstant(FormatString);
			m.IL.Call(typeof(DateTime).GetMethod("ToString", new[] { typeof(string) }));
		}
	}

	/// <remarks>operator ToString(ATime : Time) : String;</remarks>
	public class TimeToStringNode : UnaryInstructionNode
	{
		private const string FormatString = "T";

		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).ToString(FormatString);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.LoadConstant(FormatString);
			m.IL.Call(typeof(DateTime).GetMethod("ToString", new[] { typeof(string) }));
		}
	}

	/// <remarks>operator ToString(ADate : Date) : String;</remarks>
	public class DateToStringNode : UnaryInstructionNode
	{
		private const string FormatString = "d";

		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).ToString(FormatString);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.LoadConstant(FormatString);
			m.IL.Call(typeof(DateTime).GetMethod("ToString", new[] { typeof(string) }));
		}
	}

	/// <remarks>operator DatePart(ADateTime : DateTime) : DateTime;</remarks>
	public class DatePartNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).Date;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Date", new Type[0]));
		}
	}

	/// <remarks>operator TimePart(ADateTime : DateTime) : DateTime;</remarks>
	public class TimePartNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument.AsDateTime);
		}

		public static DateTime StaticExecute(DateTime argument1)
		{
			return new DateTime(argument1.TimeOfDay.Ticks);
		}
	}

	// Miscellaneous
	/// <remarks>operator DateTime() : DateTime;</remarks>
	public class DateTimeNode : NilaryInstructionNode
	{
		public override TaggedValue NilaryInternalExecute(Program program)
		{
			return StaticExecute(program);
		}

		public static DateTime StaticExecute(Program program)
		{
			long ticks;
			if (program.ServerProcess.InTransaction)
				ticks = program.ServerProcess.RootTransaction.StartTime.Ticks;
			else
				ticks = DateTime.Now.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}

		public override bool CanEmitIL => true;

		public override bool RequiresProgramArgument => true;
	}

	/// <remarks>operator ActualDateTime() : DateTime;</remarks>
	public class ActualDateTimeNode : NilaryInstructionNode
	{
		public override TaggedValue NilaryInternalExecute(Program program)
		{
			return StaticExecute();
		}

		public static DateTime StaticExecute()
		{
			long ticks = DateTime.Now.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator Date() : Date;</remarks>
	public class DateNode : NilaryInstructionNode
	{
		public override TaggedValue NilaryInternalExecute(Program program)
		{
			return StaticExecute(program);
		}

		public static DateTime StaticExecute(Program program)
		{
			if (program.ServerProcess.InTransaction)
				return program.ServerProcess.RootTransaction.StartTime.Date;
			else
				return DateTime.Today;
		}

		public override bool CanEmitIL => true;

		public override bool RequiresProgramArgument => true;
	}

	/// <remarks>operator ActualDate() : Date;</remarks>
	public class ActualDateNode : NilaryInstructionNode
	{
		public override TaggedValue NilaryInternalExecute(Program program)
		{
			return DateTime.Today;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("get_Today", new Type[0]));
		}
	}

	/// <remarks>operator Time() : Time; </remarks>
	public class TimeNode : NilaryInstructionNode
	{
		public override TaggedValue NilaryInternalExecute(Program program)
		{
			return StaticExecute(program);
		}

		public static DateTime StaticExecute(Program program)
		{
			long ticks;
			if (program.ServerProcess.InTransaction)
				ticks = program.ServerProcess.RootTransaction.StartTime.TimeOfDay.Ticks;
			else
				ticks = DateTime.Now.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}

		public override bool CanEmitIL => true;

		public override bool RequiresProgramArgument => true;
	}

	/// <remarks>operator ActualTime() : Time; </remarks>
	public class ActualTimeNode : NilaryInstructionNode
	{
		public override TaggedValue NilaryInternalExecute(Program program)
		{
			return StaticExecute();
		}

		public static DateTime StaticExecute()
		{
			long ticks = DateTime.Now.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator DayOfWeek(ADateTime : DateTime) : Integer;</remarks>
	public class DayOfWeekNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return (int)((DateTime)argument.AsDateTime).DayOfWeek;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_DayOfWeek", new Type[0]));
		}
	}

	/// <remarks>operator DayOfYear(ADateTime : DateTime) : Integer;</remarks>
	public class DayOfYearNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument.AsDateTime).DayOfYear;
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_DayOfYear", new Type[0]));
		}
	}

	/// <remarks>operator DaysInMonth(AYear : Integer, AMonth : Integer) : Integer;</remarks>
	public class DaysInMonthNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return DateTime.DaysInMonth((int)argument1.AsInt32, (int)argument2.AsInt32);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("DaysInMonth", new[] { typeof(int), typeof(int) }));
		}
	}

	/// <remarks>operator IsLeapYear(AYear : Integer) : Boolean;</remarks>
	public class IsLeapYearNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return DateTime.IsLeapYear((int)argument.AsInt32);
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("IsLeapYear", new[] { typeof(int) }));
		}
	}

	/// <remarks>operator Duration(ATimeSpan : TimeSpan) : TimeSpan;</remarks>
	public class DurationNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return ((TimeSpan)argument.AsTimeSpan).Duration();
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Duration", new Type[0]));
		}
	}

	/// <remarks>operator AddMonths(ADateTime : DateTime, AMonths : integer) : DateTime;</remarks>
	public class DateTimeAddMonthsNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument1.AsDateTime).AddMonths((int)argument2.AsInt32);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.Call(typeof(DateTime).GetMethod("AddMonths", new[] { typeof(int) }));
		}
	}

	/// <remarks>operator MonthsBetween(AStartDateTime : DateTime, AEndDateTime : DateTime) : Integer;</remarks>
	public class DateTimeMonthsBetweenNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (DateTime)argument2.AsDateTime);
		}

		public static int StaticExecute(DateTime startDate, DateTime endDate)
		{
			return ((endDate.Year - startDate.Year) * 12) + (endDate.Month - startDate.Month);
		}
	}

	/// <remarks>operator AddYears(ADateTime : DateTime, AYears : integer) : DateTime;</remarks>
	public class DateTimeAddYearsNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument1.AsDateTime).AddYears((int)argument2.AsInt32);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.Call(typeof(DateTime).GetMethod("AddYears", new[] { typeof(int) }));
		}
	}

	/// <remarks>operator YearsBetween(AStartDateTime : DateTime, AEndDateTime : DateTime) : Integer;</remarks>
	public class DateTimeYearsBetweenNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
			{
				DateTime startDate = (DateTime)argument1.AsDateTime;
				DateTime endDate = (DateTime)argument2.AsDateTime;
				return (endDate.Year - startDate.Year);
			}
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[1]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Year", new Type[0]));
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Year", new Type[0]));
			m.IL.Subtract();
		}
	}

	/// <remarks>operator AddMonths(ADate : Date, AMonths : integer) : Date;</remarks>
	public class DateAddMonthsNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument1.AsDateTime).AddMonths((int)argument2.AsInt32);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.Call(typeof(DateTime).GetMethod("AddMonths", new[] { typeof(int) }));
		}
	}

	/// <remarks>operator AddYears(ADate : Date, AYears : integer) : Date;</remarks>
	public class DateAddYearsNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return ((DateTime)argument1.AsDateTime).AddYears((int)argument2.AsInt32);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.LoadLocal(arguments[1]);
			m.IL.Call(typeof(DateTime).GetMethod("AddYears", new[] { typeof(int) }));
		}
	}

	// Arithmetic		
	/// <remarks>operator iNegate(AValue : TimeSpan) : TimeSpan;</remarks>
	public class TimeSpanNegateNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if ((argument.IsNull))
				return null;
			else
			#endif
				return -(TimeSpan)argument.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_UnaryNegation", new[] { typeof(TimeSpan) }));
		}
	}

	/// <remarks>operator iAddition(ALeftValue : TimeSpan, ARightValue : TimeSpan) : TimeSpan;</remarks>
	public class TimeSpanAdditionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan + (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_Addition", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	/// <remarks>operator iAddition(ALeftValue : DateTime, ARightValue : TimeSpan) : DateTime;</remarks>
	public class DateTimeTimeSpanAdditionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (TimeSpan)argument2.AsTimeSpan);
		}

		public static DateTime StaticExecute(DateTime dateTime, TimeSpan timeSpan)
		{
			long ticks = dateTime.Ticks + timeSpan.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator iAddition(ALeftValue : Date, ARightValue : TimeSpan) : Date;</remarks>
	public class DateTimeSpanAdditionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (TimeSpan)argument2.AsTimeSpan);
		}

		public static DateTime StaticExecute(DateTime dateTime, TimeSpan timeSpan)
		{
			long ticks = dateTime.Ticks + timeSpan.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerDay));
		}
	}

	/// <remarks>operator iAddition(ALeftValue : Time, ARightValue : TimeSpan) : DateTime;</remarks>
	public class TimeTimeSpanAdditionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (TimeSpan)argument2.AsTimeSpan);
		}

		public static DateTime StaticExecute(DateTime time, TimeSpan timeSpan)
		{
			long ticks = (time.Ticks + timeSpan.Ticks) % TimeSpan.TicksPerDay;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator iSubtraction(ALeftValue : TimeSpan, ARightValue : TimeSpan) : TimeSpan;</remarks>
	public class TimeSpanSubtractionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan - (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_Subtraction", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	/// <remarks>operator iSubtraction(ALeftValue : DateTime, ARightValue : DateTime) : TimeSpan;</remarks>
	public class DateTimeSubtractionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return new TimeSpan(((DateTime)argument1.AsDateTime).Ticks - ((DateTime)argument2.AsDateTime).Ticks);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			SubtractDateTimes(m, arguments);
		}

		public static void SubtractDateTimes(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Ticks", new Type[0]));
			m.IL.LoadLocalAddress(arguments[1]);
			m.IL.Call(typeof(DateTime).GetMethod("get_Ticks", new Type[0]));
			m.IL.Subtract();
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(long) }));
		}
	}

	/// <remarks>operator iSubtraction(ALeftValue : Date, ARightValue : Date) : TimeSpan;</remarks>
	public class DateSubtractionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return new TimeSpan(((DateTime)argument1.AsDateTime).Ticks - ((DateTime)argument2.AsDateTime).Ticks);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			DateTimeSubtractionNode.SubtractDateTimes(m, arguments);
		}
	}

	/// <remarks>operator iSubtraction(ALeftValue : Time, ARightValue : Time) : TimeSpan;</remarks>
	public class TimeSubtractionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return new TimeSpan(((DateTime)argument1.AsDateTime).Ticks - ((DateTime)argument2.AsDateTime).Ticks);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			DateTimeSubtractionNode.SubtractDateTimes(m, arguments);
		}
	}

	/// <remarks>operator iSubtraction(ALeftValue : DateTime, ARightValue : TimeSpan) : DateTime;</remarks>
	public class DateTimeTimeSpanSubtractionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (TimeSpan)argument2.AsTimeSpan);
		}

		public static DateTime StaticExecute(DateTime dateTime, TimeSpan timeSpan)
		{
			long ticks = dateTime.Ticks - timeSpan.Ticks;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator iSubtraction(ALeftValue : Date, ARightValue : TimeSpan) : Date;</remarks>
	public class DateTimeSpanSubtractionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
			{
				long ticks = ((DateTime)argument1.AsDateTime).Ticks - ((TimeSpan)argument2.AsTimeSpan).Ticks;
				return new DateTime(ticks - (ticks % TimeSpan.TicksPerDay));
			}
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTimeTimeSpanSubtractionNode).GetMethod("StaticExecute"));
		}
	}

	/// <remarks>operator iSubtraction(ALeftValue : Time, ARightValue : TimeSpan) : DateTime;</remarks>
	public class TimeTimeSpanSubtractionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((DateTime)argument1.AsDateTime, (TimeSpan)argument2.AsTimeSpan);
		}

		public static DateTime StaticExecute(DateTime time, TimeSpan timeSpan)
		{
			long ticks = ((time.Ticks + TimeSpan.TicksPerDay) - (timeSpan.Ticks % TimeSpan.TicksPerDay)) % TimeSpan.TicksPerDay;
			return new DateTime(ticks - (ticks % TimeSpan.TicksPerSecond));
		}
	}

	/// <remarks>operator iMultiplication(ALeftValue : TimeSpan, ARightValue : Integer) : TimeSpan;</remarks>
	public class TimeSpanIntegerMultiplicationNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return new TimeSpan(((TimeSpan)argument1.AsTimeSpan).Ticks * (int)argument2.AsInt32);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Ticks", new Type[0]));
			m.IL.LoadLocal(arguments[1]);
			m.IL.Convert<long>();
			m.IL.Multiply();
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(long) }));
		}
	}

	/// <remarks>operator iMultiplication(ALeftValue : Integer, ARightValue : TimeSpan) : DateTime;</remarks>
	public class IntegerTimeSpanMultiplicationNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return new TimeSpan((int)argument1.AsInt32 * ((TimeSpan)argument2.AsTimeSpan).Ticks);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocal(arguments[0]);
			m.IL.Convert<long>();
			m.IL.LoadLocalAddress(arguments[1]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Ticks", new Type[0]));
			m.IL.Multiply();
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(long) }));
		}
	}

	/// <remarks>operator iMultiplication(ALeftValue : TimeSpan, ARightValue : Decimal) : TimeSpan;</remarks>
	public class TimeSpanDecimalMultiplicationNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (decimal)argument2.AsDecimal);
		}

		public static TimeSpan StaticExecute(TimeSpan timeSpan, decimal factor)
		{
			return new TimeSpan(Convert.ToInt64(timeSpan.Ticks * factor));
		}
	}

	/// <remarks>operator iMultiplication(ALeftValue : Decimal, ARightValue : TimeSpan) : DateTime;</remarks>
	public class DecimalTimeSpanMultiplicationNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((decimal)argument1.AsDecimal, (TimeSpan)argument2.AsTimeSpan);
		}

		public static TimeSpan StaticExecute(decimal factor, TimeSpan timeSpan)
		{
			return new TimeSpan(Convert.ToInt64(factor * timeSpan.Ticks));
		}
	}

	/// <remarks>operator iDivision(ALeftValue : TimeSpan, ARightValue : Integer) : TimeSpan;</remarks>
	public class TimeSpanIntegerDivisionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return new TimeSpan(((TimeSpan)argument1.AsTimeSpan).Ticks / (int)argument2.AsInt32);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocalAddress(arguments[0]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Ticks", new Type[0]));
			m.IL.LoadLocal(arguments[1]);
			m.IL.Convert<long>();
			m.IL.Divide();
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(long) }));
		}
	}

	/// <remarks>operator iDivision(ALeftValue : Integer, ARightValue : TimeSpan) : TimeSpan;</remarks>
	public class IntegerTimeSpanDivisionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return new TimeSpan((int)argument1.AsInt32 / ((TimeSpan)argument2.AsTimeSpan).Ticks);
		}

		public override bool CanEmitIL => true;

		public override ArgumentEmissionStyle ArgumentEmissionStyle => ArgumentEmissionStyle.NativeInLocals;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.LoadLocal(arguments[0]);
			m.IL.Convert<long>();
			m.IL.LoadLocalAddress(arguments[1]);
			m.IL.Call(typeof(TimeSpan).GetMethod("get_Ticks", new Type[0]));
			m.IL.Divide();
			m.IL.NewObject(typeof(TimeSpan).GetConstructor(new[] { typeof(long) }));
		}
	}

	/// <remarks>operator iDivision(ALeftValue : TimeSpan, ARightValue : Decimal) : TimeSpan;</remarks>
	public class TimeSpanDecimalDivisionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (decimal)argument2.AsDecimal);
		}

		public static TimeSpan StaticExecute(TimeSpan left, decimal right)
		{
			return new TimeSpan(Convert.ToInt64(left.Ticks / right));
		}
	}

	/// <remarks>operator iDivision(ALeftValue : Decimal, ARightValue : TimeSpan) : TimeSpan;</remarks>
	public class DecimalTimeSpanDivisionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((decimal)argument1.AsDecimal, (TimeSpan)argument2.AsTimeSpan);
		}

		public static TimeSpan StaticExecute(decimal left, TimeSpan right)
		{
			return new TimeSpan(Convert.ToInt64(left / right.Ticks));
		}
	}

	/// <remarks>operator iDivision(ALeftValue : TimeSpan, ARightValue : TimeSpan) : Decimal;</remarks>
	public class TimeSpanTimeSpanDivisionNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return StaticExecute((TimeSpan)argument1.AsTimeSpan, (TimeSpan)argument2.AsTimeSpan);
		}

		public static decimal StaticExecute(TimeSpan left, TimeSpan right)
		{
			return (decimal)left.Ticks / right.Ticks;
		}
	}

	/// <remarks>operator iEqual(ALeftValue : TimeSpan, ARightValue : TimeSpan) : Boolean;</remarks>
	public class TimeSpanEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan == (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_Equality", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	public class DateTimeEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime == (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_Equality", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class DateEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime == (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_Equality", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class TimeEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime == (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_Equality", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	/// <remarks>operator iNotEqual(ALeftValue : TimeSpan, ARightValue : TimeSpan) : Boolean;</remarks>
	public class TimeSpanNotEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan != (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_Inequality", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	public class DateTimeNotEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime != (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_Inequality", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class DateNotEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime != (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_Inequality", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class TimeNotEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime != (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_Inequality", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	/// <remarks>operator iGreater(ALeftValue : TimeSpan, ARightValue : TimeSpan) : Boolean;</remarks>
	public class TimeSpanGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan > (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_GreaterThan", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	public class DateTimeGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime > (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_GreaterThan", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class DateGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime > (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_GreaterThan", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class TimeGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime > (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_GreaterThan", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	/// <remarks>operator iInclusiveGreater(ALeftValue : TimeSpan, ARightValue : TimeSpan) : Boolean;</remarks>
	public class TimeSpanInclusiveGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan >= (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_GreaterThanOrEqual", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	public class DateTimeInclusiveGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime >= (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_GreaterThanOrEqual", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class DateInclusiveGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime >= (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_GreaterThanOrEqual", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class TimeInclusiveGreaterNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime >= (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_GreaterThanOrEqual", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	/// <remarks>operator iLess(ALeftValue : DateTime, ARightValue : DateTime) : Boolean;</remarks>
	public class DateTimeLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime < (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_LessThan", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	/// <remarks>operator iLess(ALeftValue : TimeSpan, ARightValue : TimeSpan) : Boolean;</remarks>
	public class TimeSpanLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan < (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_LessThan", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	public class DateLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime < (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_LessThan", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class TimeLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime < (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_LessThan", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	/// <remarks>operator iInclusiveLess(ALeftValue : TimeSpan, ARightValue : TimeSpan) : Boolean;</remarks>
	public class TimeSpanInclusiveLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (TimeSpan)argument1.AsTimeSpan <= (TimeSpan)argument2.AsTimeSpan;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(TimeSpan).GetMethod("op_LessThanOrEqual", new[] { typeof(TimeSpan), typeof(TimeSpan) }));
		}
	}

	public class DateTimeInclusiveLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime <= (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_LessThanOrEqual", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class DateInclusiveLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime <= (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_LessThanOrEqual", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class TimeInclusiveLessNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			else
			#endif
				return (DateTime)argument1.AsDateTime <= (DateTime)argument2.AsDateTime;
		}

		public override bool CanEmitIL => true;

		protected override void EmitInstructionOperation(NativeMethod m, Local[] arguments)
		{
			m.IL.Call(typeof(DateTime).GetMethod("op_LessThanOrEqual", new[] { typeof(DateTime), typeof(DateTime) }));
		}
	}

	public class TimeSpanInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class DateTimeInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class DateInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class TimeSpanSumAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				program.Stack[1] = 
					(program.Stack[1].IsNull) ? 
						(TimeSpan)program.Stack[0].AsTimeSpan : 
						((TimeSpan)program.Stack[1].AsTimeSpan + (TimeSpan)program.Stack[0].AsTimeSpan);
			return null;
		}
	}
	
	public class TimeSpanMinInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class DateTimeMinInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class TimeMinInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class DateMinInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class TimeSpanMinAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if ((program.Stack[1].IsNull) || ((TimeSpan)program.Stack[0].AsTimeSpan < (TimeSpan)program.Stack[1].AsTimeSpan))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}
    
	public class DateTimeMinAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if ((program.Stack[1].IsNull) || ((DateTime)program.Stack[0].AsDateTime < (DateTime)program.Stack[1].AsDateTime))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}

	public class TimeMinAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if ((program.Stack[1].IsNull) || ((DateTime)program.Stack[0].AsDateTime < (DateTime)program.Stack[1].AsDateTime))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}
    
	public class DateMinAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if (program.Stack[1].IsNull || ((DateTime)program.Stack[0].AsDateTime < (DateTime)program.Stack[1].AsDateTime))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}
    
	public class TimeSpanMaxInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class DateTimeMaxInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class TimeMaxInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class DateMaxInitializationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack[0] = null;
			return null;
		}

		public override bool CanEmitIL => true;

		public override void InternalEmitIL(NativeMethod m)
		{
			m.SetStackItem(0, () => m.IL.LoadNull());
			m.IL.LoadNull();
		}
	}

	public class TimeSpanMaxAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if ((program.Stack[1].IsNull) || ((TimeSpan)program.Stack[0].AsTimeSpan > (TimeSpan)program.Stack[1].AsTimeSpan))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}
    
	public class DateTimeMaxAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if ((program.Stack[1].IsNull) || ((DateTime)program.Stack[0].AsDateTime > (DateTime)program.Stack[1].AsDateTime))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}
    
	public class TimeMaxAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if ((program.Stack[1].IsNull) || ((DateTime)program.Stack[0].AsDateTime > (DateTime)program.Stack[1].AsDateTime))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}
    
	public class DateMaxAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
				if ((program.Stack[1].IsNull) || ((DateTime)program.Stack[0].AsDateTime > (DateTime)program.Stack[1].AsDateTime))
					program.Stack[1] = program.Stack[0];
			return null;
		}
	}
    
	public class TimeSpanAvgInitializationNode : PlanNode
	{
		protected override void InternalBindingTraversal(Plan plan, PlanNodeVisitor visitor)
		{
			plan.Symbols.Push(new Symbol("LCounter", plan.DataTypes.SystemInteger));
		}
		
		public override TaggedValue InternalExecute(Program program)
		{
			program.Stack.Push(0);
			program.Stack[1] = TimeSpan.Zero;
			return null;
		}
	}
	
	public class TimeSpanAvgAggregationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if (!program.Stack[0].IsNull)
			{
				program.Stack[1] = checked((int)program.Stack[1].AsInt32 + 1);
				program.Stack[2] = (TimeSpan)program.Stack[2].AsTimeSpan + (TimeSpan)program.Stack[0].AsTimeSpan;
			}
			return null;
		}
	}
    
	public class TimeSpanAvgFinalizationNode : PlanNode
	{
		public override TaggedValue InternalExecute(Program program)
		{
			if ((int)program.Stack[0].AsInt32 == 0)
				program.Stack[1] = null;
			else
				program.Stack[1] = new TimeSpan(((TimeSpan)program.Stack[1].AsTimeSpan).Ticks / (int)program.Stack[0].AsInt32);
			return null;
		}
	}
}
