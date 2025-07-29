/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
using System;
using System.IO;

namespace Alphora.Dataphor.DAE.Runtime.Data
{
	using Alphora.Dataphor.DAE.Streams;
	
	/// <summary>Provides the host representation for scalar values in the DAE.</summary>
	/// <remarks>
	/// The host representation will wrap either a native representation of the value, or a stream representation of the value.
	/// </remarks>
	public class Scalar : DataValue, IScalar
	{
		public Scalar(IValueManager manager, Schema.IScalarType dataType, TaggedValue tempValue) : base(manager, dataType)
		{
			_value = tempValue;
			_isNative = true;
		}
		
		public Scalar(IValueManager manager, Schema.IScalarType dataType) : base(manager, dataType)
		{
			_streamID = manager.StreamManager.Allocate();
			ValuesOwned = true;
		}

		public Scalar(IValueManager manager, Schema.IScalarType dataType, StreamID streamID) : base(manager, dataType)
		{
			_streamID = streamID;
			ValuesOwned = false;
		}
		
		protected override void Dispose(bool disposing)
		{
			if (!IsNative && (StreamID != StreamID.Null))
			{
				if (ValuesOwned)
					Manager.StreamManager.Deallocate(StreamID);
				_streamID = StreamID.Null;
			}
			base.Dispose(disposing);
		}
		
		private bool _isNative;		
		private StreamID _streamID;
		private TaggedValue _value;

		public new Schema.IScalarType DataType { get { return (Schema.ScalarType)base.DataType; } }

		public override bool IsNative { get { return _isNative; } }

		protected void CheckNonNative()
		{
			if (IsNative)
				throw new RuntimeException(RuntimeException.Codes.UnableToProvideStreamAccess, DataType.Name);
		}
		
		protected virtual TaggedValue Value
		{
			get { return _isNative ? _value : new TaggedValue((object)_streamID); }
			set
			{
				_isNative = !(value.Tag == TaggedValue.TagKind.Object && value.AsObject is StreamID);
				if (!_isNative)
				{
					_streamID = (StreamID)value.AsObject;
					_value = null;
				}
				else
				{
					_streamID = StreamID.Null;
					_value = value;
				}
			}
		}

		/// <summary>Returns the stream id that contains the data for the physical representation of this scalar.</summary>
		public StreamID StreamID 
		{ 
			get 
			{ 
				CheckNonNative();
				return (StreamID)Value.AsObject; 
			} 
			set 
			{ 
				CheckNonNative();
				if (ValuesOwned && ((StreamID)Value.AsObject != StreamID.Null))
					Manager.StreamManager.Deallocate((StreamID)Value.AsObject);
				Value = new TaggedValue((object)value); 
			}
		}

		public override bool IsNil
		{
			get
			{
				if (IsNative)
					return Value.IsNull;
				else
					return StreamID == StreamID.Null;
			}
		}
		
		public override TaggedValue AsNative
		{
			get
			{
				if (IsNative)
				{
					if (Value.IsNull)
						throw new RuntimeException(RuntimeException.Codes.NilEncountered);
					return Value;
				}
				
				if (StreamID == StreamID.Null)
					throw new RuntimeException(RuntimeException.Codes.NilEncountered);
				
				Stream stream = OpenStream();
				try
				{
					IConveyor conveyor = Manager.GetConveyor(DataType);
					if (conveyor.IsStreaming)
						return conveyor.Read(stream);
					else
					{
						byte[] tempValue = new byte[(int)stream.Length];
						stream.Read(tempValue, 0, tempValue.Length);
						return conveyor.Read(tempValue, 0);
					}
				}
				finally
				{
					stream.Close();
				}
			}
			set
			{
				if (IsNative)
					Value = value;
				else
				{
					if (StreamID == StreamID.Null)
						StreamID = Manager.StreamManager.Allocate();
						
					Stream stream = OpenStream();
					try
					{
						stream.SetLength(0);
						IConveyor conveyor = Manager.GetConveyor(DataType);
						if (conveyor.IsStreaming)
							conveyor.Write(value, stream);
						else
						{
							byte[] tempValue = new byte[conveyor.GetSize(value)];
							conveyor.Write(value, tempValue, 0);
							stream.Write(tempValue, 0, tempValue.Length);
						}
					}
					finally
					{
						stream.Close();
					}
				}
			}
		}

		public bool AsBoolean
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsBoolean.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsBoolean, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (bool)Value.AsBool;
					}
					return (bool)AsNative.AsBool;
				}
				
				return (bool)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsBoolean), Value).AsBool;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsBoolean.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsBoolean, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsBoolean), Value, value);
			}
		}
		
		public bool GetAsBoolean(string representationName)
		{
			return (bool)Manager.GetAsNative(DataType.Representations[representationName], Value).AsBool;
		}
		
		public void SetAsBoolean(string representationName, bool tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public byte AsByte
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsByte.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsByte, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (byte)Value.AsByte;
					}
					return (byte)AsNative.AsByte;
				}
				
				return (byte)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsByte), Value).AsByte;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsByte.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsByte, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsByte), Value, value);
			}
		}

		public byte GetAsByte(string representationName)
		{
			return (byte)Manager.GetAsNative(DataType.Representations[representationName], Value).AsByte;
		}
		
		public void SetAsByte(string representationName, byte tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public short AsInt16
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsInt16.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsInt16, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (short)Value.AsInt16;
					}
					return (short)AsNative.AsInt16;
				}
				
				return (short)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsInt16), Value).AsInt16;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsInt16.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsInt16, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsInt16), Value, value);
			}
		}

		public short GetAsInt16(string representationName)
		{
			return (short)Manager.GetAsNative(DataType.Representations[representationName], Value).AsInt16;
		}
		
		public void SetAsInt16(string representationName, short tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public int AsInt32
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsInt32.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsInt32, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (int)Value.AsInt32;
					}
					return (int)AsNative.AsInt32;
				}
				
				return (int)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsInt32), Value).AsInt32;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsInt32.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsInt32, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsInt32), Value, value);
			}
		}

		public int GetAsInt32(string representationName)
		{
			return (int)Manager.GetAsNative(DataType.Representations[representationName], Value).AsInt32;
		}
		
		public void SetAsInt32(string representationName, int tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public long AsInt64
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsInt64.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsInt64, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (long)Value.AsInt64;
					}
					return (long)AsNative.AsInt64;
				}
				
				return (long)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsInt64), Value).AsInt64;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsInt64.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsInt64, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsInt64), Value, value);
			}
		}

		public long GetAsInt64(string representationName)
		{
			return (long)Manager.GetAsNative(DataType.Representations[representationName], Value).AsInt64;
		}
		
		public void SetAsInt64(string representationName, long tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public decimal AsDecimal
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsDecimal.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsDecimal, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (decimal)Value.AsDecimal;
					}
					return (decimal)AsNative.AsDecimal;
				}
				
				return (decimal)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsDecimal), Value).AsDecimal;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsDecimal.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsDecimal, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsDecimal), Value, value);
			}
		}

		public decimal GetAsDecimal(string representationName)
		{
			return (decimal)Manager.GetAsNative(DataType.Representations[representationName], Value).AsDecimal;
		}
		
		public void SetAsDecimal(string representationName, decimal tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public TimeSpan AsTimeSpan
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsTimeSpan.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsTimeSpan, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (TimeSpan)Value.AsTimeSpan;
					}
					return (TimeSpan)AsNative.AsTimeSpan;
				}
				
				return (TimeSpan)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsTimeSpan), Value).AsTimeSpan;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsTimeSpan.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsTimeSpan, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsTimeSpan), Value, value);
			}
		}

		public TimeSpan GetAsTimeSpan(string representationName)
		{
			return (TimeSpan)Manager.GetAsNative(DataType.Representations[representationName], Value).AsTimeSpan;
		}
		
		public void SetAsTimeSpan(string representationName, TimeSpan tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public DateTime AsDateTime
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsDateTime.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsDateTime, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (DateTime)Value.AsDateTime;
					}
					return (DateTime)AsNative.AsDateTime;
				}
				
				return (DateTime)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsDateTime), Value).AsDateTime;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsDateTime.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsDateTime, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsDateTime), Value, value);
			}
		}

		public DateTime GetAsDateTime(string representationName)
		{
			return (DateTime)Manager.GetAsNative(DataType.Representations[representationName], Value).AsDateTime;
		}
		
		public void SetAsDateTime(string representationName, DateTime tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public Guid AsGuid
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsGuid.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsGuid, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (Guid)Value.AsGuid;
					}
					return (Guid)AsNative.AsGuid;
				}
				
				return (Guid)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsGuid), Value).AsGuid;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsGuid.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsGuid, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsGuid), Value, value);
			}
		}

		public Guid GetAsGuid(string representationName)
		{
			return (Guid)Manager.GetAsNative(DataType.Representations[representationName], Value).AsGuid;
		}
		
		public void SetAsGuid(string representationName, Guid tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public String AsString
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsString.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsString, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (String)Value.AsString;
					}
					return (String)AsNative.AsString;
				}
				
				return (String)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsString), Value).AsString;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsString.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsString, true))
				{
					if (IsNative)
						Value = value;
					else
						AsNative = value;
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsString), Value, value);
			}
		}

		public string GetAsString(string representationName)
		{
			return (string)Manager.GetAsNative(DataType.Representations[representationName], Value).AsString;
		}
		
		public void SetAsString(string representationName, string tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, tempValue);
		}

		public string AsDisplayString
		{
			get { return (string)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsDisplayString), Value).AsString; }
			set { Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsDisplayString), Value, value); }
		}

		public Exception AsException
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsException.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsException, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (Exception)Value.AsObject;
					}
					return (Exception)AsNative.AsObject;
				}
				
				return (Exception)Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsException), Value).AsObject;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsException.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsException, true))
				{
					if (IsNative)
						Value = new TaggedValue((object)value);
					else
						AsNative = new TaggedValue((object)value);
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsException), Value, new TaggedValue((object)value));
			}
		}

		public Exception GetAsException(string representationName)
		{
			return (Exception)Manager.GetAsNative(DataType.Representations[representationName], Value).AsObject;
		}
		
		public void SetAsException(string representationName, Exception tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, new TaggedValue((object)tempValue));
		}

		public byte[] AsByteArray
		{
			get
			{
				if ((DataType.NativeType == NativeAccessors.AsByteArray.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsByteArray, true))
				{
					if (IsNative)
					{
						if (Value.IsNull)
							throw new RuntimeException(RuntimeException.Codes.NilEncountered);
						return (byte[])Value.AsObject;
					}

					Stream stream = OpenStream();
					try
					{
						byte[] tempValue = new byte[stream.Length];
						stream.Read(tempValue, 0, (int)stream.Length);
						return tempValue;
					}
					finally
					{
						stream.Close();
					}
				}
				
				return (byte[])Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsByteArray), Value).AsObject;
			}
			set
			{
				if ((DataType.NativeType == NativeAccessors.AsByteArray.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsByteArray, true))
				{
					if (IsNative)
						Value = new TaggedValue((object)value);
					else
					{
						Stream stream = OpenStream();
						try
						{
							stream.Write(value, 0, value.Length);
						}
						finally
						{
							stream.Close();
						}
					}
				}
				else
					Value = Manager.SetAsNative(DataType.GetRepresentation(NativeAccessors.AsByteArray), Value, new TaggedValue((object)value));
			}
		}

		public byte[] GetAsByteArray(string representationName)
		{
			return (byte[])Manager.GetAsNative(DataType.Representations[representationName], Value).AsObject;
		}
		
		public void SetAsByteArray(string representationName, byte[] tempValue)
		{
			Value = Manager.SetAsNative(DataType.Representations[representationName], Value, new TaggedValue((object)tempValue));
		}

		public string AsBase64String
		{
			get { return Convert.ToBase64String(AsByteArray); }
			set { AsByteArray = Convert.FromBase64String(value); }
		}
		
		private Stream _writeStream; // saves the write stream between the GetPhysicalSize and WriteToPhysical calls
		private IDataValue _writeValue; // saves the row instantiated to write the compound value if this is a compound scalar
		
		public override int GetPhysicalSize(bool expandStreams)
		{
			int size = 1; // Scalar header
			if (!IsNil)
			{
				if (IsNative)
				{
					if (DataType.IsCompound)
					{
						_writeValue = DataValue.FromNative(Manager, DataType.CompoundRowType, Value);
						return size + _writeValue.GetPhysicalSize(expandStreams);
					}
					else
					{
						Streams.IConveyor conveyor = Manager.GetConveyor(DataType);
						if (conveyor.IsStreaming)
						{
							_writeStream = new MemoryStream(64);
							conveyor.Write(Value, _writeStream);
							return size + (int)_writeStream.Length;
						}
						return size + conveyor.GetSize(Value);
					}
				}
					
				if (expandStreams)
				{
					_writeStream = Manager.StreamManager.Open(StreamID, LockMode.Exclusive);
					return size + (int)_writeStream.Length;
				}

				return size + StreamID.CSizeOf;
			}
			return size;
		}

		public override void WriteToPhysical(byte[] buffer, int offset, bool expandStreams)
		{
			// Write scalar header
			byte header = (byte)(IsNil ? 0 : 1);
			header |= (byte)(IsNative ? 2 : 0);
			header |= (byte)(expandStreams ? 4 : 0);
			buffer[offset] = header;
			offset++;

			if (!IsNil)
			{
				if (IsNative)
				{
					if (DataType.IsCompound)
					{
						_writeValue.WriteToPhysical(buffer, offset, expandStreams);
						_writeValue.Dispose();
						_writeValue = null;
					}
					else
					{
						Streams.IConveyor conveyor = Manager.GetConveyor(DataType);
						if (conveyor.IsStreaming)
						{
							_writeStream.Position = 0;
							_writeStream.Read(buffer, offset, (int)_writeStream.Length);
							_writeStream.Close();
						}
						else
							conveyor.Write(Value, buffer, offset);
					}
				}
				else
				{
					if (expandStreams)
					{
						_writeStream.Position = 0;
						_writeStream.Read(buffer, offset, (int)_writeStream.Length);
						_writeStream.Close();
					}
					else
						((StreamID)Value.AsObject).Write(buffer, offset);
				}
			}
		}

		public override void ReadFromPhysical(byte[] buffer, int offset)
		{
			// Clear current value
			if (ValuesOwned && !IsNative && (StreamID != StreamID.Null))
				Manager.StreamManager.Deallocate(StreamID);

			// Read scalar header
			byte header = buffer[offset];
			offset++;
			if ((header & 1) != 0) // if not nil
			{
				if ((header & 2) != 0)
				{
					if (DataType.IsCompound)
					{
						using (IRow row = (IRow)DataValue.FromPhysical(Manager, DataType.CompoundRowType, buffer, offset))
						{
							Value = row.AsNative;
							row.ValuesOwned = false;
						}
					}
					else
					{
						Streams.IConveyor conveyor = Manager.GetConveyor(DataType);
						if (conveyor.IsStreaming)
						{
							Stream stream = new MemoryStream(buffer, offset, buffer.Length - offset, false, true);
							Value = conveyor.Read(stream);
							stream.Close();
						}
						else
						{
							Value = conveyor.Read(buffer, offset);
						}
					}
				}
				else
				{
					if ((header & 4) != 0) // if expanded form
					{
						Value = new TaggedValue((object)Manager.StreamManager.Allocate());
						Stream stream = Manager.StreamManager.Open(StreamID, LockMode.Exclusive);
						stream.Write(buffer, offset, buffer.Length - offset);
						stream.Close();
					}
					else
						Value = new TaggedValue((object)StreamID.Read(buffer, offset));
				}
			}
			else
			{
				if ((header & 2) != 0)
					Value = null;
				else
					Value = new TaggedValue((object)StreamID.Null);
			}
		}
						
		/// <summary>Opens a stream to read the data for this value. If this instance is native, the stream will be read only.</summary>
		public override Stream OpenStream()
		{
			if (IsNative)
			{
				byte[] tempValue = 
					(DataType.NativeType == NativeAccessors.AsByteArray.NativeType) && !DataType.HasRepresentation(NativeAccessors.AsByteArray, true)
						? (byte[])Value.AsObject
						: (byte[])Manager.GetAsNative(DataType.GetRepresentation(NativeAccessors.AsByteArray), new TaggedValue((object)this)).AsObject;
				return new MemoryStream(tempValue, 0, tempValue.Length, false, true);
			}
			return Manager.StreamManager.Open(StreamID, LockMode.Exclusive);
		}
		
		public override Stream OpenStream(string representationName)
		{
			return Manager.GetAsDataValue(DataType.Representations[representationName], AsNative).OpenStream();
		}

		public override TaggedValue CopyNativeAs(Schema.IDataType dataType)
		{
			if (IsNative)
			{
				if (Value.Tag != TaggedValue.TagKind.Object)
					return Value;
					
				if (DataType.IsCompound)
					return DataValue.CopyNative(Manager, DataType.CompoundRowType, Value);
					
				return Value;
			}

			if (StreamID == StreamID.Null)
				return new TaggedValue((object)StreamID);
			return new TaggedValue((object)Manager.StreamManager.Reference(StreamID));
		}

		public override string ToString()
		{
			return AsDisplayString;
		}
	}
	
	/// <summary>A scalar value which is currently contained inside a native row or list.</summary>	
	public abstract class InternedScalar : Scalar
	{
		public InternedScalar(IValueManager manager, Schema.IScalarType dataType) : base(manager, dataType, null)
		{
			ValuesOwned = false;
		}

		/// <summary>Indicates whether the value for this scalar is stored in its native representation.</summary>
		public override bool IsNative { get { return !(Value is StreamID); } }
	}
	
	public class RowInternedScalar : InternedScalar
	{
		public RowInternedScalar(IValueManager manager, Schema.IScalarType dataType, NativeRow nativeRow, int index) : base(manager, dataType)
		{
			_nativeRow = nativeRow;
			_index = index;
		}
		
		private NativeRow _nativeRow;
		private int _index;
		
		protected override TaggedValue Value
		{
			get { return _nativeRow.Values[_index]; }
			set 
			{ 
				_nativeRow.Values[_index] = value; 
				if (_nativeRow.ModifiedFlags != null)
					_nativeRow.ModifiedFlags[_index] = true;
			}
		}
	}
	
	public class ListInternedScalar : InternedScalar
	{
		public ListInternedScalar(IValueManager manager, Schema.IScalarType dataType, NativeList nativeList, int index) : base(manager, dataType)
		{
			_nativeList = nativeList;
			_index = index;
		}
		
		private NativeList _nativeList;
		private int _index;
		
		protected override TaggedValue Value
		{
			get { return _nativeList.Values[_index]; }
			set { _nativeList.Values[_index] = value; }
		}
	}
}

