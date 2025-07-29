/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
#define NILPROPOGATION

using System;

namespace Alphora.Dataphor.DAE.Runtime.Instructions
{
	using System.Collections;
	using Alphora.Dataphor.DAE.Compiling;
	using Alphora.Dataphor.DAE.Compiling.Visitors;
	using Alphora.Dataphor.DAE.Language;
	using Alphora.Dataphor.DAE.Language.D4;
	using Alphora.Dataphor.DAE.Runtime;
	using Alphora.Dataphor.DAE.Runtime.Data;
	using Schema = Alphora.Dataphor.DAE.Schema;

	public class ListNode : PlanNode
	{
		// ListType
		public Schema.ListType ListType { get { return (Schema.ListType)_dataType; } } 
		
		// DetermineDataType not used, ListNode.ListType is set by the compiler
		
		public override void DetermineCharacteristics(Plan plan)
		{
			IsLiteral = true;
			IsFunctional = true;
			IsDeterministic = true;
			IsRepeatable = true;
			IsNilable = false;
			for (int index = 0; index < NodeCount; index++)
			{
				IsLiteral = IsLiteral && Nodes[index].IsLiteral;
				IsFunctional = IsFunctional && Nodes[index].IsFunctional;
				IsDeterministic = IsDeterministic && Nodes[index].IsDeterministic;
				IsRepeatable = IsRepeatable && Nodes[index].IsRepeatable;
			} 
		}
		
		// Evaluate
		public override TaggedValue InternalExecute(Program program)
		{
			ListValue list = new ListValue(program.ValueManager, ListType);
			for (int index = 0; index < NodeCount; index++)
				list.Add(Nodes[index].Execute(program));
			return new TaggedValue((object)list);
		}
		
		public override Statement EmitStatement(EmitMode mode)
		{
			ListSelectorExpression expression = new ListSelectorExpression();
			expression.TypeSpecifier = ListType.EmitSpecifier(mode);
			for (int index = 0; index < NodeCount; index++)
				expression.Expressions.Add(Nodes[index].EmitStatement(mode));
			expression.Modifiers = Modifiers;
			return expression;
		}
	}

	// operator iIndexer(const AList : list, const AIndex : integer) : generic
	public class IndexerNode : BinaryInstructionNode
	{
		public bool ByReference;
		
		public override void DetermineDataType(Plan plan)
		{
			base.DetermineDataType(plan);
			_dataType = ((Schema.ListType)Nodes[0].DataType).ElementType;
		}
		
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			#if NILPROPOGATION
			if (argument1.IsNull || argument2.IsNull)
				return null;
			#endif
			
			if (ByReference)
				return ((ITaggedValueList)argument1.AsObject)[argument2.AsInt32];

			return DataValue.CopyValue(program.ValueManager, ((ITaggedValueList)argument1.AsObject)[(int)argument2.AsInt32]);
		}

		public override Statement EmitStatement(EmitMode mode)
		{
			D4IndexerExpression expression = new D4IndexerExpression();
			expression.Expression = (Expression)Nodes[0].EmitStatement(mode);
			expression.Indexer = (Expression)Nodes[1].EmitStatement(mode);
			expression.Modifiers = Modifiers;
			return expression;
		}

		protected override void InternalClone(PlanNode newNode)
		{
			base.InternalClone(newNode);

			var newIndexerNode = (IndexerNode)newNode;
			newIndexerNode.ByReference = ByReference;
		}
	}
	
	// operator Count(const AList : list) : integer;	
	public class ListCountNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			#if NILPROPOGATION
			if (argument1.IsNull)
				return null;
			#endif
			
			return ((ITaggedValueList)argument1.AsObject).Count;
		}
	}
	
	// operator Clear(var AList : list);
	public class ListClearNode : UnaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			((ITaggedValueList)argument1.AsObject).Clear();
			return null;
		}
	}
	
	// operator Add(var AList : list, AValue : generic) : integer;
	public class ListAddNode : BinaryInstructionNode
	{
		public override void DetermineDataType(Plan plan)
		{
			if (!Nodes[1].DataType.Is(((Schema.IListType)Nodes[0].DataType).ElementType))
			{
				ConversionContext context = Compiler.FindConversionPath(plan, Nodes[1].DataType, ((Schema.IListType)Nodes[0].DataType).ElementType);
				Compiler.CheckConversionContext(plan, context);
				Nodes[1] = Compiler.ConvertNode(plan, Nodes[1], context);
			}

			Nodes[1] = Compiler.Upcast(plan, Nodes[1], ((Schema.IListType)Nodes[0].DataType).ElementType);
			base.DetermineDataType(plan);
		}
		
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			return new TaggedValue(((ITaggedValueList)argument1.AsObject).Add(argument2));
		}
	}
	
	// operator Insert(var AList : list, AValue : generic, AIndex : integer);
	public class ListInsertNode : TernaryInstructionNode
	{
		public override void DetermineDataType(Plan plan)
		{
			if (!Nodes[1].DataType.Is(((Schema.IListType)Nodes[0].DataType).ElementType))
			{
				ConversionContext context = Compiler.FindConversionPath(plan, Nodes[1].DataType, ((Schema.IListType)Nodes[0].DataType).ElementType);
				Compiler.CheckConversionContext(plan, context);
				Nodes[1] = Compiler.ConvertNode(plan, Nodes[1], context);
			}

			Nodes[1] = Compiler.Upcast(plan, Nodes[1], ((Schema.IListType)Nodes[0].DataType).ElementType);
			base.DetermineDataType(plan);
		}
		
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2, TaggedValue argument3)
		{
			((ITaggedValueList)argument1.AsObject).Insert((int)argument3.AsInt32, argument2);
			return null;
		}
	}
	
	// operator RemoveAt(var AList : list, const AIndex : integer);
	public class ListRemoveAtNode : BinaryInstructionNode
	{
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			((ITaggedValueList)argument1.AsObject).RemoveAt((int)argument2.AsInt32);
			return null;
		}
	}
	
	public abstract class BaseListIndexOfNode : InstructionNode
	{
		public PlanNode _equalNode; // The equality node used to compare each item in the list against AValue
		
		public override void DetermineDataType(Plan plan)
		{
			DetermineModifiers(plan);
			plan.Symbols.Push(new Symbol("AValue", Nodes[1].DataType));
			try
			{
				plan.Symbols.Push(new Symbol("ACompareValue", ((Schema.ListType)Nodes[0].DataType).ElementType));
				try
				{
					_equalNode = Compiler.CompileExpression(plan, new BinaryExpression(new IdentifierExpression("AValue"), Instructions.Equal, new IdentifierExpression("ACompareValue")));
				}
				finally
				{
					plan.Symbols.Pop();
				}
			}
			finally
			{
				plan.Symbols.Pop();
			}
		}
		
		protected override void InternalBindingTraversal(Plan plan, PlanNodeVisitor visitor)
		{
			base.InternalBindingTraversal(plan, visitor);
			plan.Symbols.Push(new Symbol("AValue", Nodes[1].DataType));
			try
			{
				plan.Symbols.Push(new Symbol("ACompareValue", ((Schema.ListType)Nodes[0].DataType).ElementType));
				try
				{
					#if USEVISIT
					_equalNode = visitor.Visit(plan, _equalNode);
					#else
					_equalNode.BindingTraversal(plan, visitor);
					#endif
				}
				finally
				{
					plan.Symbols.Pop();
				}
			}
			finally
			{
				plan.Symbols.Pop();
			}
		}

		protected TaggedValue InternalSearch(Program program, ITaggedValueList list, TaggedValue tempValue, int startIndex, int length, int incrementor)
		{
			if (length < 0)
				throw new RuntimeException(RuntimeException.Codes.InvalidLength, ErrorSeverity.Application);
			if (length == 0)
				return -1;

			int localStartIndex = Math.Max(Math.Min(startIndex, list.Count - 1), 0);
			int endIndex = Math.Max(Math.Min(startIndex + ((length - 1) * incrementor), list.Count - 1), 0);
			
			program.Stack.Push(tempValue);
			try
			{
				int index = localStartIndex;
				while (((incrementor > 0) && (index <= endIndex)) || ((incrementor < 0) && (index >= endIndex)))
				{
					program.Stack.Push(list[index]);
					try
					{
						TaggedValue localTempValue = _equalNode.Execute(program);
						if ((!localTempValue.IsNull) && (bool)localTempValue.AsBool)
							return index;
					}
					finally
					{
						program.Stack.Pop();
					}
					index += incrementor;
				}
			}
			finally
			{
				program.Stack.Pop();
			}

			return -1;
		}

		protected override void InternalClone(PlanNode newNode)
		{
			base.InternalClone(newNode);

			if (_equalNode != null)
			{
				var newBaseListIndexOfNode = (BaseListIndexOfNode)newNode;
				newBaseListIndexOfNode._equalNode = _equalNode.Clone();
			}
		}
	}

	// operator IndexOf(const AList : list, const AValue : generic);
	public class ListIndexOfNode : BaseListIndexOfNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			ITaggedValueList list = (ITaggedValueList)arguments[0].AsObject;
			return InternalSearch(program, list, arguments[1], 0, list.Count, 1);
		}
	}

	// operator IndexOf(const AList : list, const AValue : generic, const AStartIndex : Integer);
	public class ListIndexOfStartNode : BaseListIndexOfNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull || arguments[2].IsNull)
				return null;
			#endif
			
			ITaggedValueList list = (ITaggedValueList)arguments[0].AsObject;
			return InternalSearch(program, list, arguments[1], (int)arguments[2].AsInt32, list.Count, 1);
		}
	}

	// operator IndexOf(const AList : list, const AValue : generic, const AStartIndex : Integer, const ALength : Integer);
	public class ListIndexOfStartLengthNode : BaseListIndexOfNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull || arguments[2].IsNull || arguments[3].IsNull)
				return null;
			#endif
			
			return InternalSearch(program, (ITaggedValueList)arguments[0].AsObject, arguments[1], (int)arguments[2].AsInt32, (int)arguments[3].AsInt32, 1);
		}
	}

	// operator LastIndexOf(const AList : list, const AValue : generic);
	public class ListLastIndexOfNode : BaseListIndexOfNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull)
				return null;
			#endif
			
			ITaggedValueList list = (ITaggedValueList)arguments[0].AsObject;
			return InternalSearch(program, list, arguments[1], list.Count - 1, list.Count, -1);
		}
	}

	// operator LastIndexOf(const AList : list, const AValue : generic, const AStartIndex : Integer);
	public class ListLastIndexOfStartNode : BaseListIndexOfNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull || arguments[2].IsNull)
				return null;
			#endif
			
			ITaggedValueList list = (ITaggedValueList)arguments[0].AsObject;
			return InternalSearch(program, list, arguments[1], (int)arguments[2].AsInt32, list.Count, -1);
		}
	}

	// operator LastIndexOf(const AList : list, const AValue : generic, const AStartIndex : Integer, const ALength : Integer);
	public class ListLastIndexOfStartLengthNode : BaseListIndexOfNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			#if NILPROPOGATION
			if (arguments[0].IsNull || arguments[1].IsNull || arguments[2].IsNull || arguments[3].IsNull)
				return null;
			#endif
			
			return InternalSearch(program, (ITaggedValueList)arguments[0].AsObject, arguments[1], (int)arguments[2].AsInt32, (int)arguments[3].AsInt32, -1);
		}
	}

	// operator Remove(var AList : list, const AValue : generic);
	public class ListRemoveNode : BinaryInstructionNode
	{
		public PlanNode _equalNode; // The equality node used to compare each item in the list against AValue
		
		public override void DetermineDataType(Plan plan)
		{
			base.DetermineDataType(plan);
			plan.Symbols.Push(new Symbol("AValue", Nodes[1].DataType));
			try
			{
				plan.Symbols.Push(new Symbol("ACompareValue", ((Schema.ListType)Nodes[0].DataType).ElementType));
				try
				{
					_equalNode = Compiler.CompileExpression(plan, new BinaryExpression(new IdentifierExpression("AValue"), Instructions.Equal, new IdentifierExpression("ACompareValue")));
				}
				finally
				{
					plan.Symbols.Pop();
				}
			}
			finally
			{
				plan.Symbols.Pop();
			}
		}
		
		protected override void InternalBindingTraversal(Plan plan, PlanNodeVisitor visitor)
		{
			base.InternalBindingTraversal(plan, visitor);
			plan.Symbols.Push(new Symbol("AValue", Nodes[1].DataType));
			try
			{
				plan.Symbols.Push(new Symbol("ACompareValue", ((Schema.ListType)Nodes[0].DataType).ElementType));
				try
				{
					#if USEVISIT
					_equalNode = visitor.Visit(plan, _equalNode);
					#else
					_equalNode.BindingTraversal(plan, visitor);
					#endif
				}
				finally
				{
					plan.Symbols.Pop();
				}
			}
			finally
			{
				plan.Symbols.Pop();
			}
		}
		
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			ITaggedValueList list = (ITaggedValueList)argument1.AsObject;
			int listIndex = -1;
			program.Stack.Push(argument2);
			try
			{
				for (int index = 0; index < list.Count; index++)
				{
					program.Stack.Push(list[index]);
					try
					{
						TaggedValue tempValue = _equalNode.Execute(program);
						if ((!tempValue.IsNull) && (bool)tempValue.AsBool)
						{
							listIndex = index;
							break;
						}
					}
					finally
					{
						program.Stack.Pop();
					}
				}
			}
			finally
			{
				program.Stack.Pop();
			}

			list.RemoveAt(listIndex);
			return null;
		}

		protected override void InternalClone(PlanNode newNode)
		{
			base.InternalClone(newNode);

			if (_equalNode != null)
			{
				var newListRemoveNode = (ListRemoveNode)newNode;
				newListRemoveNode._equalNode = _equalNode.Clone();
			}
		}
	}
	
	// operator iEqual(const ALeftList : list, const ARightList : list) : Boolean;
	public class ListEqualNode : BinaryInstructionNode
	{
		public PlanNode _equalNode; // The equality node used to compare successive values in the lists
		
		public override void DetermineDataType(Plan plan)
		{
			DetermineModifiers(plan);
			plan.Symbols.Push(new Symbol("ALeftValue", ((Schema.ListType)Nodes[0].DataType).ElementType));
			try
			{
				plan.Symbols.Push(new Symbol("ARightValue", ((Schema.ListType)Nodes[1].DataType).ElementType));
				try
				{
					_equalNode = Compiler.CompileExpression(plan, new BinaryExpression(new IdentifierExpression("ALeftValue"), Instructions.Equal, new IdentifierExpression("ARightValue")));
				}
				finally
				{
					plan.Symbols.Pop();
				}
			}
			finally
			{
				plan.Symbols.Pop();
			}
		}
		
		protected override void InternalBindingTraversal(Plan plan, PlanNodeVisitor visitor)
		{
			base.InternalBindingTraversal(plan, visitor);
			plan.Symbols.Push(new Symbol("ALeftValue", ((Schema.ListType)Nodes[0].DataType).ElementType));
			try
			{
				plan.Symbols.Push(new Symbol("ARightValue", ((Schema.ListType)Nodes[1].DataType).ElementType));
				try
				{
					#if USEVISIT
					_equalNode = visitor.Visit(plan, _equalNode);
					#else
					_equalNode.BindingTraversal(plan, visitor);
					#endif
				}
				finally
				{
					plan.Symbols.Pop();
				}
			}
			finally
			{
				plan.Symbols.Pop();
			}
		}
		
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1, TaggedValue argument2)
		{
			ITaggedValueList leftList = (ITaggedValueList)argument1.AsObject;
			ITaggedValueList rightList = (ITaggedValueList)argument2.AsObject;
			#if NILPROPOGATION
			if ((leftList == null) || (rightList == null))
				return null;
			#endif
			
			bool listsEqual = leftList.Count == rightList.Count;
			if (listsEqual)
			{
				for (int index = 0; index < leftList.Count; index++)
				{
					program.Stack.Push(leftList[index]);
					try
					{
						program.Stack.Push(rightList[index]);
						try
						{
							TaggedValue tempValue = _equalNode.Execute(program);
							#if NILPROPOGATION
							if ((tempValue.IsNull))
								return null;
							#endif

							listsEqual = (bool)tempValue.AsBool;
							if (!listsEqual)
								break;
						}
						finally
						{
							program.Stack.Pop();
						}
					}
					finally
					{
						program.Stack.Pop();
					}
				}
			}

			return listsEqual;
		}

		protected override void InternalClone(PlanNode newNode)
		{
			base.InternalClone(newNode);

			if (_equalNode != null)
			{
				var newListEqualNode = (ListEqualNode)newNode;
				newListEqualNode._equalNode = _equalNode.Clone();
			}
		}
	}

	// operator ToTable(const AList : list) : table
	// operator ToTable(const AList : list, const AColumnName : Name) : table
	// operator ToTable(const AList : list, const AColumnName : Name, const ASequenceName : Name) : table
	public class ListToTableNode : TableNode
	{
		public const string DefaultColumnName = "value";
		public const string DefaultSequenceName = "sequence";

		private bool _isListOfRows = false;
		
		public override void DetermineDataType(Plan plan)
		{
			DetermineModifiers(plan);
			_dataType = new Schema.TableType();
			_tableVar = new Schema.ResultTableVar(this);
			_tableVar.Owner = plan.User;
			
			Schema.ListType listType = (Schema.ListType)Nodes[0].DataType;
			if (listType.ElementType is Schema.RowType)
			{
				// If given a list of rows, use the row's columns for the table
				_isListOfRows = true;
				foreach (Schema.Column column in ((Schema.RowType)listType.ElementType).Columns)
					DataType.Columns.Add(column.Copy());
			}
			else
			{
				// Determine the name for the value column
				string columnName = DefaultColumnName;
				if (Nodes.Count >= 2)
				{
					columnName = (string)plan.EvaluateLiteralArgument(Nodes[1], "AColumnName").AsString;
					SystemNameSelectorNode.CheckValidName(columnName);
				}
				
				DataType.Columns.Add(new Schema.Column(columnName, listType.ElementType));
			}

			// Determine the sequence column name
			string sequenceName = DefaultSequenceName;
			if (Nodes.Count == 3)
			{
				sequenceName = (string)plan.EvaluateLiteralArgument(Nodes[2], "ASequenceName").AsString;
				SystemNameSelectorNode.CheckValidName(sequenceName);
			}
			
			// Add sequence column and make it the key
			int sequencePrefix = 0;
			while (DataType.Columns.ContainsName(BuildName(sequenceName, sequencePrefix)))
				sequencePrefix++;
			Schema.Column sequenceColumn = new Schema.Column(BuildName(sequenceName, sequencePrefix), plan.DataTypes.SystemInteger);
			DataType.Columns.Add(sequenceColumn);
			_tableVar.EnsureTableVarColumns();
			_tableVar.Keys.Add(new Schema.Key(new Schema.TableVarColumn[] { _tableVar.Columns[sequenceColumn.Name] }));

			TableVar.DetermineRemotable(plan.CatalogDeviceSession);
			Order = Compiler.FindClusteringOrder(plan, TableVar);
			
			// Ensure the order exists in the orders list
			if (!TableVar.Orders.Contains(Order))
				TableVar.Orders.Add(Order);
		}

		private static string BuildName(string sequenceName, int sequencePrefix)
		{
			return sequenceName + (sequencePrefix == 0 ? "" : sequencePrefix.ToString());
		}
		
		public override TaggedValue InternalExecute(Program program)
		{
			LocalTable result = new LocalTable(this, program);
			try
			{
				result.Open();
				
				ITaggedValueList listValue = Nodes[0].Execute(program).AsObject as ITaggedValueList;
				try
				{
					if (_isListOfRows)
					{
						for (int index = 0; index < listValue.Count; index++)
						{
							IRow row = new Row(program.ValueManager, DataType.RowType);
							(listValue[index].AsObject as IRow).CopyTo(row);
							row[DataType.RowType.Columns.Count - 1] = index;
							result.Insert(row);
						}
					}
					else
					{
						for (int index = 0; index < listValue.Count; index++)
						{
							Row row = new Row(program.ValueManager, DataType.RowType);
							row[0] = listValue[index];
							row[1] = index;
							result.Insert(row);
						}
					}
				}
				finally
				{
					if (listValue is IDisposable)
						((IDisposable)listValue).Dispose();
				}
				
				result.First();
				
				return new TaggedValue((object)result);
			}
			catch
			{
				result.Dispose();
				throw;
			}
		}
	}
	
	// operator Distinct(const AList : list) : list
	public class DistinctListNode : UnaryInstructionNode
	{
		private Schema.Sort _equalitySort;
		public Schema.Sort EqualitySort
		{
			get { return _equalitySort; }
			set { _equalitySort = value; }
		}
		
		public override void DetermineDataType(Plan plan)
		{
			DetermineModifiers(plan);
			_dataType = new Schema.ListType(((Schema.ListType)Nodes[0].DataType).ElementType);
			_equalitySort = Compiler.GetEqualitySort(plan, ((Schema.ListType)_dataType).ElementType);
			plan.AttachDependency(_equalitySort);
		}
		
		public override TaggedValue InternalExecute(Program program, TaggedValue argument1)
		{
			ITaggedValueList sourceList = (ITaggedValueList)argument1.AsObject;
			#if NILPROPOGATION
			if (sourceList == null)
				return null;
			#endif

			// TODO: This would be better as a SetValue, but for now, managing a set to perform the distinct will have to do
			ListValue result = new ListValue(program.ValueManager, (Schema.IListType)_dataType);
			try
			{
				NativeSet set = new NativeSet((Schema.IListType)_dataType, _equalitySort);
				try
				{
					for (int index = 0; index < sourceList.Count; index++)
					{
						if (!set.Contains(program.ValueManager, sourceList[index]))
						{
							set.Insert(program.ValueManager, sourceList[index]);
							result.Add(sourceList[index]);
						}
					}
				}
				finally
				{
					set.Drop(program.ValueManager);
				}
			}
			catch
			{
				if (result is IDisposable)
					((IDisposable)result).Dispose();
				throw;
			}

			return new TaggedValue((object)result);
		}

		protected override void InternalClone(PlanNode newNode)
		{
			base.InternalClone(newNode);

			if (_equalitySort != null)
			{
				var newDistinctListNode = (DistinctListNode)newNode;
				newDistinctListNode._equalitySort = _equalitySort;
			}
		}
	}

	// operator ToList(const ATable : cursor) : list
	public class TableToListNode : InstructionNodeBase
	{
		public override void DetermineDataType(Plan plan)
		{
			if (Nodes[0].DataType is Schema.CursorType)
			{
				_dataType = new Schema.ListType(((Schema.CursorType)Nodes[0].DataType).TableType.RowType);
			}
			else
			{
				_dataType = new Schema.ListType(((Schema.ITableType)Nodes[0].DataType).RowType);
			}
		}
		
		protected bool CursorNext(Program program, Cursor cursor)
		{
			cursor.SwitchContext(program);
			try
			{
				return cursor.Table.Next();
			}
			finally
			{
				cursor.SwitchContext(program);
			}
		}
		
		protected IRow CursorSelect(Program program, Cursor cursor)
		{
			cursor.SwitchContext(program);
			try
			{
				return cursor.Table.Select();
			}
			finally
			{
				cursor.SwitchContext(program);
			}
		}

		public override TaggedValue InternalExecute(Program program)
		{
			if (Nodes[0].DataType is Schema.CursorType)
			{
				Cursor cursor = program.CursorManager.GetCursor(((CursorValue)Nodes[0].Execute(program).AsObject).ID);
				try
				{
					ListValue listValue = new ListValue(program.ValueManager, (Schema.IListType)_dataType);
					while (CursorNext(program, cursor))
						listValue.Add(new TaggedValue((object)CursorSelect(program, cursor)));

					return new TaggedValue((object)listValue);
				}
				finally
				{
					program.CursorManager.CloseCursor(cursor.ID);
				}
			}
			else
			{
				var source = Nodes[0].Execute(program);
				var sourceTable = source.Tag == TaggedValue.TagKind.Object ? source.AsObject as ITable : null;
				if (sourceTable == null)
					sourceTable = ((TableValue)source.AsObject).OpenCursor();

				try
				{
					ListValue listValue = new ListValue(program.ValueManager, (Schema.IListType)_dataType);
					while (sourceTable.Next())
					{
						listValue.Add(new TaggedValue((object)sourceTable.Select()));
					}
					return new TaggedValue((object)listValue);
				}
				finally
				{
					sourceTable.Close();
					if (source.Tag == TaggedValue.TagKind.Object && source.AsObject is TableValue)
						((TableValue)source.AsObject).Dispose();
				}
			}
		}
	}

	// ListForEachNode
	//	Nodes[0] - Iteration Expression
	//	Nodes[1] - Return Expression
	public class ListForEachNode : PlanNode
	{
		public ListForEachNode() : base()
		{
			IsBreakable = true;
		}
		
		private ForEachExpression _expression;
		public ForEachExpression Expression
		{
			get { return _expression; }
			set { _expression = value; }
		}
		
		private Schema.IDataType _variableType;
		public Schema.IDataType VariableType
		{
			get { return _variableType; }
			set { _variableType = value; }
		}
		
		private int _location;
		public int Location
		{
			get { return _location; }
			set { _location = value; }
		}

		private bool _isMany;
		public bool IsMany
		{
			get { return _isMany; }
			set { _isMany = value; }
		}
		
		protected override void InternalBindingTraversal(Plan plan, PlanNodeVisitor visitor)
		{
			#if USEVISIT
			Nodes[0] = visitor.Visit(plan, Nodes[0]);
			#else
			Nodes[0].BindingTraversal(plan, visitor);
			#endif
			if (_expression.VariableName == String.Empty)
				plan.EnterRowContext();
			try
			{
				if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
					plan.Symbols.Push(new Symbol(_expression.VariableName, _variableType));
				try
				{
					if ((_expression.VariableName != String.Empty) && !_expression.IsAllocation)
					{
						int columnIndex;
						Location = Compiler.ResolveVariableIdentifier(plan, _expression.VariableName, out columnIndex);
						if (Location < 0)
							throw new CompilerException(CompilerException.Codes.UnknownIdentifier, _expression.VariableName);
							
						if (columnIndex >= 0)
							throw new CompilerException(CompilerException.Codes.InvalidColumnBinding, _expression.VariableName);
					}

					#if USEVISIT
					Nodes[1] = visitor.Visit(plan, Nodes[1]);
					#else
					Nodes[1].BindingTraversal(plan, visitor);
					#endif
				}
				finally
				{
					if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
						plan.Symbols.Pop();
				}
			}
			finally
			{
				if (_expression.VariableName == String.Empty)
					plan.ExitRowContext();
			}
		}
		
		public override void DetermineDataType(Plan plan)
		{
			// A ForEach List Node always returns a list
			if (Nodes[1].DataType is Schema.ListType)
			{
				_isMany = true;
				_dataType = new Schema.ListType(((Schema.ListType)Nodes[1].DataType).ElementType);
			}
			else
			{
				_dataType = new Schema.ListType(Nodes[1].DataType);
			}
		}
		
		private bool CursorNext(Program program, Cursor cursor)
		{
			cursor.SwitchContext(program);
			try
			{
				return cursor.Table.Next();
			}
			finally
			{
				cursor.SwitchContext(program);
			}
		}
		
		private void CursorSelect(Program program, Cursor cursor, Row row)
		{
			cursor.SwitchContext(program);
			try
			{
				cursor.Table.Select(row);
			}
			finally
			{
				cursor.SwitchContext(program);
			}
		}
		
		public override TaggedValue InternalExecute(Program program)
		{
			ListValue listValue = new ListValue(program.ValueManager, (Schema.IListType)_dataType);
			if (Nodes[0].DataType is Schema.ICursorType)
			{
				CursorValue cursorValue = (CursorValue)Nodes[0].Execute(program).AsObject;
				Cursor cursor = program.CursorManager.GetCursor(cursorValue.ID);
				try
				{
					int stackIndex = 0;
					if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
						program.Stack.Push(null);
					else
						stackIndex = Location;
					try
					{
						using (Row row = new Row(program.ValueManager, (Schema.IRowType)_variableType))
						{
							program.Stack.Poke(stackIndex, new TaggedValue((object)row));
							try
							{
								while (CursorNext(program, cursor))
								{
									try
									{
										// Select row...
										CursorSelect(program, cursor, row);
										var returnResult = Nodes[1].Execute(program);
										if (!returnResult.IsNull)
										{
											if (returnResult.Tag == TaggedValue.TagKind.Object && returnResult.AsObject is ITaggedValueList)
											{
												try
												{
													for (int resultIndex = 0; resultIndex < ((ITaggedValueList)returnResult.AsObject).Count; resultIndex++)
													{
														listValue.Add(DataValue.CopyValue(program.ValueManager, ((ITaggedValueList)returnResult.AsObject)[resultIndex]));
													}
												}
												finally
												{
													DataValue.DisposeValue(program.ValueManager, returnResult);
												}
											}
											else
											{
												listValue.Add(returnResult);
											}
										}
									}
									catch (ContinueError) {}
								}
							}
							finally
							{
								program.Stack.Poke(stackIndex, null); // TODO: Stack imbalance if the iteration statement allocates a variable
							}
						}
					}
					finally
					{
						if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
							program.Stack.Pop();
					}
				}
				catch (BreakError) {}
				finally
				{
					program.CursorManager.CloseCursor(cursorValue.ID);
				}
			}
			else
			{
				ITaggedValueList tempValue = (ITaggedValueList)Nodes[0].Execute(program).AsObject;
				if (tempValue != null)
				{
					try
					{
						int stackIndex = 0;
						if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
							program.Stack.Push(null);
						else
							stackIndex = Location;
						
						try
						{
							for (int index = 0; index < tempValue.Count; index++)
							{
								try
								{
									// Select iteration value
									program.Stack.Poke(stackIndex, tempValue[index]);
									var returnResult = Nodes[1].Execute(program);
									if (!returnResult.IsNull)
									{
										if (returnResult.Tag == TaggedValue.TagKind.Object && returnResult.AsObject is ITaggedValueList)
										{
											try
											{
												for (int resultIndex = 0; resultIndex < ((ITaggedValueList)returnResult.AsObject).Count; resultIndex++)
												{
													listValue.Add(DataValue.CopyValue(program.ValueManager, ((ITaggedValueList)returnResult.AsObject)[resultIndex]));
												}
											}
											finally
											{
												DataValue.DisposeValue(program.ValueManager, returnResult);
											}
										}
										else
										{
											listValue.Add(returnResult);
										}
									}
								}
								catch (ContinueError) {}
							}
						}
						finally
						{
							if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
								program.Stack.Pop();
						}
					}
					catch (BreakError) {}
				}
			}

			return new TaggedValue((object)listValue);
		}
		
		public override Statement EmitStatement(EmitMode mode)
		{
			ForEachExpression expression = new ForEachExpression();
			expression.IsAllocation = _expression.IsAllocation;
			expression.VariableName = _expression.VariableName;
			if (Nodes[0] is CursorNode)
			{
				CursorSelectorExpression cursorSelectorExpression = (CursorSelectorExpression)Nodes[0].EmitStatement(mode);
				expression.Expression = cursorSelectorExpression.CursorDefinition;
			}
			else
				expression.Expression = new CursorDefinition((Expression)Nodes[0].EmitStatement(mode));
			
			expression.Return = (Expression)Nodes[1].EmitStatement(mode);	
			
			return expression;
		}
	}

	// TableForEachNode -- Used when the source is a table and the return is a row
	//	Nodes[0] - Iteration Expression
	//	Nodes[1] - Return Expression
	public class TableForEachNode : TableNode
	{
		public TableForEachNode() : base()
		{
			IsBreakable = true;
		}
		
		private ForEachExpression _expression;
		public ForEachExpression Expression
		{
			get { return _expression; }
			set { _expression = value; }
		}
		
		private Schema.IDataType _variableType;
		public Schema.IDataType VariableType
		{
			get { return _variableType; }
			set { _variableType = value; }
		}
		
		private int _location;
		public int Location
		{
			get { return _location; }
			set { _location = value; }
		}
		
		protected override void InternalBindingTraversal(Plan plan, PlanNodeVisitor visitor)
		{
			#if USEVISIT
			Nodes[0] = visitor.Visit(plan, Nodes[0]);
			#else
			Nodes[0].BindingTraversal(plan, visitor);
			#endif
			if (_expression.VariableName == String.Empty)
				plan.EnterRowContext();
			try
			{
				if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
					plan.Symbols.Push(new Symbol(_expression.VariableName, _variableType));
				try
				{
					if ((_expression.VariableName != String.Empty) && !_expression.IsAllocation)
					{
						int columnIndex;
						Location = Compiler.ResolveVariableIdentifier(plan, _expression.VariableName, out columnIndex);
						if (Location < 0)
							throw new CompilerException(CompilerException.Codes.UnknownIdentifier, _expression.VariableName);
							
						if (columnIndex >= 0)
							throw new CompilerException(CompilerException.Codes.InvalidColumnBinding, _expression.VariableName);
					}

					#if USEVISIT
					Nodes[1] = visitor.Visit(plan, Nodes[1]);
					#else
					Nodes[1].BindingTraversal(plan, visitor);
					#endif
				}
				finally
				{
					if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
						plan.Symbols.Pop();
				}
			}
			finally
			{
				if (_expression.VariableName == String.Empty)
					plan.ExitRowContext();
			}
		}
		
		public override void DetermineDataType(Plan plan)
		{
			DetermineModifiers(plan);
			// A ForEach TableNode returns a table of the same type as the row type of the return
			_dataType = new Schema.TableType();
			_tableVar = new Schema.ResultTableVar(this);
			_tableVar.Owner = plan.User;

			Schema.RowType rowType = (Schema.RowType)Nodes[1].DataType;
			foreach (Schema.Column column in rowType.Columns)
				DataType.Columns.Add(column.Copy());

			_tableVar.EnsureTableVarColumns();

			Schema.Key key = new Schema.Key();
			key.IsInherited = true;
			foreach (Schema.TableVarColumn column in TableVar.Columns)
				key.Columns.Add(column);
			TableVar.Keys.Add(key);

			TableVar.DetermineRemotable(plan.CatalogDeviceSession);
			Order = Compiler.FindClusteringOrder(plan, TableVar);
			
			// Ensure the order exists in the orders list
			if (!TableVar.Orders.Contains(Order))
				TableVar.Orders.Add(Order);
		}
		
		private bool CursorNext(Program program, Cursor cursor)
		{
			cursor.SwitchContext(program);
			try
			{
				return cursor.Table.Next();
			}
			finally
			{
				cursor.SwitchContext(program);
			}
		}
		
		private void CursorSelect(Program program, Cursor cursor, Row row)
		{
			cursor.SwitchContext(program);
			try
			{
				cursor.Table.Select(row);
			}
			finally
			{
				cursor.SwitchContext(program);
			}
		}

		// TODO: Convert this to pipelined execution when possible...
		public override TaggedValue InternalExecute(Program program)
		{
			LocalTable result = new LocalTable(this, program);
			try
			{
				result.Open();
				
				if (Nodes[0].DataType is Schema.ICursorType)
				{
					CursorValue cursorValue = (CursorValue)Nodes[0].Execute(program).AsObject;
					Cursor cursor = program.CursorManager.GetCursor(cursorValue.ID);
					try
					{
						int stackIndex = 0;
						if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
							program.Stack.Push(null);
						else
							stackIndex = Location;
						try
						{
							using (Row row = new Row(program.ValueManager, (Schema.IRowType)_variableType))
							{
								program.Stack.Poke(stackIndex, new TaggedValue((object)row));
								try
								{
									while (CursorNext(program, cursor))
									{
										try
										{
											// Select row...
											CursorSelect(program, cursor, row);
											var resultRow = Nodes[1].Execute(program).AsObject as IRow;
											if (resultRow != null)
												result.Insert(resultRow);
											
										}
										catch (ContinueError) {}
									}
								}
								finally
								{
									program.Stack.Poke(stackIndex, null); // TODO: Stack imbalance if the iteration statement allocates a variable
								}
							}
						}
						finally
						{
							if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
								program.Stack.Pop();
						}
					}
					catch (BreakError) {}
					finally
					{
						program.CursorManager.CloseCursor(cursorValue.ID);
					}
				}
				else
				{
					ITaggedValueList tempValue = (ITaggedValueList)Nodes[0].Execute(program).AsObject;
					if (tempValue != null)
					{
						try
						{
							int stackIndex = 0;
							if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
								program.Stack.Push(null);
							else
								stackIndex = Location;
						
							try
							{
								for (int index = 0; index < tempValue.Count; index++)
								{
									try
									{
										// Select iteration value
										program.Stack.Poke(stackIndex, tempValue[index]);
										var resultRow = Nodes[1].Execute(program).AsObject as IRow;
										if (resultRow != null)
											result.Insert(resultRow);
									}
									catch (ContinueError) {}
								}
							}
							finally
							{
								if ((_expression.VariableName == String.Empty) || _expression.IsAllocation)
									program.Stack.Pop();
							}
						}
						catch (BreakError) {}
					}
				}

				
				result.First();
				
				return new TaggedValue((object)result);
			}
			catch
			{
				result.Dispose();
				throw;
			}
		}
		
		public override Statement EmitStatement(EmitMode mode)
		{
			ForEachExpression expression = new ForEachExpression();
			expression.IsAllocation = _expression.IsAllocation;
			expression.VariableName = _expression.VariableName;
			if (Nodes[0] is CursorNode)
			{
				CursorSelectorExpression cursorSelectorExpression = (CursorSelectorExpression)Nodes[0].EmitStatement(mode);
				expression.Expression = cursorSelectorExpression.CursorDefinition;
			}
			else
				expression.Expression = new CursorDefinition((Expression)Nodes[0].EmitStatement(mode));
			
			expression.Return = (Expression)Nodes[1].EmitStatement(mode);	
			
			return expression;
		}
	}
}
