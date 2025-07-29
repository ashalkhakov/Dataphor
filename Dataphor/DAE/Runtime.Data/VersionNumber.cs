/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
#define NILPROPOGATION

namespace Alphora.Dataphor.DAE.Runtime.Data
{
	using System;
	using System.IO;
	using System.Text;
	using System.Reflection;
	using System.Collections;
	using System.ComponentModel;
	
	using Alphora.Dataphor;
	using Alphora.Dataphor.DAE;
	using Alphora.Dataphor.DAE.Server;
	using Alphora.Dataphor.DAE.Streams;
	using Alphora.Dataphor.DAE.Runtime;
	using Alphora.Dataphor.DAE.Runtime.Instructions;
	using Schema = Alphora.Dataphor.DAE.Schema;
	using D4 = Alphora.Dataphor.DAE.Language.D4;
	using System.Reflection.Metadata;

	// VersionNumber scalar type host representation
	[TypeConverter(typeof(VersionNumberConverter))]
	public struct VersionNumber : ISpanFormattable
	{
		public const int CSizeOf = sizeof(int) * 4;
		
		public VersionNumber(int AMajor, int AMinor, int ARevision, int ABuild)
		{
			FMajor = -1;
			FMinor = -1;
			FRevision = -1;
			FBuild = -1;
			Major = AMajor;
			Minor = AMinor;
			Revision = ARevision;
			Build = ABuild;
		}
		
		private int FMajor;
		public int Major
		{
			get { return FMajor; }
			set 
			{ 
				if (value < -1)
					throw new RuntimeException(RuntimeException.Codes.InvalidVersionNumberComponent);
				FMajor = value; 
				if (FMajor == -1)
				{
					FMinor = -1;
					FRevision = -1;
					FBuild = -1;
				}
			}
		}
		
		private int FMinor;
		public int Minor
		{
			get { return FMinor; }
			set
			{
				if (value < -1)
					throw new RuntimeException(RuntimeException.Codes.InvalidVersionNumberComponent);
				if ((value > -1) && (FMajor == -1))
					throw new RuntimeException(RuntimeException.Codes.InvalidVersionNumber);
				FMinor = value;
				if (FMinor == -1)
				{
					FRevision = -1;
					FBuild = -1;
				}
			}
		}
		
		private int FRevision;
		public int Revision
		{
			get { return FRevision; }
			set
			{
				if (value < -1)
					throw new RuntimeException(RuntimeException.Codes.InvalidVersionNumberComponent);
				if ((value > -1) && (FMinor == -1))
					throw new RuntimeException(RuntimeException.Codes.InvalidVersionNumber);
				FRevision = value;
				if (FRevision == -1)
				{
					FBuild = -1;
				}
			}
		}
		
		private int FBuild;
		public int Build
		{
			get { return FBuild; }
			set
			{
				if (value < -1)
					throw new RuntimeException(RuntimeException.Codes.InvalidVersionNumberComponent);
				if ((value > -1) && (FRevision == -1))
					throw new RuntimeException(RuntimeException.Codes.InvalidVersionNumber);
				FBuild = value;
			}
		}

		public override bool Equals(object AObject)
		{
			return AObject is VersionNumber && (Compare(this, (VersionNumber)AObject) == 0);
		}
		
		public override int GetHashCode()
		{
			return FMajor ^ FMinor ^ FBuild ^ FRevision;
		}
		
		public override string ToString()
		{
			if (Build == -1)
				if (Revision == -1)
					if (Minor == -1)
						if (Major == -1)
							return "*";
						else
							return $"{Major}.*";
					else
						return $"{Major}.{Minor}.*";
				else
					return $"{Major}.{Minor}.{Revision}.*";
			else
				return $"{Major}.{Minor}.{Revision}.{Build}";
		}

		public string ToString(string format, IFormatProvider formatProvider) => ToString();

		public bool TryFormat(Span<char> destination, out int charsWritten, ReadOnlySpan<char> format, IFormatProvider provider)
		{
			if (Build == -1)
				if (Revision == -1)
					if (Minor == -1)
						if (Major == -1)
							return destination.TryWrite($"*", out charsWritten);
						else
							return destination.TryWrite($"{Major}.*", out charsWritten);
					else
						return destination.TryWrite($"{Major}.{Minor}.*", out charsWritten);
				else
					return destination.TryWrite($"{Major}.{Minor}.{Revision}.*", out charsWritten);
			else
				return destination.TryWrite($"{Major}.{Minor}.{Revision}.{Build}", out charsWritten);
		}

		public static VersionNumber Parse(ReadOnlySpan<char> AValue)
		{
			VersionNumber version = new VersionNumber(-1, -1, -1, -1);

			var dotCount = AValue.Count('.') + 1;
			if (dotCount > 4)
				throw new ConveyorException(ConveyorException.Codes.InvalidStringArgument);

			Span<Range> ranges = stackalloc Range[dotCount];
			int count = AValue.Split(ranges, '.', StringSplitOptions.None);

			for (int index = 0; index < count; index++)
			{
				var component = AValue[ranges[index]];

				switch (index)
				{
					case 0 :
						if (component.CompareTo("*", StringComparison.Ordinal) != 0)
							version.Major = Int32.Parse(component);
					break;
					
					case 1 :
						if (component.CompareTo("*", StringComparison.Ordinal) != 0)
							version.Minor = Int32.Parse(component);
					break;
					
					case 2 : 
						if (component.CompareTo("*", StringComparison.Ordinal) != 0)
							version.Revision = Int32.Parse(component);
					break;
					
					case 3 :
						if (component.CompareTo("*", StringComparison.Ordinal) != 0)
							version.Build = Int32.Parse(component);
					break;
					
					default : throw new ConveyorException(ConveyorException.Codes.InvalidStringArgument);
				}
			}
			return version;
		}
		
		public static int Compare(VersionNumber ALeftValue, VersionNumber ARightValue)
		{
			if (ALeftValue.Major == ARightValue.Major)
				if (ALeftValue.Minor == ARightValue.Minor)
					if (ALeftValue.Revision == ARightValue.Revision)
						if (ALeftValue.Build == ARightValue.Build)
							return 0;
						else if (ALeftValue.Build < ARightValue.Build)
							return -1;
						else
							return 1;
					else if (ALeftValue.Revision < ARightValue.Revision)
						return -1;
					else
						return 1;
				else if (ALeftValue.Minor < ARightValue.Minor)
					return -1;
				else
					return 1;
			else if (ALeftValue.Major < ARightValue.Major)
				return -1;
			else
				return 1;
		}

		public static bool operator ==(VersionNumber ALeftValue, VersionNumber ARightValue)
		{
			return Compare(ALeftValue, ARightValue) == 0;
		}

		public static bool operator !=(VersionNumber ALeftValue, VersionNumber ARightValue)
		{
			return Compare(ALeftValue, ARightValue) != 0;
		}

		public static bool operator <(VersionNumber ALeftValue, VersionNumber ARightValue)
		{
			return Compare(ALeftValue, ARightValue) < 0;
		}

		public static bool operator <=(VersionNumber ALeftValue, VersionNumber ARightValue)
		{
			return Compare(ALeftValue, ARightValue) <= 0;
		}

		public static bool operator >(VersionNumber ALeftValue, VersionNumber ARightValue)
		{
			return Compare(ALeftValue, ARightValue) > 0;
		}

		public static bool operator >=(VersionNumber ALeftValue, VersionNumber ARightValue)
		{
			return Compare(ALeftValue, ARightValue) >= 0;
		}

		// * is compatible with any version number
		// W.* is compatible with any version number with major W
		// W.X.* is compatible with any version number with major number W and minor number X
		// W.X.Y.* is compatible with any version number with major number W, minor number X and revision number Y
		// W.X.Y.Z is only compatible with version number W.X.Y.Z
		public static bool Compatible(VersionNumber ASource, VersionNumber ATarget)
		{
			if (ASource.Major != -1)
				if (ASource.Minor != -1)
					if (ASource.Revision != -1)
						if (ASource.Build != -1)
							return Compare(ASource, ATarget) == 0;
						else
							return (ASource.Major == ATarget.Major) && (ASource.Minor == ATarget.Minor) && (ASource.Revision == ATarget.Revision);
					else
						return (ASource.Major == ATarget.Major) && (ASource.Minor == ATarget.Minor);
				else
					return (ASource.Major == ATarget.Major);
			else
				return true;
		}

		#if USE_UNSAFE
		
		public static unsafe VersionNumber Read(byte[] ABuffer, int offset)
		{
			fixed (byte* LBufferPtr = &(ABuffer[offset]))
			{
				return *((VersionNumber*)LBufferPtr);
			}
		}

		public unsafe void Write(byte[] ABuffer, int offset)
		{
			fixed (byte* LBufferPtr = &(ABuffer[offset]))
			{
				*((VersionNumber*)LBufferPtr) = this;
			}
		}
	
		#else

		public static VersionNumber Read(byte[] ABuffer, int offset)
		{
			return 
				new VersionNumber
				(
					ByteArrayUtility.ReadInt32(ABuffer, offset), 
					ByteArrayUtility.ReadInt32(ABuffer, offset + sizeof(int)),
					ByteArrayUtility.ReadInt32(ABuffer, offset + sizeof(int) * 2),
					ByteArrayUtility.ReadInt32(ABuffer, offset + sizeof(int) * 3)
				);
		}

		public void Write(byte[] ABuffer, int offset)
		{
			ByteArrayUtility.WriteInt32(ABuffer, offset, Major);
			ByteArrayUtility.WriteInt32(ABuffer, offset + sizeof(int), Minor);
			ByteArrayUtility.WriteInt32(ABuffer, offset + sizeof(int) * 2, Revision);
			ByteArrayUtility.WriteInt32(ABuffer, offset + sizeof(int) * 3, Build);
		}
#endif
	}
	
	public class VersionNumberConverter : TypeConverter
	{
		public override object ConvertFrom(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object tempValue)
		{
			if (tempValue is string)
				return VersionNumber.Parse((string)tempValue);
			else
				return null;
		}
	}
	
    public class VersionNumberConveyor : Conveyor
    {
		public VersionNumberConveyor() : base() {}
		
		public override int GetSize(TaggedValue tempValue)
		{
			return VersionNumber.CSizeOf;
		}

		public override TaggedValue Read(byte[] buffer, int offset)
		{
			return new TaggedValue((object)VersionNumber.Read(buffer, offset));
		}

		public override void Write(TaggedValue tempValue, byte[] buffer, int offset)
		{
			((VersionNumber)tempValue.AsObject).Write(buffer, offset);
		}
    }
    
	// operator VersionNumber(AMajor : Integer) : VersionNumber;
	// operator VersionNumber(AMajor : Integer, AMinor : Integer) : VersionNumber;
	// operator VersionNumber(AMajor : Integer, AMinor : Integer, ARevision : Integer) : VersionNumber;	
	// operator VersionNumber(AMajor : Integer, AMinor : Integer, ARevision : Integer, ABuild : Integer) : VersionNumber;
	public class VersionNumberSelectorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			for (int index = 0; index < arguments.Length; index++)
				if (arguments[index].IsNull)
					return null;
			#endif

			return 
				new TaggedValue((object)new VersionNumber
				(
					(int)arguments[0].AsInt32, 
					arguments.Length > 1 ? (int)arguments[1].AsInt32 : -1,
					arguments.Length > 2 ? (int)arguments[2].AsInt32 : -1,
					arguments.Length > 3 ? (int)arguments[3].AsInt32 : -1
				));
		}
	}
	
	// operator VersionNumber.ReadMajor(AValue : VersionNumber) : Integer;
	public class VersionNumberMajorReadAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return ((VersionNumber)arguments[0].AsObject).Major;
		}
	}
	
	// operator VersionNumber.WriteMajor(AValue : VersionNumber, AMajor : Integer) : VersionNumber;
	public class VersionNumberMajorWriteAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			VersionNumber tempValue = (VersionNumber)arguments[0].AsObject;
			return new TaggedValue((object)new VersionNumber((int)arguments[1].AsInt32, tempValue.Minor, tempValue.Revision, tempValue.Build));
		}
	}

	// operator VersionNumber.ReadMinor(AValue : VersionNumber) : Integer;
	public class VersionNumberMinorReadAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return ((VersionNumber)arguments[0].AsObject).Minor;
		}
	}
	
	// operator VersionNumber.WriteMinor(AValue : VersionNumber, AMinor : Integer) : VersionNumber;
	public class VersionNumberMinorWriteAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			VersionNumber tempValue = (VersionNumber)arguments[0].AsObject;
			return new TaggedValue((object)new VersionNumber(tempValue.Major, (int)arguments[1].AsInt32, tempValue.Revision, tempValue.Build));
		}
	}

	// operator VersionNumber.ReadRevision(AValue : VersionNumber) : Integer;
	public class VersionNumberRevisionReadAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return ((VersionNumber)arguments[0].AsObject).Revision;
		}
	}
	
	// operator VersionNumber.WriteRevision(AValue : VersionNumber, ARevision : Integer) : VersionNumber;
	public class VersionNumberRevisionWriteAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			VersionNumber tempValue = (VersionNumber)arguments[0].AsObject;
			return new TaggedValue((object)new VersionNumber(tempValue.Major, tempValue.Minor, (int)arguments[1].AsInt32, tempValue.Build));
		}
	}

	// operator VersionNumber.ReadBuild(AValue : VersionNumber) : Integer;
	public class VersionNumberBuildReadAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return ((VersionNumber)arguments[0].AsObject).Build;
		}
	}
	
	// operator VersionNumber.WriteBuild(AValue : VersionNumber, ABuild : Integer) : VersionNumber;
	public class VersionNumberBuildWriteAccessorNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			VersionNumber tempValue = (VersionNumber)arguments[0].AsObject;
			return new TaggedValue((object)new VersionNumber(tempValue.Major, tempValue.Minor, tempValue.Revision, (int)arguments[1].AsInt32));
		}
	}
	
    // VersionNumberAsStringSelectorNode
    public class VersionNumberAsStringSelectorNode : InstructionNode
    {
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return new TaggedValue((object)VersionNumber.Parse((string)arguments[0].AsString));
		}
    }
    
    // VersionNumberAsStringReadAccessorNode
    public class VersionNumberAsStringReadAccessorNode : InstructionNode
    {
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return ((VersionNumber)arguments[0].AsObject).ToString();
		}
    }
    
    // VersionNumberAsStringWriteAccessorNode
    public class VersionNumberAsStringWriteAccessorNode : InstructionNode
    {
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[1].IsNull)
				return null;
			#endif
			
			return new TaggedValue((object)VersionNumber.Parse((string)arguments[1].AsString));
		}
    }   

	// operator iCompare(ALeftValue : VersionNumber, ARightValue : VersionNumber) : Integer
	public class VersionNumberCompareNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return new TaggedValue((object)VersionNumber.Compare((VersionNumber)arguments[0].AsObject, (VersionNumber)arguments[1].AsObject));
		}
	}

	// operator Max(ALeftValue : VersionNumber, ARightValue : VersionNumber) : VersionNumber
	public class VersionNumberMaxNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			if (arguments[0].IsNull)
				if (arguments[1].IsNull)
					return null;
				else
					return arguments[1];
			else if (arguments[1].IsNull)
				return arguments[0];
			else
			{
				VersionNumber tempValue = (VersionNumber)arguments[0].AsObject;
				VersionNumber RValue = (VersionNumber)arguments[1].AsObject;
				return new TaggedValue((object)(tempValue > RValue ? tempValue : RValue));
			}
		}
	}

	// operator Min(ALeftValue : VersionNumber, ARightValue : VersionNumber) : VersionNumber
	public class VersionNumberMinNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			if (arguments[0].IsNull)
				if (arguments[1].IsNull)
					return null;
				else
					return arguments[1];
			else if (arguments[1].IsNull)
				return arguments[0];
			else
			{
				VersionNumber tempValue = (VersionNumber)arguments[0].AsObject;
				VersionNumber RValue = (VersionNumber)arguments[1].AsObject;
				return new TaggedValue((object)(tempValue < RValue ? tempValue : RValue));
			}
		}
	}

	// create operator iEqual(const ALeftValue : VersionNumber, const ARightValue : VersionNumber) : Boolean
	public class VersionNumberEqualNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return (VersionNumber)arguments[0].AsObject == (VersionNumber)arguments[1].AsObject;
		}
	}

	// create operator iNotEqual(const ALeftValue : VersionNumber, const ARightValue : VersionNumber) : Boolean
	public class VersionNumberNotEqualNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return (VersionNumber)arguments[0].AsObject != (VersionNumber)arguments[1].AsObject;
		}
	}

	// create operator iLess(const ALeftValue : VersionNumber, const ARightValue : VersionNumber) : Boolean
	public class VersionNumberLessNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return (VersionNumber)arguments[0].AsObject < (VersionNumber)arguments[1].AsObject;
		}
	}

	// create operator iInclusiveLess(const ALeftValue : VersionNumber, const ARightValue : VersionNumber) : Boolean
	public class VersionNumberInclusiveLessNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return (VersionNumber)arguments[0].AsObject <= (VersionNumber)arguments[1].AsObject;
		}
	}

	// create operator iGreater(const ALeftValue : VersionNumber, const ARightValue : VersionNumber) : Boolean
	public class VersionNumberGreaterNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return (VersionNumber)arguments[0].AsObject > (VersionNumber)arguments[1].AsObject;
		}
	}

	// create operator iInclusiveGreater(const ALeftValue : VersionNumber, const ARightValue : VersionNumber) : Boolean
	public class VersionNumberInclusiveGreaterNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return (VersionNumber)arguments[0].AsObject >= (VersionNumber)arguments[1].AsObject;
		}
	}

	// operator Compatible(const ASource : VersionNumber, const ATarget : VersionNumber) : Boolean
	public class VersionNumberCompatibleNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			return VersionNumber.Compatible((VersionNumber)arguments[0].AsObject, (VersionNumber)arguments[1].AsObject);
		}
	}
	
	// operator ToString(const AVersionNumber : VersionNumber) : String;
	// operator ToIString(const AVersionNumber : VersionNumber) : IString;
	public class VersionNumberToStringNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return ((VersionNumber)arguments[0].AsObject).ToString();
		}
	}
	
	// operator ToVersionNumber(const AString : String) : VersionNumber;
	// operator ToVersionNumber(const AString : IString) : VersionNumber;
	public class StringToVersionNumberNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull)
				return null;
			#endif
			
			return new TaggedValue((object)VersionNumber.Parse((string)arguments[0].AsString));
		}
	}
}

