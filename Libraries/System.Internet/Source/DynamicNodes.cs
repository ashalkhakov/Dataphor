/*
	Dataphor
	© Copyright 2000-2016 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/

#define NILPROPOGATION

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Alphora.Dataphor.DAE.Runtime;
using Alphora.Dataphor.DAE.Runtime.Data;
using Alphora.Dataphor.DAE.Runtime.Instructions;
using Alphora.Dataphor.DAE.Schema;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.RegularExpressions;

namespace Alphora.Dataphor.Libraries.System.Internet
{

    /// <remarks> operator iEqual(Dynamic, Dynamic) : bool </remarks>
    public class DynamicEqualNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			else
			#endif
				return JToken.DeepEquals((JToken)argument1.AsObject, (JToken)argument2.AsObject);
		}
	}

	// operator FHIR.Dynamic(const ARow : row { Content : String }) : FHIR.Dynamic
	public class DynamicContentSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			var content = ((IRow)argument1.AsObject)["Content"].AsString;
			#if NILPROPOGATION
			if (content == null)
				return null;
			#endif

			return new TaggedValue(JsonConvert.DeserializeObject(content));
		}
	}
	
	// operator FHIR.Dynamic(const Content : String) : FHIR.Dynamic
	public class DynamicSelectorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return new TaggedValue(JsonConvert.DeserializeObject((string)argument1.AsString));
		}
	}

	// operator FHIR.Dynamic.ReadContent(const AValue : FHIR.Dynamic) : String
	public class DynamicContentReadAccessorNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return JsonConvert.SerializeObject((JToken)argument1.AsObject);
		}
	}
	
	// operator FHIR.Dynamic.WriteContent(const AInstance : FHIR.Dynamic, const AContent : String) : FHIR.Dynamic
	public class DynamicContentWriteAccessorNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument2.IsNull)
				return null;
			#endif

			return new TaggedValue((object)JsonConvert.DeserializeObject((string)argument2.AsObject));
		}
	}

	// operator Get(const AInstance : Dynamic, const AKey : scalar) : Dynamic
	public class DynamicGetNode: BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			#endif

			return new TaggedValue((object)((JToken)argument1.AsObject)[argument2]);
		}
	}

	// operator GetType(const AInstance : Dynamic) : String
	public class DynamicGetTypeNode: UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument)
		{
			#if NILPROPOGATION
			if (argument.IsNull)
				return null;
			#endif

			return ((JToken)argument.AsObject).Type.ToString();
		}
	}

	// operator Set(const AInstance : Dynamic, const AKey : scalar, const AValue : Dynamic) : Dynamic
	public class DynamicSetNode : TernaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2, TaggedValue argument3)
		{
			#if NILPROPOGATION
			if ((argument1.IsNull) || (argument2.IsNull))
				return null;
			#endif

			var instance = ((JToken)argument1.AsObject).DeepClone();
			var jObject = instance as JObject;
			if (jObject != null)
			{
				jObject[(string)argument2.AsString] = (JToken)argument3.AsObject;
				return new TaggedValue((object)instance);
			}

			var jArray = instance as JArray;
			if (jArray != null)
			{
				jArray[(int)argument2.AsInt32] = (JToken)argument3.AsObject;
				return new TaggedValue((object)instance);
			}

			// TODO: Throw a runtime exception
			throw new InvalidOperationException("Set method can only be used on object or list types.");
		}
	}

	public class DynamicToListNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			ListValue listValue = new ListValue(program.ValueManager, (IListType)DataType);
			foreach (var value in (JArray)argument1.AsObject)
			{
				listValue.Add(value);
			}

			return new TaggedValue((object)listValue);

			//return (JArray)argument1;
		}
	}

	public class DynamicToBooleanNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (bool)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToByteNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (byte)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToShortNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (short)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToIntegerNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (int)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToLongNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (long)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToDecimalNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (decimal)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToStringNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
            Type t = argument1.GetType();
            RegexOptions options = RegexOptions.None;
            Regex regex = new Regex("[ ]{2,}", options);
            if (t.Equals(typeof(JArray)))
            {
                JArray argument = (JArray)argument1.AsObject;
                String str = "";
                for (int i = 0; i < argument.Count; i++)
                {
                    str += argument[i].ToString();
                }
                str = str.Replace(Environment.NewLine, "");
                str = regex.Replace(str, " ");
                return str;
            }else if (t.Equals(typeof(JObject)))
            {
                JObject argument = (JObject)argument1.AsObject;
                String str = argument.ToString();
                str = str.Replace(Environment.NewLine, "");
                str = regex.Replace(str, " ");
                return str;
            }

            #endif
            return (string)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToTimeSpanNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (TimeSpan)((JValue)argument1.AsObject);
		}
	}

	public class DynamicToDateTimeNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif

			return (DateTime)((JValue)argument1.AsObject);
		}
	}
}
