/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
namespace Alphora.Dataphor.DAE.Language.D4
{
	using System;
	using System.Text;
	
	using Alphora.Dataphor.DAE.Language;
	
	public class D4TextEmitter : BasicTextEmitter
	{
		public D4TextEmitter() : base()
		{
			_emitMode = EmitMode.ForCopy;
		}
		
		public D4TextEmitter(EmitMode emitMode) : base()
		{
			_emitMode = emitMode;
		}
		
		private EmitMode _emitMode;
		public EmitMode EmitMode
		{
			get { return _emitMode; }
			set { _emitMode = value; }
		}
		
		private void EmitTags(Tags tags, bool staticValue)
		{
			if (tags.Count > 2)
			{
				NewLine();
				IncreaseIndent();
				Indent();
				if (staticValue)
				{
					Append(Keywords.Static);
					Space();
				}
				Append(Keywords.Tags);
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				Space();
				NewLine();
				IncreaseIndent();
				Indent();
			}
			else
			{
				if (staticValue)
				{
					Space();
					Append(Keywords.Static);
				}
				Space();
				Append(Keywords.Tags);
				Space();
				Append(Keywords.BeginList);
				Space();
			}
			
			bool first = true;
			#if USEHASHTABLEFORTAGS
			foreach (Tag tag in ATags)
			{
			#else
			Tag tag;
			for (int index = 0; index < tags.Count; index++)
			{
				tag = tags[index];
			#endif
				if (!first)
					EmitListSeparator();
				else
					first = false;
				
				if (tags.Count > 2)
				{
					NewLine();
					Indent();
				}
				Append(tag.Name);
				Space();
				Append(Keywords.Equal);
				Space();
				Append(@"""");
				Append(tag.Value.Replace(@"""", @""""""));
				Append(@"""");
			}
			if (tags.Count > 2)
			{
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
				DecreaseIndent();
			}
			else
			{
				Space();
				Append(Keywords.EndList);
			}
		}

		protected virtual void EmitMetaData(MetaData metaData)
		{
			if (metaData != null)
			{
				// Emit dynamic tags
				Tags tags = new Tags();
				#if USEHASHTABLEFORTAGS
				foreach (Tag tag in AMetaData.Tags)
				{
				#else
				Tag tag;
				for (int index = 0; index < metaData.Tags.Count; index++)
				{
					tag = metaData.Tags[index];
				#endif
					if ((!tag.IsStatic) && ((_emitMode == EmitMode.ForRemote) || !(/*AMetaData.Tags.IsReference(LTag.Name) || */tag.IsInherited)))
						tags.Add(tag);
				}
				
				if (tags.Count > 0)
					EmitTags(tags, false);
				
				// Emit static tags
				tags = new Tags();
				#if USEHASHTABLEFORTAGS
				foreach (Tag tag2 in AMetaData.Tags)
				{
				#else
				for (int index = 0; index < metaData.Tags.Count; index++)
				{
					tag = metaData.Tags[index];
				#endif
					if (tag.IsStatic)
						tags.Add(tag);
				}
				
				if (tags.Count > 0)
					EmitTags(tags, true);
			}
		}
		
		protected virtual void EmitAlterMetaData(AlterMetaData alterMetaData)
		{
			if (alterMetaData != null)
			{
				Tags createTags = alterMetaData.CreateTags;
				Tags alterTags = alterMetaData.AlterTags;
				Tags dropTags = alterMetaData.DropTags;
				if (((createTags.Count > 0) || (alterTags.Count > 0) || (dropTags.Count > 0)))
				{
					Space();
					Append(Keywords.Alter);
					Space();
					Append(Keywords.Tags);
					Space();
					Append(Keywords.BeginList);
					Space();
					bool first = true;
					#if USEHASHTABLEFORTAGS
					foreach (Tag tag in createTags)
					{
					#else
					Tag tag;
					for (int index = 0; index < createTags.Count; index++)
					{
						tag = createTags[index];
					#endif
						if (!first)
							EmitListSeparator();
						else
							first = false;
						Append(Keywords.Create);
						Space();
						Append(tag.IsStatic ? Keywords.Static : Keywords.Dynamic);
						Space();
						Append(tag.Name);
						Space();
						Append(Keywords.Equal);
						Space();
						Append(@"""""");
						Append(tag.Value.Replace(@"""", @""""""));
						Append(@"""""");
					}
					
					#if USEHASHTABLEFORTAGS
					foreach (Tag tag in alterTags)
					{
					#else
					for (int index = 0; index < alterTags.Count; index++)
					{
						tag = alterTags[index];
					#endif
						if (!first)
							EmitListSeparator();
						else
							first = false;

						Append(Keywords.Alter);
						Space();
						Append(tag.IsStatic ? Keywords.Static : Keywords.Dynamic);
						Space();
						Append(tag.Name);
						Space();
						Append(Keywords.Equal);
						Space();
						Append(@"""""");
						Append(tag.Value.Replace(@"""", @""""""));
						Append(@"""""");
					}
					
					#if USEHASHTABLEFORTAGS
					foreach (Tag tag in dropTags)
					{
					#else
					for (int index = 0; index < dropTags.Count; index++)
					{
						tag = dropTags[index];
					#endif
						if (!first)
							EmitListSeparator();
						else
							first = false;
						Append(Keywords.Drop);
						Space();
						Append(tag.Name);
					}
					Space();
					Append(Keywords.EndList);
				}
			}
		}
		
		protected virtual void EmitLanguageModifiers(Statement statement)
		{
			if ((statement.Modifiers != null) && (statement.Modifiers.Count > 0))
			{
				Space();
				Append(D4.Keywords.With);
				Space();
				Append(D4.Keywords.BeginList);
				Space();
				for (int index = 0; index < statement.Modifiers.Count; index++)
				{
					if (index > 0)
					{
						Append(D4.Keywords.ListSeparator);
						Space();
					}
					Append(statement.Modifiers[index].Name);
					Space();
					Append(D4.Keywords.Equal);
					Space();
					Append(@"""""");
					Append(statement.Modifiers[index].Value);
					Append(@"""""");
				}
				Space();
				Append(D4.Keywords.EndList);
			}
		}
		
		protected override void EmitExpression(Expression expression)
		{
			if ((expression.Modifiers != null) && (expression.Modifiers.Count > 0))
				Append(Keywords.BeginGroup);

			bool emitModifiers = true;
			if (expression is QualifierExpression)
				EmitQualifierExpression((QualifierExpression)expression);
			else if (expression is AsExpression)
				EmitAsExpression((AsExpression)expression);
			else if (expression is IsExpression)
				EmitIsExpression((IsExpression)expression);
			#if CALCULESQUE
			else if (AExpression is NamedExpression)
				EmitNamedExpression((NamedExpression)AExpression);
			#endif
			else if (expression is ParameterExpression)
				EmitParameterExpression((ParameterExpression)expression);
			else if (expression is D4IndexerExpression)
				EmitIndexerExpression((D4IndexerExpression)expression);
			else if (expression is IfExpression)
				EmitIfExpression((IfExpression)expression);
			else if (expression is ForEachExpression)
				EmitForEachExpression((ForEachExpression)expression);
			else if (expression is RowSelectorExpressionBase)
				EmitRowSelectorExpressionBase((RowSelectorExpressionBase)expression);
			else if (expression is RowExtractorExpressionBase)
				EmitRowExtractorExpressionBase((RowExtractorExpressionBase)expression);
			else if (expression is ColumnExtractorExpression)
				EmitColumnExtractorExpression((ColumnExtractorExpression)expression);
			else if (expression is ListSelectorExpression)
				EmitListSelectorExpression((ListSelectorExpression)expression);
			else if (expression is CursorSelectorExpression)
				EmitCursorSelectorExpression((CursorSelectorExpression)expression);
			else if (expression is CursorDefinition)
				EmitCursorDefinition((CursorDefinition)expression);
			else if (expression is ExplodeColumnExpression)
				EmitExplodeColumnExpression((ExplodeColumnExpression)expression);
			else if (expression is AdornExpression)
			{
				EmitAdornExpression((AdornExpression)expression);
				emitModifiers = false;
			}
			else if (expression is RedefineExpression)
			{
				EmitRedefineExpression((RedefineExpression)expression);
				emitModifiers = false;
			}
			else if (expression is OnExpression)
			{
				EmitOnExpression((OnExpression)expression);
				emitModifiers = false;
			}
			else if (expression is RenameAllExpression)
			{
				EmitRenameAllExpression((RenameAllExpression)expression);
				emitModifiers = false;
			}
			else if (expression is TableSelectorExpressionBase)
				EmitTableSelectorExpressionBase((TableSelectorExpressionBase)expression);
			else if (expression is RestrictExpression)
			{
				EmitRestrictExpression((RestrictExpression)expression);
				emitModifiers = false;
			}
			else if (expression is ProjectExpression)
			{
				EmitProjectExpression((ProjectExpression)expression);
				emitModifiers = false;
			}
			else if (expression is RemoveExpression)
			{
				EmitRemoveExpression((RemoveExpression)expression);
				emitModifiers = false;
			}
			else if (expression is ExtendExpression)
			{
				EmitExtendExpression((ExtendExpression)expression);
				emitModifiers = false;
			}
			else if (expression is SpecifyExpression)
			{
				EmitSpecifyExpression((SpecifyExpression)expression);
				emitModifiers = false;
			}
			else if (expression is RenameExpression)
			{
				EmitRenameExpression((RenameExpression)expression);
				emitModifiers = false;
			}
			else if (expression is AggregateExpression)
			{
				EmitAggregateExpression((AggregateExpression)expression);
				emitModifiers = false;
			}
			else if (expression is BaseOrderExpression)
				EmitBaseOrderExpression((BaseOrderExpression)expression);
			else if (expression is QuotaExpression)
			{
				EmitQuotaExpression((QuotaExpression)expression);
				emitModifiers = false;
			}
			else if (expression is ExplodeExpression)
			{
				EmitExplodeExpression((ExplodeExpression)expression);
				emitModifiers = false;
			}
			else if (expression is BinaryTableExpression)
			{
				EmitBinaryTableExpression((BinaryTableExpression)expression);
				emitModifiers = false;
			}
			else
				base.EmitExpression(expression);

			if (emitModifiers)
				EmitLanguageModifiers(expression);

			if ((expression.Modifiers != null) && (expression.Modifiers.Count > 0))
				Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitQualifierExpression(QualifierExpression expression)
		{
			EmitExpression(expression.LeftExpression);
			Append(Keywords.Qualifier);
			EmitExpression(expression.RightExpression);
		}
		
		protected virtual void EmitParameterExpression(ParameterExpression expression)
		{
			if (expression.Modifier == Modifier.Var)
			{
				Append(Keywords.Var);
				Space();
			}
			EmitExpression(expression.Expression);
		}
		
		protected virtual void EmitIndexerExpression(D4IndexerExpression expression)
		{
			EmitExpression(expression.Expression);
			Append(Keywords.BeginIndexer);
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitExpression(expression.Expressions[index]);
			}
			
			if (expression.HasByClause)
			{
				Space();
				Append(Keywords.By);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < expression.ByClause.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					EmitKeyColumnDefinition(expression.ByClause[index]);
				}
				if (expression.ByClause.Count > 0)
				{
					Space();
					Append(Keywords.EndList);
				}
				else
				{
					Append(Keywords.EndList);
				}
			}
			
			Append(Keywords.EndIndexer);
		}
		
		protected virtual void EmitIfExpression(IfExpression expression)
		{
			Append(Keywords.BeginGroup);
			Append(Keywords.If);
			Space();
			EmitExpression(expression.Expression);
			Space();
			Append(Keywords.Then);
			Space();
			EmitExpression(expression.TrueExpression);
			Space();
			Append(Keywords.Else);
			Space();
			EmitExpression(expression.FalseExpression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitAdornExpression(AdornExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Adorn);
			NewLine();
			Indent();
			if 
			(
				(expression.Expressions.Count > 0) || 
				(expression.Constraints.Count > 0) || 
				(expression.Orders.Count > 0) || 
				(expression.AlterOrders.Count > 0) ||
				(expression.DropOrders.Count > 0) ||
				(expression.Keys.Count > 0) || 
				(expression.AlterKeys.Count > 0) ||
				(expression.DropKeys.Count > 0) ||
				(expression.References.Count > 0) ||
				(expression.AlterReferences.Count > 0) ||
				(expression.DropReferences.Count > 0)
			)
			{
				Append(Keywords.BeginList);
				IncreaseIndent();																   
				bool first = true;
				for (int index = 0; index < expression.Expressions.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAdornColumnExpression(expression.Expressions[index]);
				}
				for (int index = 0; index < expression.Constraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateConstraintDefinition(expression.Constraints[index]);
				}
				for (int index = 0; index < expression.Orders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitOrderDefinition(expression.Orders[index]);
				}
				for (int index = 0; index < expression.AlterOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterOrderDefinition(expression.AlterOrders[index]);
				}
				for (int index = 0; index < expression.DropOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropOrderDefinition(expression.DropOrders[index]);
				}
				for (int index = 0; index < expression.Keys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitKeyDefinition(expression.Keys[index]);
				}
				for (int index = 0; index < expression.AlterKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterKeyDefinition(expression.AlterKeys[index]);
				}
				for (int index = 0; index < expression.DropKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropKeyDefinition(expression.DropKeys[index]);
				}
				for (int index = 0; index < expression.References.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitReferenceDefinition(expression.References[index]);
				}
				for (int index = 0; index < expression.AlterReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterReferenceDefinition(expression.AlterReferences[index]);
				}
				for (int index = 0; index < expression.DropReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropReferenceDefinition(expression.DropReferences[index]);
				}
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitMetaData(expression.MetaData);
			EmitAlterMetaData(expression.AlterMetaData);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitAdornColumnExpression(AdornColumnExpression expression)
		{
			Append(expression.ColumnName);
			
			if (expression.ChangeNilable)
			{
				if (expression.IsNilable)
				{
					Space();
					Append(Keywords.Nil);
				}
				else
				{
					Space();
					Append(Keywords.Not);
					Space();
					Append(Keywords.Nil);
				}
			}

			bool first = true;			
			if ((expression.Default != null) || (expression.Constraints.Count > 0))
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				
				if (expression.Default != null)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;

					NewLine();
					Indent();
					EmitDefaultDefinition(expression.Default);
				}
					
				for (int index = 0; index < expression.Constraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitConstraintDefinition(expression.Constraints[index]);
				}
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitMetaData(expression.MetaData);
			EmitAlterMetaData(expression.AlterMetaData);
		}
		
		protected virtual void EmitRedefineExpression(RedefineExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Redefine);
			NewLine();
			Indent();
			Append(Keywords.BeginList);
			IncreaseIndent();
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitRedefineColumnExpression(expression.Expressions[index]);
			}
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitRedefineColumnExpression(NamedColumnExpression expression)
		{
			Append(expression.ColumnAlias);
			Space();
			Append(Keywords.Assign);
			Space();
			EmitExpression(expression.Expression);
		}
		
		protected virtual void EmitOnExpression(OnExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.On);
			Space();
			Append(expression.ServerName);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitRenameAllExpression(RenameAllExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Rename);
			Space();
			Append(expression.Identifier);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitIsExpression(IsExpression expression)
		{
			Append(Keywords.BeginGroup);
			EmitExpression(expression.Expression);
			Space();
			Append(Keywords.Is);
			Space();
			EmitTypeSpecifier(expression.TypeSpecifier);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitAsExpression(AsExpression expression)
		{
			Append(Keywords.BeginGroup);
			EmitExpression(expression.Expression);
			Space();
			Append(Keywords.As);
			Space();
			EmitTypeSpecifier(expression.TypeSpecifier);
			Append(Keywords.EndGroup);
		}
		
		#if CALCULESQUE
		protected virtual void EmitNamedExpression(NamedExpression AExpression)
		{
			EmitExpression(AExpression.Expression);
			AppendFormat(" {0}", AExpression.Name);
		}
		#endif
		
		protected virtual void EmitTableSelectorExpressionBase(TableSelectorExpressionBase expression)
		{
			Append(Keywords.Table);
			if (expression.TypeSpecifier != null)
			{
				Space();
				Append(Keywords.Of);
				Space();
				if (expression.TypeSpecifier is TableTypeSpecifier)
				{
					TableTypeSpecifier typeSpecifier = (TableTypeSpecifier)expression.TypeSpecifier;
					Append(Keywords.BeginList);
					Space();
					for (int index = 0; index < typeSpecifier.Columns.Count; index++)
					{
						if (index > 0)
							EmitListSeparator();
						EmitNamedTypeSpecifier(typeSpecifier.Columns[index]);
					}
					Space();
					Append(Keywords.EndList);
				}
				else
					EmitTypeSpecifier(expression.TypeSpecifier);
			}
			
			NewLine();
			Indent();
			Append(Keywords.BeginList);
			IncreaseIndent();
			
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitExpression(expression.Expressions[index]);
			}
			
			for (int index = 0; index < expression.Keys.Count; index++)
			{
				if ((expression.Expressions.Count > 0) || (index > 0))
					EmitListSeparator();
				NewLine();
				Indent();
				EmitKeyDefinition(expression.Keys[index]);
			}

			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndList);
		}
		
		protected virtual void EmitRowSelectorExpressionBase(RowSelectorExpressionBase expression)
		{
			Append(Keywords.Row);

			if (expression.TypeSpecifier != null)
			{
				Space();
				Append(Keywords.Of);
				Space();
				if (expression.TypeSpecifier is RowTypeSpecifier)
				{
					RowTypeSpecifier typeSpecifier = (RowTypeSpecifier)expression.TypeSpecifier;
					Append(Keywords.BeginList);
					Space();
					for (int index = 0; index < typeSpecifier.Columns.Count; index++)
					{
						if (index > 0)
							EmitListSeparator();
						EmitNamedTypeSpecifier(typeSpecifier.Columns[index]);
					}
					Space();
					Append(Keywords.EndList);
				}
				else
					EmitTypeSpecifier(expression.TypeSpecifier);
			}

			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitNamedColumnExpression(expression.Expressions[index]);
			}
			Space();
			Append(Keywords.EndList);
		}
		
		protected virtual void EmitRowExtractorExpressionBase(RowExtractorExpressionBase expression)
		{
			Append(Keywords.BeginGroup);
			Append(Keywords.Row);
			Space();
			Append(Keywords.From);
			Space();
			EmitExpression(expression.Expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitColumnExtractorExpression(ColumnExtractorExpression expression)
		{
			Append(Keywords.BeginGroup);
			if (expression.Columns.Count == 1)
			{
				Append(expression.Columns[0].ColumnName);
				Space();
				Append(Keywords.From);
				Space();
			}
			else
			{
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < expression.Columns.Count; index++)
				{
					if (index > 0)
					{
						Append(Keywords.ListSeparator);
						Space();
					}
					Append(expression.Columns[index].ColumnName);
				}
				Space();
				Append(Keywords.EndList);
				Space();
				Append(Keywords.From);
				Space();
			}
			EmitExpression(expression.Expression);
			
			if (expression.HasByClause)
			{
				Space();
				Append(Keywords.Order);
				Space();
				Append(Keywords.By);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < expression.OrderColumns.Count; index++)
				{
					if (index > 0)
					{
						Append(Keywords.ListSeparator);
						Space();
					}
					EmitOrderColumnDefinition(expression.OrderColumns[index]);
				}
				Space();
				Append(Keywords.EndList);
			}
			
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitListSelectorExpression(ListSelectorExpression expression)
		{
			if (expression.TypeSpecifier != null)
				EmitListTypeSpecifier((ListTypeSpecifier)expression.TypeSpecifier);
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitExpression(expression.Expressions[index]);
			}
			Space();
			Append(Keywords.EndList);
		}
		
		protected virtual void EmitCursorDefinition(CursorDefinition expression)
		{
			EmitExpression(expression.Expression);
			if (expression.Capabilities != 0)
			{
				NewLine();
				Indent();
				Append(Keywords.Capabilities);
				Space();
				Append(Keywords.BeginList);
				Space();
				bool first = true;
				CursorCapability capability;
				for (int index = 0; index < 7; index++)
				{
					capability = (CursorCapability)Math.Pow(2, index);
					if ((expression.Capabilities & capability) != 0)
					{
						if (!first)
							EmitListSeparator();
						else
							first = false;
							
						Append(capability.ToString().ToLower());
					}
				}
				Space();
				Append(Keywords.EndList);
			}

			if (expression.Isolation != CursorIsolation.None)
			{
				NewLine();
				Indent();
				Append(Keywords.Isolation);
				Space();
				Append(expression.Isolation.ToString().ToLower());
			}
			
			if (expression.SpecifiesType)
			{
				NewLine();
				Indent();
				Append(Keywords.Type);
				Space();
				Append(expression.CursorType.ToString().ToLower());
			}
		}
		
		protected virtual void EmitCursorSelectorExpression(CursorSelectorExpression expression)
		{
			Append(Keywords.Cursor);
			NewLine();
			Indent();
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			EmitCursorDefinition(expression.CursorDefinition);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitRestrictExpression(RestrictExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Where);
			Space();
			EmitExpression(expression.Condition);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitColumnExpression(ColumnExpression expression)
		{
			Append(expression.ColumnName);
		}
		
		protected virtual void EmitProjectExpression(ProjectExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Over);
			Space();
			Append(Keywords.BeginList);
			Space();

			for (int index = 0; index < expression.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitColumnExpression(expression.Columns[index]);
			}

			Space();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitRemoveExpression(RemoveExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Remove);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < expression.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitColumnExpression(expression.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitNamedColumnExpression(NamedColumnExpression expression)
		{
			EmitExpression(expression.Expression);
			Space();
			Append(expression.ColumnAlias);
			EmitMetaData(expression.MetaData);
		}
		
		protected virtual void EmitExtendExpression(ExtendExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Add);
			NewLine();
			Indent();
			Append(Keywords.BeginList);
			IncreaseIndent();
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitNamedColumnExpression(expression.Expressions[index]);
			}
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitSpecifyExpression(SpecifyExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.BeginList);
			IncreaseIndent();
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitNamedColumnExpression(expression.Expressions[index]);
			}
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitRenameColumnExpression(RenameColumnExpression expression)
		{
			Append(expression.ColumnName);
			Space();
			Append(expression.ColumnAlias);
			EmitMetaData(expression.MetaData);
		}
		
		protected virtual void EmitRenameExpression(RenameExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Rename);
			NewLine();
			Indent();
			Append(Keywords.BeginList);
			IncreaseIndent();
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitRenameColumnExpression(expression.Expressions[index]);
			}
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitAggregateColumnExpression(AggregateColumnExpression expression)
		{
			Append(expression.AggregateOperator);
			Append(Keywords.BeginGroup);
			if (expression.Distinct)
			{
				Append(Keywords.Distinct);
				Space();
			}
			for (int index = 0; index < expression.Columns.Count; index++)
			{
				if (index > 0)
				{
					Append(Keywords.ListSeparator);
					Space();
				}
				Append(expression.Columns[index].ColumnName);
			}

			if (expression.HasByClause)
			{
				Append(Keywords.Order);
				Space();
				Append(Keywords.By);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < expression.OrderColumns.Count; index++)
				{
					if (index > 0)
					{
						Append(Keywords.ListSeparator);
						Space();
					}
					EmitOrderColumnDefinition(expression.OrderColumns[index]);
				}
				Space();
				Append(Keywords.EndList);
			}

			Append(Keywords.EndGroup);
			Space();
			Append(expression.ColumnAlias);
			EmitMetaData(expression.MetaData);
		}
		
		protected virtual void EmitAggregateExpression(AggregateExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Group);
			IncreaseIndent();
			if (expression.ByColumns.Count > 0)
			{
				NewLine();
				Indent();
				Append(Keywords.By);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < expression.ByColumns.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					EmitColumnExpression(expression.ByColumns[index]);
				}
				Space();
				Append(Keywords.EndList);
			}
			NewLine();
			Indent();
			Append(Keywords.Add);
			NewLine();
			Indent();
			Append(Keywords.BeginList);
			IncreaseIndent();
			for (int index = 0; index < expression.ComputeColumns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitAggregateColumnExpression(expression.ComputeColumns[index]);
			}
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitBaseOrderExpression(BaseOrderExpression expression)
		{
			if (expression is OrderExpression)
				EmitOrderExpression((OrderExpression)expression);
			else if (expression is BrowseExpression)
				EmitBrowseExpression((BrowseExpression)expression);
			else
				throw new LanguageException(LanguageException.Codes.UnknownExpressionClass, expression.GetType().Name);
		}
		
		protected virtual void EmitOrderExpression(OrderExpression expression)
		{
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Order);
			Space();
			Append(Keywords.By);
			Space();
			Append(Keywords.BeginList);
			for (int index = 0; index < expression.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(expression.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			EmitIncludeColumnExpression(expression.SequenceColumn, Schema.TableVarColumnType.Sequence);
			DecreaseIndent();
		}
		
		protected virtual void EmitBrowseExpression(BrowseExpression expression)
		{
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Browse);
			Space();
			Append(Keywords.By);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < expression.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(expression.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			DecreaseIndent();
		}

		protected virtual void EmitQuotaExpression(QuotaExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Return);
			Space();
			EmitExpression(expression.Quota);
			Space();
			Append(Keywords.By);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < expression.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(expression.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitExplodeColumnExpression(ExplodeColumnExpression expression)
		{
			Append(Keywords.Parent);
			Append(Keywords.Qualifier);
			Append(expression.ColumnName);
		}
		
		protected virtual void EmitIncludeColumnExpression(IncludeColumnExpression expression, Schema.TableVarColumnType columnType)
		{
			if (expression != null)
			{
				Space();
				Append(Keywords.Include);
				Space();
				switch (columnType)
				{
					case Schema.TableVarColumnType.Sequence: Append(Keywords.Sequence); break;
					case Schema.TableVarColumnType.Level: Append(Keywords.Level); break;
					case Schema.TableVarColumnType.RowExists: Append(Keywords.RowExists); break;
				}
				if (expression.ColumnAlias != String.Empty)
				{
					Space();
					Append(expression.ColumnAlias);
				}
				EmitMetaData(expression.MetaData);
			}
		}
		
		protected virtual void EmitExplodeExpression(ExplodeExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.Expression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Explode);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.By);
			Space();
			EmitExpression(expression.ByExpression);
			NewLine();
			Indent();
			Append(Keywords.Where);
			Space();
			EmitExpression(expression.RootExpression);

			if (expression.HasOrderByClause)
			{
				Space();
				Append(Keywords.Order);
				Space();
				Append(Keywords.By);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < expression.OrderColumns.Count; index++)
				{
					if (index > 0)
					{
						Append(Keywords.ListSeparator);
						Space();
					}
					EmitOrderColumnDefinition(expression.OrderColumns[index]);
				}
				Space();
				Append(Keywords.EndList);
			}
			
			if (expression.LevelColumn != null)
			{
				NewLine();
				Indent();
				EmitIncludeColumnExpression(expression.LevelColumn, Schema.TableVarColumnType.Level);
			}
			
			if (expression.SequenceColumn != null)
			{
				NewLine();
				Indent();
				EmitIncludeColumnExpression(expression.SequenceColumn, Schema.TableVarColumnType.Sequence);
			}

			DecreaseIndent();
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitBinaryTableExpression(BinaryTableExpression expression)
		{
			if (expression is JoinExpression)
				EmitJoinExpression((JoinExpression)expression);
			else if (expression is HavingExpression)
				EmitHavingExpression((HavingExpression)expression);
			else if (expression is WithoutExpression)
				EmitWithoutExpression((WithoutExpression)expression);
			else if (expression is UnionExpression)
				EmitUnionExpression((UnionExpression)expression);
			else if (expression is IntersectExpression)
				EmitIntersectExpression((IntersectExpression)expression);
			else if (expression is DifferenceExpression)
				EmitDifferenceExpression((DifferenceExpression)expression);
			else if (expression is ProductExpression)
				EmitProductExpression((ProductExpression)expression);
			else if (expression is DivideExpression)
				EmitDivideExpression((DivideExpression)expression);
			else
				throw new LanguageException(LanguageException.Codes.UnknownExpressionClass, expression.GetType().Name);
		}
		
		protected virtual void EmitUnionExpression(UnionExpression expression)
		{
			Append(Keywords.BeginGroup);
			EmitExpression(expression.LeftExpression);
			Space();
			Append(Keywords.Union);
			Space();
			EmitExpression(expression.RightExpression);
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitIntersectExpression(IntersectExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Intersect);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitDifferenceExpression(DifferenceExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Minus);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitProductExpression(ProductExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Times);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitDivideExpression(DivideExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Divide);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitJoinExpression(JoinExpression expression)
		{
			if (expression is OuterJoinExpression)
				EmitOuterJoinExpression((OuterJoinExpression)expression);
			else if (expression is InnerJoinExpression)
				EmitInnerJoinExpression((InnerJoinExpression)expression);
			else
				throw new LanguageException(LanguageException.Codes.UnknownExpressionClass, expression.GetType().Name);
		}
		
		protected virtual void EmitHavingExpression(HavingExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Having);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);
			if (expression.Condition != null)
			{
				NewLine();
				Indent();
				Append(Keywords.By);
				Space();
				EmitExpression(expression.Condition);
			}
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitWithoutExpression(WithoutExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Without);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);
			if (expression.Condition != null)
			{
				NewLine();
				Indent();
				Append(Keywords.By);
				Space();
				EmitExpression(expression.Condition);
			}
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitInnerJoinExpression(InnerJoinExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(expression.IsLookup ? Keywords.Lookup : Keywords.Join);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);
			if (expression.Condition != null)
			{
				NewLine();
				Indent();
				Append(Keywords.By);
				Space();
				EmitExpression(expression.Condition);
			}
			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitOuterJoinExpression(OuterJoinExpression expression)
		{
			if (expression is LeftOuterJoinExpression)
				EmitLeftOuterJoinExpression((LeftOuterJoinExpression)expression);
			else if (expression is RightOuterJoinExpression)
				EmitRightOuterJoinExpression((RightOuterJoinExpression)expression);
			else
				throw new LanguageException(LanguageException.Codes.UnknownExpressionClass, expression.GetType().Name);
		}
		
		protected virtual void EmitLeftOuterJoinExpression(LeftOuterJoinExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Left);
			Space();
			Append(expression.IsLookup ? Keywords.Lookup : Keywords.Join);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);

			if (expression.Condition != null)
			{
				NewLine();
				Indent();
				Append(Keywords.By);
				Space();
				EmitExpression(expression.Condition);
			}

			if (expression.RowExistsColumn != null)
			{
				NewLine();
				Indent();
				EmitIncludeColumnExpression(expression.RowExistsColumn, Schema.TableVarColumnType.RowExists);
			}

			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitRightOuterJoinExpression(RightOuterJoinExpression expression)
		{
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(expression.LeftExpression);
			IncreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Right);
			Space();
			Append(expression.IsLookup ? Keywords.Lookup : Keywords.Join);
			NewLine();
			Indent();
			EmitExpression(expression.RightExpression);

			if (expression.Condition != null)
			{
				NewLine();
				Indent();
				Append(Keywords.By);
				Space();
				EmitExpression(expression.Condition);
			}

			if (expression.RowExistsColumn != null)
			{
				NewLine();
				Indent();
				EmitIncludeColumnExpression(expression.RowExistsColumn, Schema.TableVarColumnType.RowExists);
			}

			DecreaseIndent();
			DecreaseIndent();
			NewLine();
			Indent();
			EmitLanguageModifiers(expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitTerminatedStatement(Statement statement)
		{
			NewLine();
			Indent();
			EmitStatement(statement);
			EmitStatementTerminator();
		}
		
		protected override void EmitStatement(Statement statement)
		{
			if (statement is D4Statement)
				EmitD4Statement((D4Statement)statement);
			else if (statement is AssignmentStatement)
				EmitAssignmentStatement((AssignmentStatement)statement);
			else if (statement is VariableStatement)
				EmitVariableStatement((VariableStatement)statement);
			else if (statement is ExpressionStatement)
				EmitExpressionStatement((ExpressionStatement)statement);
			else if (statement is CursorSelectorExpression)
				EmitCursorSelectorExpression((CursorSelectorExpression)statement);
			else if (statement is IfStatement)
				EmitIfStatement((IfStatement)statement);
			else if (statement is DelimitedBlock)
				EmitDelimitedBlock((DelimitedBlock)statement);
			else if (statement is Block)
				EmitBlock((Block)statement);
			else if (statement is ExitStatement)
				EmitExitStatement((ExitStatement)statement);
			else if (statement is WhileStatement)
				EmitWhileStatement((WhileStatement)statement);
			else if (statement is DoWhileStatement)
				EmitDoWhileStatement((DoWhileStatement)statement);
			else if (statement is ForEachStatement)
				EmitForEachStatement((ForEachStatement)statement);
			else if (statement is BreakStatement)
				EmitBreakStatement((BreakStatement)statement);
			else if (statement is ContinueStatement)
				EmitContinueStatement((ContinueStatement)statement);
			else if (statement is CaseStatement)
				EmitCaseStatement((CaseStatement)statement);
			else if (statement is RaiseStatement)
				EmitRaiseStatement((RaiseStatement)statement);
			else if (statement is TryFinallyStatement)
				EmitTryFinallyStatement((TryFinallyStatement)statement);
			else if (statement is TryExceptStatement)
				EmitTryExceptStatement((TryExceptStatement)statement);
			else if (statement is EmptyStatement)
				EmitEmptyStatement((EmptyStatement)statement);
			else if (statement is SourceStatement)
				EmitSourceStatement((SourceStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitAssignmentStatement(AssignmentStatement statement)
		{
			EmitExpression(statement.Target);
			Space();
			Append(Keywords.Assign);
			Space();
			EmitExpression(statement.Expression);
		}
		
		protected virtual void EmitVariableStatement(VariableStatement statement)
		{
			Append(Keywords.Var);
			Space();
			EmitIdentifierExpression(statement.VariableName);
			if (statement.TypeSpecifier != null)
			{
				Space();
				Append(Keywords.TypeSpecifier);
				Space();
				EmitTypeSpecifier(statement.TypeSpecifier);
			}

			if (statement.Expression != null)
			{
				Space();
				Append(Keywords.Assign);
				Space();
				EmitExpression(statement.Expression);
			}
		}
		
		protected virtual void EmitExpressionStatement(ExpressionStatement statement)
		{
			EmitExpression(statement.Expression);
		}
		
		protected virtual void EmitIfStatement(IfStatement statement)
		{
			Append(Keywords.If);
			Space();
			EmitExpression(statement.Expression);
			Space();
			Append(Keywords.Then);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitStatement(statement.TrueStatement);
			DecreaseIndent();

			if (statement.FalseStatement != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Else);
				IncreaseIndent();
				NewLine();
				Indent();
				EmitStatement(statement.FalseStatement);
				DecreaseIndent();
			}
		}
		
		protected virtual void EmitDelimitedBlock(DelimitedBlock statement)
		{
			Append(Keywords.Begin);
			IncreaseIndent();
			EmitBlock(statement);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.End);
		}
		
		protected virtual void EmitBlock(Block statement)
		{
			for (int index = 0; index < statement.Statements.Count; index++)
				EmitTerminatedStatement(statement.Statements[index]);
		}
		
		protected virtual void EmitExitStatement(ExitStatement statement)
		{
			Append(Keywords.Exit);
		}
		
		protected virtual void EmitWhileStatement(WhileStatement statement)
		{
			Append(Keywords.While);
			Space();
			EmitExpression(statement.Condition);
			Space();
			Append(Keywords.Do);
			IncreaseIndent();
			EmitTerminatedStatement(statement.Statement);
			DecreaseIndent();
		}
		
		protected virtual void EmitDoWhileStatement(DoWhileStatement statement)
		{
			Append(Keywords.Do);
			IncreaseIndent();
			EmitTerminatedStatement(statement.Statement);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.While);
			Space();
			EmitExpression(statement.Condition);
		}
		
		protected virtual void EmitForEachStatement(ForEachStatement statement)
		{
			Append(Keywords.ForEach);
			Space();
			if (statement.VariableName == String.Empty)
			{
				Append(Keywords.Row);
				Space();
			}
			else
			{
				if (statement.IsAllocation)
				{
					Append(Keywords.Var);
					Space();
				}
				Append(statement.VariableName);
				Space();
			}
			Append(Keywords.In);
			Space();
			EmitCursorDefinition(statement.Expression);
			Space();
			Append(Keywords.Do);
			IncreaseIndent();
			EmitTerminatedStatement(statement.Statement);
			DecreaseIndent();
		}
		
		protected virtual void EmitForEachExpression(ForEachExpression expression)
		{
			Append(Keywords.ForEach);
			Space();
			if (expression.VariableName == String.Empty)
			{
				Append(Keywords.Row);
				Space();
			}
			else
			{
				if (expression.IsAllocation)
				{
					Append(Keywords.Var);
					Space();
				}
				Append(expression.VariableName);
				Space();
			}
			Append(Keywords.In);
			Space();
			EmitCursorDefinition(expression.Expression);
			Space();
			Append(Keywords.Do);
			IncreaseIndent();
			EmitExpression(expression.Return);
			DecreaseIndent();
		}
		
		protected virtual void EmitBreakStatement(BreakStatement statement)
		{
			Append(Keywords.Break);
		}
		
		protected virtual void EmitContinueStatement(ContinueStatement statement)
		{
			Append(Keywords.Continue);
		}
		
		protected virtual void EmitCaseStatement(CaseStatement statement)
		{
			Append(Keywords.Case);
			if (statement.Expression != null)
			{
				Space();
				EmitExpression(statement.Expression);
			}
			IncreaseIndent();

			for (int index = 0; index < statement.CaseItems.Count; index++)
			{
				NewLine();
				Indent();
				Append(Keywords.When);
				Space();
				EmitExpression(statement.CaseItems[index].WhenExpression);
				Space();
				Append(Keywords.Then);
				Space();
				EmitTerminatedStatement(statement.CaseItems[index].ThenStatement);
			}
			
			if (statement.ElseStatement != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Else);
				Space();
				EmitTerminatedStatement(statement.ElseStatement);
			}
			
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.End);
		}
		
		protected virtual void EmitRaiseStatement(RaiseStatement statement)
		{
			Append(Keywords.Raise);
			if (statement.Expression != null)
			{
				Space();
				EmitExpression(statement.Expression);
			}
		}
		
		protected virtual void EmitTryFinallyStatement(TryFinallyStatement statement)
		{
			Append(Keywords.Try);
			IncreaseIndent();
			EmitTerminatedStatement(statement.TryStatement);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Finally);
			IncreaseIndent();
			EmitTerminatedStatement(statement.FinallyStatement);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.End);
		}
		
		protected virtual void EmitTryExceptStatement(TryExceptStatement statement)
		{
			Append(Keywords.Try);
			IncreaseIndent();
			EmitTerminatedStatement(statement.TryStatement);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.Except);
			IncreaseIndent();
			for (int index = 0; index < statement.ErrorHandlers.Count; index++)
				EmitErrorHandler(statement.ErrorHandlers[index]);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.End);
		}
		
		protected virtual void EmitErrorHandler(GenericErrorHandler statement)
		{
			if (statement is SpecificErrorHandler)
			{
				NewLine();
				Indent();
				Append(Keywords.On);
				Space();
				if (statement is ParameterizedErrorHandler)
				{
					Append(((ParameterizedErrorHandler)statement).VariableName);
					Space();
					Append(Keywords.TypeSpecifier);
					Space();
				}
				Append(((SpecificErrorHandler)statement).ErrorTypeName);
				Space();
				Append(Keywords.Do);
				Space();
				IncreaseIndent();
			}
			EmitTerminatedStatement(statement.Statement);
			if (statement is SpecificErrorHandler)
			{
				DecreaseIndent();
			}
		}
		
		protected virtual void EmitEmptyStatement(Statement statement)
		{
		}
		
		protected virtual void EmitSourceStatement(SourceStatement statement)
		{
			Append(statement.Source);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitD4Statement(Statement statement)
		{
			if (statement is D4DMLStatement)
				EmitD4DMLStatement((D4DMLStatement)statement);
			else if (statement is CreateTableVarStatement)
				EmitCreateTableVarStatement((CreateTableVarStatement)statement);
			else if (statement is CreateScalarTypeStatement)
				EmitCreateScalarTypeStatement((CreateScalarTypeStatement)statement);
			else if (statement is CreateOperatorStatementBase)
				EmitCreateOperatorStatementBase((CreateOperatorStatementBase)statement);
			else if (statement is CreateServerStatement)
				EmitCreateServerStatement((CreateServerStatement)statement);
			else if (statement is CreateDeviceStatement)
				EmitCreateDeviceStatement((CreateDeviceStatement)statement);
			else if (statement is AlterTableVarStatement)
				EmitAlterTableVarStatement((AlterTableVarStatement)statement);
			else if (statement is AlterScalarTypeStatement)
				EmitAlterScalarTypeStatement((AlterScalarTypeStatement)statement);
			else if (statement is AlterOperatorStatementBase)
				EmitAlterOperatorStatementBase((AlterOperatorStatementBase)statement);
			else if (statement is AlterServerStatement)
				EmitAlterServerStatement((AlterServerStatement)statement);
			else if (statement is AlterDeviceStatement)
				EmitAlterDeviceStatement((AlterDeviceStatement)statement);
			else if (statement is DropObjectStatement)
				EmitDropObjectStatement((DropObjectStatement)statement);
			else if (statement is CreateReferenceStatement)
				EmitCreateReferenceStatement((CreateReferenceStatement)statement);
			else if (statement is AlterReferenceStatement)
				EmitAlterReferenceStatement((AlterReferenceStatement)statement);
			else if (statement is DropReferenceStatement)
				EmitDropReferenceStatement((DropReferenceStatement)statement);
			else if (statement is CreateConstraintStatement)
				EmitCreateConstraintStatement((CreateConstraintStatement)statement);
			else if (statement is AlterConstraintStatement)
				EmitAlterConstraintStatement((AlterConstraintStatement)statement);
			else if (statement is DropConstraintStatement)
				EmitDropConstraintStatement((DropConstraintStatement)statement);
			else if (statement is CreateSortStatement)
				EmitCreateSortStatement((CreateSortStatement)statement);
			else if (statement is AlterSortStatement)
				EmitAlterSortStatement((AlterSortStatement)statement);
			else if (statement is DropSortStatement)
				EmitDropSortStatement((DropSortStatement)statement);
			else if (statement is CreateConversionStatement)
				EmitCreateConversionStatement((CreateConversionStatement)statement);
			else if (statement is DropConversionStatement)
				EmitDropConversionStatement((DropConversionStatement)statement);
			else if (statement is CreateRoleStatement)
				EmitCreateRoleStatement((CreateRoleStatement)statement);
			else if (statement is AlterRoleStatement)
				EmitAlterRoleStatement((AlterRoleStatement)statement);
			else if (statement is DropRoleStatement)
				EmitDropRoleStatement((DropRoleStatement)statement);
			else if (statement is CreateRightStatement)
				EmitCreateRightStatement((CreateRightStatement)statement);
			else if (statement is DropRightStatement)
				EmitDropRightStatement((DropRightStatement)statement);
			else if (statement is AttachStatementBase)
				EmitAttachStatementBase((AttachStatementBase)statement);
			else if (statement is RightStatementBase)
				EmitRightStatementBase((RightStatementBase)statement);
			else if (statement is TypeSpecifier)
				EmitTypeSpecifier((TypeSpecifier)statement); // Not part of the grammer proper, used to emit type specifiers explicitly
			else if (statement is KeyDefinition)
				EmitKeyDefinition((KeyDefinition)statement); // ditto
			else if (statement is OrderDefinition)
				EmitOrderDefinition((OrderDefinition)statement); // ditto
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitD4DMLStatement(Statement statement)
		{
			if (statement is SelectStatement)
				EmitSelectStatement((SelectStatement)statement);
			else if (statement is InsertStatement)
				EmitInsertStatement((InsertStatement)statement);
			else if (statement is UpdateStatement)
				EmitUpdateStatement((UpdateStatement)statement);
			else if (statement is DeleteStatement)
				EmitDeleteStatement((DeleteStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}

		protected virtual void EmitSelectStatement(SelectStatement statement)
		{
			Append(Keywords.Select);
			Space();
			EmitCursorDefinition(statement.CursorDefinition);
		}
		
		protected virtual void EmitInsertStatement(InsertStatement statement)
		{
			Append(Keywords.Insert);
			Space();
			EmitLanguageModifiers(statement);
			EmitExpression(statement.SourceExpression);
			Space();
			Append(Keywords.Into);
			Space();
			EmitExpression(statement.Target);
		}
		
		protected virtual void EmitUpdateStatement(UpdateStatement statement)
		{
			Append(Keywords.Update);
			Space();
			EmitLanguageModifiers(statement);
			EmitExpression(statement.Target);
			Space();
			Append(Keywords.Set);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitUpdateColumnExpression(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			if (statement.Condition != null)
			{
				Space();
				Append(Keywords.Where);
				Space();
				EmitExpression(statement.Condition);
			}
		}
		
		protected virtual void EmitUpdateColumnExpression(UpdateColumnExpression expression)
		{
			EmitExpression(expression.Target);
			Space();
			Append(Keywords.Assign);
			Space();
			EmitExpression(expression.Expression);
		}
		
		protected virtual void EmitDeleteStatement(DeleteStatement statement)
		{
			Append(Keywords.Delete);
			Space();
			EmitLanguageModifiers(statement);
			EmitExpression(statement.Target);
		}
		
		protected virtual void EmitCreateTableVarStatement(CreateTableVarStatement statement)
		{
			if (statement is CreateTableStatement)
				EmitCreateTableStatement((CreateTableStatement)statement);
			else if (statement is CreateViewStatement)
				EmitCreateViewStatement((CreateViewStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitCreateTableStatement(CreateTableStatement statement)
		{
			Append(Keywords.Create);
			Space();
			if (statement.IsSession)
			{
				Append(Keywords.Session);
				Space();
			}
			Append(Keywords.Table);
			Space();
			Append(statement.TableVarName);
			if (statement.DeviceName != null)
			{
				Space();
				Append(Keywords.In);
				Space();
				EmitIdentifierExpression(statement.DeviceName);
			}
			if (statement.FromExpression != null)
			{
				Space();
				Append(Keywords.From);
				Space();
				EmitExpression(statement.FromExpression);
			}
			else
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;
				for (int index = 0; index < statement.Columns.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitColumnDefinition(statement.Columns[index]);
				}
				
				for (int index = 0; index < statement.Keys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitKeyDefinition(statement.Keys[index]);
				}
				
				for (int index = 0; index < statement.Orders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitOrderDefinition(statement.Orders[index]);
				}
				
				for (int index = 0; index < statement.Constraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateConstraintDefinition(statement.Constraints[index]);
				}
				
				for (int index = 0; index < statement.References.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitReferenceDefinition(statement.References[index]);
				}
				
				NewLine();
				Indent();
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateViewStatement(CreateViewStatement statement)
		{
			Append(Keywords.Create);
			Space();
			if (statement.IsSession)
			{
				Append(Keywords.Session);
				Space();
			}
			Append(Keywords.View);
			Space();
			Append(statement.TableVarName);
			NewLine();
			Indent();
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			NewLine();
			Indent();
			EmitExpression(statement.Expression);
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndGroup);
			NewLine();
			Indent();
			if 
				(
					(statement.Keys.Count > 0) || 
					(statement.Orders.Count > 0) || 
					(statement.Constraints.Count > 0) || 
					(statement.References.Count > 0)
				)
			{
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;

				for (int index = 0; index < statement.Keys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitKeyDefinition(statement.Keys[index]);
				}
				
				for (int index = 0; index < statement.Orders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitOrderDefinition(statement.Orders[index]);
				}
				
				for (int index = 0; index < statement.Constraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateConstraintDefinition(statement.Constraints[index]);
				}
				
				for (int index = 0; index < statement.References.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitReferenceDefinition(statement.References[index]);
				}

				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateScalarTypeStatement(CreateScalarTypeStatement statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Type);
			Space();
			Append(statement.ScalarTypeName);

			if (statement.FromClassDefinition != null)
			{
				Space();
				Append(Keywords.From);
				EmitClassDefinition(statement.FromClassDefinition);
			}

			if (statement.ParentScalarTypes.Count > 0)
			{
				Space();
				Append(Keywords.Is);
				Space();
				Append(Keywords.BeginList);
				Space();

				for (int index = 0; index < statement.ParentScalarTypes.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					EmitScalarTypeNameDefinition(statement.ParentScalarTypes[index]);
				}
				Space();
				Append(Keywords.EndList);
			}

			if (statement.LikeScalarTypeName != String.Empty)
			{
				Space();
				Append(Keywords.Like);
				Space();
				Append(statement.LikeScalarTypeName);
			}

			if 
				(
					(statement.Default != null) || 
					(statement.Constraints.Count > 0) || 
					(statement.Representations.Count > 0) || 
					(statement.Specials.Count > 0)
				)
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;
				if (statement.Default != null)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDefaultDefinition(statement.Default);
				}
				
				for (int index = 0; index < statement.Constraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitConstraintDefinition(statement.Constraints[index]);
				}

				for (int index = 0; index < statement.Representations.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitRepresentationDefinition(statement.Representations[index]);
				}

				for (int index = 0; index < statement.Specials.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitSpecialDefinition(statement.Specials[index]);
				}
				
				DecreaseIndent();
				NewLine();
				Append(Keywords.EndList);
			}
			EmitClassDefinition(statement.ClassDefinition);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateOperatorStatementBase(Statement statement)
		{
			if (statement is CreateOperatorStatement)
				EmitCreateOperatorStatement((CreateOperatorStatement)statement);
			else if (statement is CreateAggregateOperatorStatement)
				EmitCreateAggregateOperatorStatement((CreateAggregateOperatorStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitCreateOperatorStatement(CreateOperatorStatement statement)
		{
			Append(Keywords.Create);
			Space();
			if (statement.IsSession)
			{
				Append(Keywords.Session);
				Space();
			}
			Append(Keywords.Operator);
			Space();
			Append(statement.OperatorName);
			Append(Keywords.BeginGroup);

			for (int index = 0; index < statement.FormalParameters.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitFormalParameter(statement.FormalParameters[index]);
			}
			
			Append(Keywords.EndGroup);

			if (statement.ReturnType != null)
			{
				Space();
				Append(Keywords.TypeSpecifier);
				Space();
				EmitTypeSpecifier(statement.ReturnType);
			}
			
			#if VirtualSupport
			if (AStatement.IsReintroduced)
				AppendFormat(" {0}", Keywords.Reintroduce);
				
			if (AStatement.IsAbstract)
				AppendFormat(" {0}", Keywords.Abstract);
			else if (AStatement.IsVirtual)
				AppendFormat(" {0}", Keywords.Virtual);
			else if (AStatement.IsOverride)
				AppendFormat(" {0}", Keywords.Override);
			#endif
				
			NewLine();
			Indent();
			if (statement.Block.ClassDefinition != null)
				EmitClassDefinition(statement.Block.ClassDefinition);
			else if (statement.Block.Block != null)
			{
				Append(Keywords.Begin);
				IncreaseIndent();
				EmitTerminatedStatement(statement.Block.Block);
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.End);
			}
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateAggregateOperatorStatement(CreateAggregateOperatorStatement statement)
		{
			Append(Keywords.Create);
			Space();
			if (statement.IsSession)
			{
				Append(Keywords.Session);
				Space();
			}
			Append(Keywords.Aggregate);
			Space();
			Append(Keywords.Operator);
			Space();
			Append(statement.OperatorName);
			Append(Keywords.BeginGroup);

			for (int index = 0; index < statement.FormalParameters.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitFormalParameter(statement.FormalParameters[index]);
			}
			
			Append(Keywords.EndGroup);

			if (statement.ReturnType != null)
			{
				Space();
				Append(Keywords.TypeSpecifier);
				Space();
				EmitTypeSpecifier(statement.ReturnType);
			}
			
			#if VirtualSupport
			if (AStatement.IsReintroduced)
				AppendFormat(" {0}", Keywords.Reintroduce);
				
			if (AStatement.IsAbstract)
				AppendFormat(" {0}", Keywords.Abstract);
			else if (AStatement.IsVirtual)
				AppendFormat(" {0}", Keywords.Virtual);
			else if (AStatement.IsOverride)
				AppendFormat(" {0}", Keywords.Override);
			#endif

			if ((statement.Initialization.ClassDefinition != null) || (statement.Initialization.Block != null))
			{
				NewLine();
				Indent();
				Append(Keywords.Initialization);
				NewLine();
				Indent();
				if (statement.Initialization.ClassDefinition != null)
					EmitClassDefinition(statement.Initialization.ClassDefinition);
				else
				{
					Append(Keywords.Begin);
					IncreaseIndent();
					EmitTerminatedStatement(statement.Initialization.Block);
					DecreaseIndent();
					NewLine();
					Indent();
					Append(Keywords.End);
				}
			}

			if ((statement.Aggregation.ClassDefinition != null) || (statement.Aggregation.Block != null))
			{
				NewLine();
				Indent();
				Append(Keywords.Aggregation);
				NewLine();
				Indent();
				if (statement.Aggregation.ClassDefinition != null)
					EmitClassDefinition(statement.Aggregation.ClassDefinition);
				else
				{
					Append(Keywords.Begin);
					IncreaseIndent();
					EmitTerminatedStatement(statement.Aggregation.Block);
					DecreaseIndent();
					NewLine();
					Indent();
					Append(Keywords.End);
				}
			}

			if ((statement.Finalization.ClassDefinition != null) || (statement.Finalization.Block != null))
			{
				NewLine();
				Indent();
				Append(Keywords.Finalization);
				NewLine();
				Indent();
				if (statement.Finalization.ClassDefinition != null)
					EmitClassDefinition(statement.Finalization.ClassDefinition);
				else
				{
					Append(Keywords.Begin);
					IncreaseIndent();
					EmitTerminatedStatement(statement.Finalization.Block);
					DecreaseIndent();
					NewLine();
					Indent();
					Append(Keywords.End);
				}
			}

			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateServerStatement(CreateServerStatement statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Server);
			Space();
			Append(statement.ServerName);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateDeviceStatement(CreateDeviceStatement statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Device);
			Space();
			Append(statement.DeviceName);
			if ((statement.DeviceScalarTypeMaps.Count > 0) || (statement.DeviceOperatorMaps.Count > 0))
			{
				bool first = true;
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				
				for (int index = 0; index < statement.DeviceScalarTypeMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDeviceScalarTypeMap(statement.DeviceScalarTypeMaps[index]);
				}

				for (int index = 0; index < statement.DeviceOperatorMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDeviceOperatorMap(statement.DeviceOperatorMaps[index]);
				}

				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			
			NewLine();
			Indent();
			EmitReconciliationSettings(statement.ReconciliationSettings, false);
			EmitClassDefinition(statement.ClassDefinition);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitReconciliationSettings(ReconciliationSettings reconciliationSettings, bool isAlter)
		{
			if ((reconciliationSettings != null) && (reconciliationSettings.ReconcileModeSet || reconciliationSettings.ReconcileMasterSet))
			{
				if (isAlter)
				{
					Space();
					Append(Keywords.Alter);
				}
				Space();
				Append(Keywords.Reconciliation);
				Space();
				Append(Keywords.BeginList);
				Space();
				bool first = true;
				if (reconciliationSettings.ReconcileModeSet)
				{
					Append(Keywords.Mode);
					Space();
					Append(Keywords.Equal);
					Space();
					Append(Keywords.BeginList);
					bool firstMode = true;
					if (reconciliationSettings.ReconcileMode == ReconcileMode.None)
						Append(ReconcileMode.None.ToString().ToLower());
					else
					{
						if ((reconciliationSettings.ReconcileMode & ReconcileMode.Startup) != 0)
						{
							if (!firstMode)
								EmitListSeparator();
							else
								firstMode = false;
							Append(ReconcileMode.Startup.ToString().ToLower());
						}
						
						if ((reconciliationSettings.ReconcileMode & ReconcileMode.Command) != 0)
						{
							if (!firstMode)
								EmitListSeparator();
							else
								firstMode = false;
							Append(ReconcileMode.Command.ToString().ToLower());
						}
						
						if ((reconciliationSettings.ReconcileMode & ReconcileMode.Automatic) != 0)
						{
							if (!firstMode)
								EmitListSeparator();
							else
								firstMode = false;
							Append(ReconcileMode.Automatic.ToString().ToLower());
						}
					}
					Append(Keywords.EndList);
					first = false;
				}
				
				if (reconciliationSettings.ReconcileMasterSet)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;

					Append(Keywords.Master);
					Space();
					Append(Keywords.Equal);
					Space();
					Append(reconciliationSettings.ReconcileMaster.ToString().ToLower());
				}

				Space();
				Append(Keywords.EndList);
			}
		}
		
		protected virtual void EmitAlterTableVarStatement(Statement statement)
		{
			if (statement is AlterTableStatement)
				EmitAlterTableStatement((AlterTableStatement)statement);
			else if (statement is AlterViewStatement)
				EmitAlterViewStatement((AlterViewStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitAlterTableStatement(AlterTableStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Table);
			Space();
			Append(statement.TableVarName);
			if
				(
					(statement.CreateColumns.Count > 0) ||
					(statement.AlterColumns.Count > 0) ||
					(statement.DropColumns.Count > 0) ||
					(statement.CreateKeys.Count > 0) ||
					(statement.AlterKeys.Count > 0) ||
					(statement.DropKeys.Count > 0) ||
					(statement.CreateOrders.Count > 0) ||
					(statement.AlterOrders.Count > 0) ||
					(statement.DropOrders.Count > 0) ||
					(statement.CreateConstraints.Count > 0) ||
					(statement.AlterConstraints.Count > 0) ||
					(statement.DropConstraints.Count > 0) ||
					(statement.CreateReferences.Count > 0) ||
					(statement.AlterReferences.Count > 0) ||
					(statement.DropReferences.Count > 0)
				)
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;

				for (int index = 0; index < statement.CreateColumns.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateColumnDefinition(statement.CreateColumns[index]);
				}
				
				for (int index = 0; index < statement.AlterColumns.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterColumnDefinition(statement.AlterColumns[index]);
				}
				
				for (int index = 0; index < statement.DropColumns.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropColumnDefinition(statement.DropColumns[index]);
				}
				
				for (int index = 0; index < statement.CreateKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateKeyDefinition(statement.CreateKeys[index]);
				}
				
				for (int index = 0; index < statement.AlterKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterKeyDefinition(statement.AlterKeys[index]);
				}
				
				for (int index = 0; index < statement.DropKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropKeyDefinition(statement.DropKeys[index]);
				}
				
				for (int index = 0; index < statement.CreateOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateOrderDefinition(statement.CreateOrders[index]);
				}
				
				for (int index = 0; index < statement.AlterOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterOrderDefinition(statement.AlterOrders[index]);
				}
				
				for (int index = 0; index < statement.DropOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropOrderDefinition(statement.DropOrders[index]);
				}
				
				for (int index = 0; index < statement.CreateReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateReferenceDefinition(statement.CreateReferences[index]);
				}
				
				for (int index = 0; index < statement.AlterReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterReferenceDefinition(statement.AlterReferences[index]);
				}
				
				for (int index = 0; index < statement.DropReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropReferenceDefinition(statement.DropReferences[index]);
				}
				
				for (int index = 0; index < statement.CreateConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateCreateConstraintDefinition(statement.CreateConstraints[index]);
				}
				
				for (int index = 0; index < statement.AlterConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterConstraintDefinitionBase(statement.AlterConstraints[index]);
				}
				
				for (int index = 0; index < statement.DropConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropConstraintDefinition(statement.DropConstraints[index]);
				}
				
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterViewStatement(AlterViewStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.View);
			Space();
			Append(statement.TableVarName);
			if
				(
					(statement.CreateKeys.Count > 0) ||
					(statement.AlterKeys.Count > 0) ||
					(statement.DropKeys.Count > 0) ||
					(statement.CreateOrders.Count > 0) ||
					(statement.AlterOrders.Count > 0) ||
					(statement.DropOrders.Count > 0) ||
					(statement.CreateConstraints.Count > 0) ||
					(statement.AlterConstraints.Count > 0) ||
					(statement.DropConstraints.Count > 0) ||
					(statement.CreateReferences.Count > 0) ||
					(statement.AlterReferences.Count > 0) ||
					(statement.DropReferences.Count > 0)
				)
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;

				for (int index = 0; index < statement.CreateKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateKeyDefinition(statement.CreateKeys[index]);
				}
				
				for (int index = 0; index < statement.AlterKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterKeyDefinition(statement.AlterKeys[index]);
				}
				
				for (int index = 0; index < statement.DropKeys.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropKeyDefinition(statement.DropKeys[index]);
				}
				
				for (int index = 0; index < statement.CreateOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateOrderDefinition(statement.CreateOrders[index]);
				}
				
				for (int index = 0; index < statement.AlterOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterOrderDefinition(statement.AlterOrders[index]);
				}
				
				for (int index = 0; index < statement.DropOrders.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropOrderDefinition(statement.DropOrders[index]);
				}
				
				for (int index = 0; index < statement.CreateReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateReferenceDefinition(statement.CreateReferences[index]);
				}
				
				for (int index = 0; index < statement.AlterReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterReferenceDefinition(statement.AlterReferences[index]);
				}
				
				for (int index = 0; index < statement.DropReferences.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropReferenceDefinition(statement.DropReferences[index]);
				}
				
				for (int index = 0; index < statement.CreateConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateCreateConstraintDefinition(statement.CreateConstraints[index]);
				}
				
				for (int index = 0; index < statement.AlterConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterConstraintDefinitionBase(statement.AlterConstraints[index]);
				}
				
				for (int index = 0; index < statement.DropConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropConstraintDefinition(statement.DropConstraints[index]);
				}
				
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterScalarTypeStatement(AlterScalarTypeStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Type);
			Space();
			Append(statement.ScalarTypeName);
			if
				(
					(statement.Default != null) ||
					(statement.CreateRepresentations.Count > 0) ||
					(statement.AlterRepresentations.Count > 0) ||
					(statement.DropRepresentations.Count > 0) ||
					(statement.CreateSpecials.Count > 0) ||
					(statement.AlterSpecials.Count > 0) ||
					(statement.DropSpecials.Count > 0) ||
					(statement.CreateConstraints.Count > 0) ||
					(statement.AlterConstraints.Count > 0) ||
					(statement.DropConstraints.Count > 0)
				)
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;
				
				if (statement.Default != null)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					if (statement.Default is DefaultDefinition)
						EmitCreateDefaultDefinition((DefaultDefinition)statement.Default);
					else if (statement.Default is AlterDefaultDefinition)
						EmitAlterDefaultDefinition((AlterDefaultDefinition)statement.Default);
					else if (statement.Default is DropDefaultDefinition)
						EmitDropDefaultDefinition((DropDefaultDefinition)statement.Default);
					else
						throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.Default.GetType().Name);
				}
				
				for (int index = 0; index < statement.CreateRepresentations.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateRepresentationDefinition(statement.CreateRepresentations[index]);
				}
				
				for (int index = 0; index < statement.AlterRepresentations.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterRepresentationDefinition(statement.AlterRepresentations[index]);
				}
				
				for (int index = 0; index < statement.DropRepresentations.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropRepresentationDefinition(statement.DropRepresentations[index]);
				}
				
				for (int index = 0; index < statement.CreateSpecials.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateSpecialDefinition(statement.CreateSpecials[index]);
				}
				
				for (int index = 0; index < statement.AlterSpecials.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterSpecialDefinition(statement.AlterSpecials[index]);
				}
				
				for (int index = 0; index < statement.DropSpecials.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropSpecialDefinition(statement.DropSpecials[index]);
				}
				
				for (int index = 0; index < statement.CreateConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateConstraintDefinition(statement.CreateConstraints[index]);
				}
				
				for (int index = 0; index < statement.AlterConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterConstraintDefinitionBase(statement.AlterConstraints[index]);
				}
				
				for (int index = 0; index < statement.DropConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropConstraintDefinition(statement.DropConstraints[index]);
				}
				
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitAlterClassDefinition(statement.AlterClassDefinition);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterOperatorStatementBase(Statement statement)
		{
			if (statement is AlterOperatorStatement)
				EmitAlterOperatorStatement((AlterOperatorStatement)statement);
			else if (statement is AlterAggregateOperatorStatement)
				EmitAlterAggregateOperatorStatement((AlterAggregateOperatorStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitAlterOperatorStatement(AlterOperatorStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Operator);
			Space();
			EmitOperatorSpecifier(statement.OperatorSpecifier);
			if (statement.Block.AlterClassDefinition != null)
				EmitAlterClassDefinition(statement.Block.AlterClassDefinition);
			else if (statement.Block.Block != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Begin);
				IncreaseIndent();
				EmitTerminatedStatement(statement.Block.Block);
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.End);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterAggregateOperatorStatement(AlterAggregateOperatorStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Aggregate);
			Space();
			Append(Keywords.Operator);
			Space();
			EmitOperatorSpecifier(statement.OperatorSpecifier);

			if ((statement.Initialization.AlterClassDefinition != null) || (statement.Initialization.Block != null))
			{
				NewLine();
				Indent();
				Append(Keywords.Initialization);
				NewLine();
				Indent();
				if (statement.Initialization.AlterClassDefinition != null)
					EmitAlterClassDefinition(statement.Initialization.AlterClassDefinition);
				else if (statement.Initialization.Block != null)
				{
					Append(Keywords.Begin);
					IncreaseIndent();
					EmitTerminatedStatement(statement.Initialization.Block);
					DecreaseIndent();
					NewLine();
					Indent();
					Append(Keywords.End);
				}
			}

			if ((statement.Aggregation.AlterClassDefinition != null) || (statement.Aggregation.Block != null))
			{
				NewLine();
				Indent();
				Append(Keywords.Aggregation);
				NewLine();
				Indent();
				if (statement.Aggregation.AlterClassDefinition != null)
					EmitAlterClassDefinition(statement.Aggregation.AlterClassDefinition);
				else if (statement.Aggregation.Block != null)
				{
					Append(Keywords.Begin);
					IncreaseIndent();
					EmitTerminatedStatement(statement.Aggregation.Block);
					DecreaseIndent();
					NewLine();
					Indent();
					Append(Keywords.End);
				}
			}

			if ((statement.Finalization.AlterClassDefinition != null) || (statement.Finalization.Block != null))
			{
				NewLine();
				Indent();
				Append(Keywords.Finalization);
				NewLine();
				Indent();
				if (statement.Finalization.AlterClassDefinition != null)
					EmitAlterClassDefinition(statement.Finalization.AlterClassDefinition);
				else if (statement.Finalization.Block != null)
				{
					Append(Keywords.Begin);
					IncreaseIndent();
					EmitTerminatedStatement(statement.Finalization.Block);
					DecreaseIndent();
					NewLine();
					Indent();
					Append(Keywords.End);
				}
			}

			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterServerStatement(AlterServerStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Server);
			Space();
			Append(statement.ServerName);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterDeviceStatement(AlterDeviceStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Device);
			Space();
			Append(statement.DeviceName);
			if
				(
					(statement.CreateDeviceScalarTypeMaps.Count > 0) ||
					(statement.AlterDeviceScalarTypeMaps.Count > 0) ||
					(statement.DropDeviceScalarTypeMaps.Count > 0) ||
					(statement.CreateDeviceOperatorMaps.Count > 0) ||
					(statement.AlterDeviceOperatorMaps.Count > 0) ||
					(statement.DropDeviceOperatorMaps.Count > 0)
				)
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;
				
				for (int index = 0; index < statement.CreateDeviceScalarTypeMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateDeviceScalarTypeMap(statement.CreateDeviceScalarTypeMaps[index]);
				}
				
				for (int index = 0; index < statement.AlterDeviceScalarTypeMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterDeviceScalarTypeMap(statement.AlterDeviceScalarTypeMaps[index]);
				}
				
				for (int index = 0; index < statement.DropDeviceScalarTypeMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropDeviceScalarTypeMap(statement.DropDeviceScalarTypeMaps[index]);
				}
				
				for (int index = 0; index < statement.CreateDeviceOperatorMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateDeviceOperatorMap(statement.CreateDeviceOperatorMaps[index]);
				}
				
				for (int index = 0; index < statement.AlterDeviceOperatorMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterDeviceOperatorMap(statement.AlterDeviceOperatorMaps[index]);
				}
				
				for (int index = 0; index < statement.DropDeviceOperatorMaps.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropDeviceOperatorMap(statement.DropDeviceOperatorMaps[index]);
				}
				
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitReconciliationSettings(statement.ReconciliationSettings, true);
			EmitAlterClassDefinition(statement.AlterClassDefinition);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropObjectStatement(Statement statement)
		{
			if (statement is DropTableStatement)
				EmitDropTableStatement((DropTableStatement)statement);
			else if (statement is DropViewStatement)
				EmitDropViewStatement((DropViewStatement)statement);
			else if (statement is DropScalarTypeStatement)
				EmitDropScalarTypeStatement((DropScalarTypeStatement)statement);
			else if (statement is DropOperatorStatement)
				EmitDropOperatorStatement((DropOperatorStatement)statement);
			else if (statement is DropServerStatement)
				EmitDropServerStatement((DropServerStatement)statement);
			else if (statement is DropDeviceStatement)
				EmitDropDeviceStatement((DropDeviceStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}

		protected virtual void EmitDropTableStatement(DropTableStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Table);
			Space();
			Append(statement.ObjectName);
		}
		
		protected virtual void EmitDropViewStatement(DropViewStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.View);
			Space();
			Append(statement.ObjectName);
		}
		
		protected virtual void EmitDropScalarTypeStatement(DropScalarTypeStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Type);
			Space();
			Append(statement.ObjectName);
		}
		
		protected virtual void EmitDropOperatorStatement(DropOperatorStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Operator);
			Space();
			Append(statement.ObjectName);
			Append(Keywords.BeginGroup);
			for (int index = 0; index < statement.FormalParameterSpecifiers.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitFormalParameterSpecifier(statement.FormalParameterSpecifiers[index]);
			}
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitDropServerStatement(DropServerStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Server);
			Space();
			Append(statement.ObjectName);
		}
		
		protected virtual void EmitDropDeviceStatement(DropDeviceStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Device);
			Space();
			Append(statement.ObjectName);
		}
		
		protected virtual void EmitScalarTypeNameDefinition(ScalarTypeNameDefinition statement)
		{
			Append(statement.ScalarTypeName);
		}
		
		protected virtual void EmitAccessorBlock(AccessorBlock accessorBlock)
		{
			if (accessorBlock.ClassDefinition != null)
				EmitClassDefinition(accessorBlock.ClassDefinition);
			else if (accessorBlock.Expression != null)
				EmitExpression(accessorBlock.Expression);
			else if (accessorBlock.Block != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Begin);
				IncreaseIndent();
				EmitTerminatedStatement(accessorBlock.Block);
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.End);
			}
		}
		
		protected virtual void EmitAlterAccessorBlock(AlterAccessorBlock accessorBlock)
		{
			if (accessorBlock.AlterClassDefinition != null)
				EmitAlterClassDefinition(accessorBlock.AlterClassDefinition);
			else if (accessorBlock.Expression != null)
				EmitExpression(accessorBlock.Expression);
			else if (accessorBlock.Block != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Begin);
				IncreaseIndent();
				EmitTerminatedStatement(accessorBlock.Block);
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.End);
			}
		}
		
		protected virtual void EmitRepresentationDefinitionBase(RepresentationDefinitionBase statement)
		{
			if (statement is RepresentationDefinition)
				EmitRepresentationDefinition((RepresentationDefinition)statement);
			else if (statement is AlterRepresentationDefinition)
				EmitAlterRepresentationDefinition((AlterRepresentationDefinition)statement);
			else if (statement is DropRepresentationDefinition)
				EmitDropRepresentationDefinition((DropRepresentationDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitRepresentationDefinition(RepresentationDefinition statement)
		{
			Append(Keywords.Representation);
			Space();
			Append(statement.RepresentationName);
			NewLine();
			Indent();
			Append(Keywords.BeginList);
			IncreaseIndent();
			for (int index = 0; index < statement.Properties.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitPropertyDefinition(statement.Properties[index]);
			}
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndList);
			if (statement.SelectorAccessorBlock != null)
			{
				Append(Keywords.Selector);
				Space();
				EmitAccessorBlock(statement.SelectorAccessorBlock);
			}
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateRepresentationDefinition(RepresentationDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitRepresentationDefinition(statement);
		}
		
		protected virtual void EmitAlterRepresentationDefinition(AlterRepresentationDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Representation);
			Space();
			Append(statement.RepresentationName);
			if 
				(
					(statement.CreateProperties.Count > 0) ||
					(statement.AlterProperties.Count > 0) ||
					(statement.DropProperties.Count > 0)
				)
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();

				for (int index = 0; index < statement.CreateProperties.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					NewLine();
					Indent();
					EmitCreatePropertyDefinition(statement.CreateProperties[index]);
				}

				for (int index = 0; index < statement.AlterProperties.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					NewLine();
					Indent();
					EmitAlterPropertyDefinition(statement.AlterProperties[index]);
				}

				for (int index = 0; index < statement.DropProperties.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					NewLine();
					Indent();
					EmitDropPropertyDefinition(statement.DropProperties[index]);
				}
				
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			if (statement.SelectorAccessorBlock != null)
			{
				Append(Keywords.Alter);
				Space();
				Append(Keywords.Selector);
				Space();
				EmitAlterAccessorBlock(statement.SelectorAccessorBlock);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropRepresentationDefinition(DropRepresentationDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Representation);
			Space();
			Append(statement.RepresentationName);
		}
		
		protected virtual void EmitPropertyDefinitionBase(PropertyDefinitionBase statement)
		{
			if (statement is PropertyDefinition)
				EmitPropertyDefinition((PropertyDefinition)statement);
			else if (statement is AlterPropertyDefinition)
				EmitAlterPropertyDefinition((AlterPropertyDefinition)statement);
			else if (statement is DropPropertyDefinition)
				EmitDropPropertyDefinition((DropPropertyDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitPropertyDefinition(PropertyDefinition statement)
		{
			Append(statement.PropertyName);
			Space();
			Append(Keywords.TypeSpecifier);
			Space();
			EmitTypeSpecifier(statement.PropertyType);
			IncreaseIndent();
			
			if (statement.ReadAccessorBlock != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Read);
				Space();
				EmitAccessorBlock(statement.ReadAccessorBlock);
			}
			
			if (statement.WriteAccessorBlock != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Write);
				Space();
				EmitAccessorBlock(statement.WriteAccessorBlock);
			}

			if (statement.MetaData != null)
			{
				NewLine();
				Indent();
				EmitMetaData(statement.MetaData);
			}

			DecreaseIndent();
		}
		
		protected virtual void EmitCreatePropertyDefinition(PropertyDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitPropertyDefinition(statement);
		}
		
		protected virtual void EmitAlterPropertyDefinition(AlterPropertyDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(statement.PropertyName);
			if (statement.PropertyType != null)
			{
				Space();
				Append(Keywords.TypeSpecifier);
				Space();
				EmitTypeSpecifier(statement.PropertyType);
			}
			
			IncreaseIndent();
			
			if (statement.ReadAccessorBlock != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Alter);
				Space();
				Append(Keywords.Read);
				Space();
				EmitAlterAccessorBlock(statement.ReadAccessorBlock);
			}
			
			if (statement.WriteAccessorBlock != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Alter);
				Space();
				Append(Keywords.Write);
				Space();
				EmitAlterAccessorBlock(statement.WriteAccessorBlock);
			}
			
			if (statement.AlterMetaData != null)
			{
				NewLine();
				Indent();
				EmitAlterMetaData(statement.AlterMetaData);
			}
			
			DecreaseIndent();
		}
		
		protected virtual void EmitDropPropertyDefinition(DropPropertyDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(statement.PropertyName);
		}
		
		protected virtual void EmitSpecialDefinition(SpecialDefinition statement)
		{
			Append(Keywords.Special);
			Space();
			Append(statement.Name);
			Space();
			Append(Keywords.BeginGroup);
			EmitExpression(statement.Value);
			Append(Keywords.EndGroup);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateSpecialDefinition(SpecialDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitSpecialDefinition(statement);
		}
		
		protected virtual void EmitAlterSpecialDefinition(AlterSpecialDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Special);
			Space();
			Append(statement.Name);
			if (statement.Value != null)
			{
				Space();
				Append(Keywords.BeginGroup);
				EmitExpression(statement.Value);
				Append(Keywords.EndGroup);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropSpecialDefinition(DropSpecialDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Special);
			Space();
			Append(statement.Name);
		}
		
		protected virtual void EmitColumnDefinitionBase(ColumnDefinitionBase statement)
		{
			if (statement is ColumnDefinition)
				EmitColumnDefinition((ColumnDefinition)statement);
			else if (statement is AlterColumnDefinition)
				EmitAlterColumnDefinition((AlterColumnDefinition)statement);
			else if (statement is DropColumnDefinition)
				EmitDropColumnDefinition((DropColumnDefinition)statement);
			else if (statement is KeyColumnDefinition)
				EmitKeyColumnDefinition((KeyColumnDefinition)statement);
			else if (statement is ReferenceColumnDefinition)
				EmitReferenceColumnDefinition((ReferenceColumnDefinition)statement);
			else if (statement is OrderColumnDefinition)
				EmitOrderColumnDefinition((OrderColumnDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitColumnDefinition(ColumnDefinition statement)
		{
			Append(statement.ColumnName);
			Space();
			Append(Keywords.TypeSpecifier);
			Space();
			EmitTypeSpecifier(statement.TypeSpecifier);
			if (statement.IsNilable)
			{
				Space();
				Append(Keywords.Nil);
			}
			if ((statement.Default != null) || (statement.Constraints.Count > 0))
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;
				
				if (statement.Default != null)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDefaultDefinition(statement.Default);
				}
				
				for (int index = 0; index < statement.Constraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitConstraintDefinition(statement.Constraints[index]);
				}
				
				DecreaseIndent();
				NewLine();
				Indent();
				Append(Keywords.EndList);
			}
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateColumnDefinition(ColumnDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Column);
			Space();
			EmitColumnDefinition(statement);
		}
		
		protected virtual void EmitAlterColumnDefinition(AlterColumnDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Column);
			Space();
			Append(statement.ColumnName);
			if (statement.TypeSpecifier != null)
			{
				Space();
				Append(Keywords.TypeSpecifier);
				Space();
				EmitTypeSpecifier(statement.TypeSpecifier);
			}
			
			if 
				(
					(statement.ChangeNilable) ||
					(statement.Default != null) ||
					(statement.CreateConstraints.Count > 0) ||
					(statement.AlterConstraints.Count > 0) ||
					(statement.DropConstraints.Count > 0)
				)
			{
				NewLine();
				Indent();
				Append(Keywords.BeginList);
				IncreaseIndent();
				bool first = true;
				
				if (statement.ChangeNilable)
				{
					first = false;
					NewLine();
					Indent();
					if (!statement.IsNilable)
					{
						Append(Keywords.Not);
						Space();
					}
					Append(Keywords.Nil);
				}

				if (statement.Default != null)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					if (statement.Default is DefaultDefinition)
						EmitCreateDefaultDefinition((DefaultDefinition)statement.Default);
					else if (statement.Default is AlterDefaultDefinition)
						EmitAlterDefaultDefinition((AlterDefaultDefinition)statement.Default);
					else if (statement.Default is DropDefaultDefinition)
						EmitDropDefaultDefinition((DropDefaultDefinition)statement.Default);
					else
						throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.Default.GetType().Name);
				}
				
				for (int index = 0; index < statement.CreateConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitCreateConstraintDefinition(statement.CreateConstraints[index]);
				}
				
				for (int index = 0; index < statement.AlterConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitAlterConstraintDefinitionBase(statement.AlterConstraints[index]);
				}
				
				for (int index = 0; index < statement.DropConstraints.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					NewLine();
					Indent();
					EmitDropConstraintDefinition(statement.DropConstraints[index]);
				}

				DecreaseIndent();
				NewLine();
				Indent();				
				Append(Keywords.EndList);
			}
			
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropColumnDefinition(DropColumnDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Column);
			Space();
			Append(statement.ColumnName);
		}
		
		protected virtual void EmitKeyColumnDefinition(KeyColumnDefinition statement)
		{
			Append(statement.ColumnName);
		}
		
		protected virtual void EmitReferenceColumnDefinition(ReferenceColumnDefinition statement)
		{
			Append(statement.ColumnName);
		}
		
		protected virtual void EmitOrderColumnDefinition(OrderColumnDefinition statement)
		{
			Append(statement.ColumnName);
			Space();
			if (statement.Sort != null)
			{
				EmitSortDefinition(statement.Sort);
				Space();
			}
			Append(statement.Ascending ? Keywords.Asc : Keywords.Desc);
			if (statement.IncludeNils)
			{
				Space();
				Append(Keywords.Include);
				Space();
				Append(Keywords.Nil);
			}
		}
		
		protected virtual void EmitKeyDefinitionBase(KeyDefinitionBase statement)
		{
			if (statement is KeyDefinition)
				EmitKeyDefinition((KeyDefinition)statement);
			else if (statement is AlterKeyDefinition)
				EmitAlterKeyDefinition((AlterKeyDefinition)statement);
			else if (statement is DropKeyDefinition)
				EmitDropKeyDefinition((DropKeyDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitKeyDefinition(KeyDefinition statement)
		{
			Append(Keywords.Key);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitKeyColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateKeyDefinition(KeyDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitKeyDefinition(statement);
		}
		
		protected virtual void EmitAlterKeyDefinition(AlterKeyDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Key);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitKeyColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropKeyDefinition(DropKeyDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Key);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitKeyColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
		}
		
		protected virtual void EmitReferenceDefinitionBase(ReferenceDefinitionBase statement)
		{
			if (statement is ReferenceDefinition)
				EmitReferenceDefinition((ReferenceDefinition)statement);
			else if (statement is AlterReferenceDefinition)
				EmitAlterReferenceDefinition((AlterReferenceDefinition)statement);
			else if (statement is DropReferenceDefinition)
				EmitDropReferenceDefinition((DropReferenceDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitReferenceDefinition(ReferenceDefinition statement)
		{
			Append(Keywords.Reference);
			Space();
			Append(statement.ReferenceName);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitReferenceColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			Space();
			EmitReferencesDefinition(statement.ReferencesDefinition);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateReferenceDefinition(ReferenceDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitReferenceDefinition(statement);
		}
		
		protected virtual void EmitCreateReferenceStatement(CreateReferenceStatement statement)
		{
			Append(Keywords.Create);
			Space();
			if (statement.IsSession)
			{
				Append(Keywords.Session);
				Space();
			}
			Append(Keywords.Reference);
			Space();
			Append(statement.ReferenceName);
			Space();
			Append(statement.TableVarName);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitReferenceColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			Space();
			EmitReferencesDefinition(statement.ReferencesDefinition);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitAlterReferenceDefinition(AlterReferenceDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Reference);
			Space();
			Append(statement.ReferenceName);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterReferenceStatement(AlterReferenceStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Reference);
			Space();
			Append(statement.ReferenceName);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropReferenceDefinition(DropReferenceDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Reference);
			Space();
			Append(statement.ReferenceName);
		}
		
		protected virtual void EmitDropReferenceStatement(DropReferenceStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Reference);
			Space();
			Append(statement.ReferenceName);
		}
		
		protected virtual void EmitReferencesDefinition(ReferencesDefinition statement)
		{
			Append(Keywords.Reference);
			Space();
			Append(statement.TableVarName);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitReferenceColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			Space();

			switch (statement.UpdateReferenceAction)
			{
				case ReferenceAction.Require: Space(); Append(Keywords.Update); Space(); Append(Keywords.Require); break;
				case ReferenceAction.Cascade: Space(); Append(Keywords.Update); Space(); Append(Keywords.Cascade); break;
				case ReferenceAction.Clear: Space(); Append(Keywords.Update); Space(); Append(Keywords.Clear); break;
				case ReferenceAction.Set:
					Space();
					Append(Keywords.Update);
					Space();
					Append(Keywords.Set);
					Space();
					Append(Keywords.BeginList);
					Space();
					for (int index = 0; index < statement.UpdateReferenceExpressions.Count; index++)
					{
						if (index > 0)
							EmitListSeparator();
						EmitExpression(statement.UpdateReferenceExpressions[index]);
					}
					Space();
					Append(Keywords.EndList);
				break;
			}

			switch (statement.DeleteReferenceAction)
			{
				case ReferenceAction.Require: Space(); Append(Keywords.Delete); Space(); Append(Keywords.Require); break;
				case ReferenceAction.Cascade: Space(); Append(Keywords.Delete); Space(); Append(Keywords.Cascade); break;
				case ReferenceAction.Clear: Space(); Append(Keywords.Delete); Space(); Append(Keywords.Clear); break;
				case ReferenceAction.Set:
					Space();
					Append(Keywords.Delete);
					Space();
					Append(Keywords.Set);
					Space();
					Append(Keywords.BeginList);
					Space();
					for (int index = 0; index < statement.DeleteReferenceExpressions.Count; index++)
					{
						if (index > 0)
							EmitListSeparator();
						EmitExpression(statement.DeleteReferenceExpressions[index]);
					}
					Space();
					Append(Keywords.EndList);
				break;
			}
		}
		
		protected virtual void EmitOrderDefinitionBase(OrderDefinitionBase statement)
		{
			if (statement is OrderDefinition)
				EmitOrderDefinition((OrderDefinition)statement);
			else if (statement is AlterOrderDefinition)
				EmitAlterOrderDefinition((AlterOrderDefinition)statement);
			else if (statement is DropOrderDefinition)
				EmitDropOrderDefinition((DropOrderDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitOrderDefinition(OrderDefinition statement)
		{
			Append(Keywords.Order);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateOrderDefinition(OrderDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitOrderDefinition(statement);
		}
		
		protected virtual void EmitAlterOrderDefinition(AlterOrderDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Order);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropOrderDefinition(DropOrderDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Order);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(statement.Columns[index]);
			}
			Space();
			Append(Keywords.EndList);
		}
		
		protected virtual void EmitConstraintDefinitionBase(ConstraintDefinitionBase statement)
		{
			if (statement is ConstraintDefinition)
				EmitConstraintDefinition((ConstraintDefinition)statement);
			else if (statement is AlterConstraintDefinition)
				EmitAlterConstraintDefinition((AlterConstraintDefinition)statement);
			else if (statement is DropConstraintDefinition)
				EmitDropConstraintDefinition((DropConstraintDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitConstraintDefinition(ConstraintDefinition statement)
		{
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
			Space();
			Append(Keywords.BeginGroup);
			EmitExpression(statement.Expression);
			Append(Keywords.EndGroup);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateConstraintDefinition(CreateConstraintDefinition statement)
		{
			if (statement is ConstraintDefinition)
				EmitConstraintDefinition((ConstraintDefinition)statement);
			else
				EmitTransitionConstraintDefinition((TransitionConstraintDefinition)statement);
		}
		
		protected virtual void EmitTransitionConstraintDefinition(TransitionConstraintDefinition statement)
		{
			Append(Keywords.Transition);
			Space();
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
			Space();
			IncreaseIndent();
			if (statement.OnInsertExpression != null)
			{
				NewLine();
				Indent();
				Append(Keywords.On);
				Space();
				Append(Keywords.Insert);
				Space();
				EmitExpression(statement.OnInsertExpression);
			}
			if (statement.OnUpdateExpression != null)
			{
				NewLine();
				Indent();
				Append(Keywords.On);
				Space();
				Append(Keywords.Update);
				Space();
				EmitExpression(statement.OnUpdateExpression);
			}
			if (statement.OnDeleteExpression != null)
			{
				NewLine();
				Indent();
				Append(Keywords.On);
				Space();
				Append(Keywords.Delete);
				Space();

				EmitExpression(statement.OnDeleteExpression);
			}
			NewLine();
			Indent();
			EmitMetaData(statement.MetaData);
			DecreaseIndent();
		}
		
		protected virtual void EmitCreateConstraintDefinition(ConstraintDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitConstraintDefinition(statement);
		}
		
		protected virtual void EmitCreateCreateConstraintDefinition(CreateConstraintDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitCreateConstraintDefinition(statement);
		}
		
		protected virtual void EmitCreateConstraintStatement(CreateConstraintStatement statement)
		{
			Append(Keywords.Create);
			Space();
			if (statement.IsSession)
			{
				Append(Keywords.Session);
				Space();
			}
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
			Space();
			Append(Keywords.BeginGroup);
			EmitExpression(statement.Expression);
			Append(Keywords.EndGroup);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitAlterConstraintDefinitionBase(AlterConstraintDefinitionBase statement)
		{
			if (statement is AlterConstraintDefinition)
				EmitAlterConstraintDefinition((AlterConstraintDefinition)statement);
			else
				EmitAlterTransitionConstraintDefinition((AlterTransitionConstraintDefinition)statement);
		}
		
		protected virtual void EmitAlterConstraintDefinition(AlterConstraintDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
			if (statement.Expression != null)
			{
				Space();
				Append(Keywords.BeginGroup);
				EmitExpression(statement.Expression);
				Append(Keywords.EndGroup);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitAlterTransitionConstraintDefinitionItem(string transition, AlterTransitionConstraintDefinitionItemBase item)
		{
			if (item is AlterTransitionConstraintDefinitionCreateItem)
			{
				NewLine();
				Indent();
				Append(Keywords.Create);
				Space();
				Append(Keywords.On);
				Space();
				Append(transition);
				Space();
				EmitExpression(((AlterTransitionConstraintDefinitionCreateItem)item).Expression);
			}
			else if (item is AlterTransitionConstraintDefinitionAlterItem)
			{
				NewLine();
				Indent();
				Append(Keywords.Alter);
				Space();
				Append(Keywords.On);
				Space();
				Append(transition);
				Space();
				EmitExpression(((AlterTransitionConstraintDefinitionAlterItem)item).Expression);
			}
			else if (item is AlterTransitionConstraintDefinitionDropItem)
			{
				NewLine();
				Indent();
				Append(Keywords.Drop);
				Space();
				Append(Keywords.On);
				Space();
				Append(transition);
			}
		}
		
		protected virtual void EmitAlterTransitionConstraintDefinition(AlterTransitionConstraintDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Transition);
			Space();
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
			IncreaseIndent();
			EmitAlterTransitionConstraintDefinitionItem(Keywords.Insert, statement.OnInsert);
			EmitAlterTransitionConstraintDefinitionItem(Keywords.Update, statement.OnUpdate);
			EmitAlterTransitionConstraintDefinitionItem(Keywords.Delete, statement.OnDelete);
			if (statement.AlterMetaData != null)
			{
				NewLine();
				Indent();
				EmitAlterMetaData(statement.AlterMetaData);
			}
			DecreaseIndent();
			NewLine();
			Indent();
		}
		
		protected virtual void EmitAlterConstraintStatement(AlterConstraintStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
			if (statement.Expression != null)
			{
				Space();
				Append(Keywords.BeginGroup);
				EmitExpression(statement.Expression);
				Append(Keywords.EndGroup);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropConstraintDefinition(DropConstraintDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			if (statement.IsTransition)
			{
				Append(Keywords.Transition);
				Space();
			}
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
		}
		
		protected virtual void EmitDropConstraintStatement(DropConstraintStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Constraint);
			Space();
			Append(statement.ConstraintName);
		}
		
		protected virtual void EmitAttachStatementBase(AttachStatementBase statement)
		{
			if (statement is AttachStatement)
				EmitAttachStatement((AttachStatement)statement);
			else if (statement is InvokeStatement)
				EmitInvokeStatement((InvokeStatement)statement);
			else if (statement is DetachStatement)
				EmitDetachStatement((DetachStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitAttachStatement(AttachStatement statement)
		{
			Append(Keywords.Attach);
			Space();
			Append(statement.OperatorName);
			Space();
			Append(Keywords.To);
			Space();
			EmitEventSourceSpecifier(statement.EventSourceSpecifier);
			Space();
			EmitEventSpecifier(statement.EventSpecifier);
			Space();
			if (statement.BeforeOperatorNames.Count > 0)
			{
				Append(Keywords.Before);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < statement.BeforeOperatorNames.Count; index++)
				{
					if (index > 1)
						EmitListSeparator();
					Append(statement.BeforeOperatorNames[index]);
				}
				Space();
				Append(Keywords.EndList);
			}
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitInvokeStatement(InvokeStatement statement)
		{
			Append(Keywords.Invoke);
			Space();
			Append(statement.OperatorName);
			Space();
			Append(Keywords.On);
			Space();
			EmitEventSourceSpecifier(statement.EventSourceSpecifier);
			Space();
			EmitEventSpecifier(statement.EventSpecifier);
			Append(Keywords.Before);
			Space();
			Append(Keywords.BeginList);
			Space();
			for (int index = 0; index < statement.BeforeOperatorNames.Count; index++)
			{
				if (index > 1)
					EmitListSeparator();
				Append(statement.BeforeOperatorNames[index]);
			}
			Space();
			Append(Keywords.EndList);
		}
		
		protected virtual void EmitDetachStatement(DetachStatement statement)
		{
			Append(Keywords.Detach);
			Space();
			Append(statement.OperatorName);
			Space();
			Append(Keywords.From);
			Space();
			EmitEventSourceSpecifier(statement.EventSourceSpecifier);
			Space();
			EmitEventSpecifier(statement.EventSpecifier);
		}
		
		protected virtual void EmitEventSourceSpecifier(EventSourceSpecifier statement)
		{
			if (statement is ObjectEventSourceSpecifier)
				EmitObjectEventSourceSpecifier((ObjectEventSourceSpecifier)statement);
			else if (statement is ColumnEventSourceSpecifier)
				EmitColumnEventSourceSpecifier((ColumnEventSourceSpecifier)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitObjectEventSourceSpecifier(ObjectEventSourceSpecifier statement)
		{
			Append(statement.ObjectName);
		}
		
		protected virtual void EmitColumnEventSourceSpecifier(ColumnEventSourceSpecifier statement)
		{
			Append(statement.ColumnName);
			Space();
			Append(Keywords.In);
			Space();
			Append(statement.TableVarName);
		}
		
		protected virtual void EmitEventSpecifier(EventSpecifier statement)
		{
			Append(Keywords.On);
			Space();
			Append(Keywords.BeginList);
			Space();
			bool first = true;
			if ((statement.EventType & EventType.BeforeInsert) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.Before);
				Space();
				Append(Keywords.Insert);
			}

			if ((statement.EventType & EventType.BeforeUpdate) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.Before);
				Space();
				Append(Keywords.Update);
			}

			if ((statement.EventType & EventType.BeforeDelete) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.Before);
				Space();
				Append(Keywords.Delete);
			}

			if ((statement.EventType & EventType.AfterInsert) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.After);
				Space();
				Append(Keywords.Insert);
			}

			if ((statement.EventType & EventType.AfterUpdate) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.After);
				Space();
				Append(Keywords.Update);
			}

			if ((statement.EventType & EventType.AfterDelete) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.After);
				Space();
				Append(Keywords.Delete);
			}

			if ((statement.EventType & EventType.Default) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.Default);
			}

			if ((statement.EventType & EventType.Change) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.Change);
			}

			if ((statement.EventType & EventType.Validate) != 0)
			{
				if (!first)
					EmitListSeparator();
				else
					first = false;
				Append(Keywords.Validate);
			}
			Space();
			Append(Keywords.EndList);
		}
		
		protected virtual void EmitRightStatementBase(RightStatementBase statement)
		{
			if (statement is GrantStatement)
				EmitGrantStatement((GrantStatement)statement);
			else if (statement is RevokeStatement)
				EmitRevokeStatement((RevokeStatement)statement);
			else if (statement is RevertStatement)
				EmitRevertStatement((RevertStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitGrantStatement(GrantStatement statement)
		{
			Append(Keywords.Grant);
			Space();
			EmitRightSpecifier(statement);
			if (statement.Target != null)
			{
				Space();
				Append(Keywords.On);
				Space();
				EmitCatalogObjectSpecifier(statement.Target);
			}
			Space();
			Append(Keywords.To);
			Space();
			EmitSecuritySpecifier(statement);
		}
		
		protected virtual void EmitRevokeStatement(RevokeStatement statement)
		{
			Append(Keywords.Revoke);
			Space();
			EmitRightSpecifier(statement);
			if (statement.Target != null)
			{
				Space();
				Append(Keywords.On);
				Space();
				EmitCatalogObjectSpecifier(statement.Target);
			}
			Space();
			Append(Keywords.From);
			Space();
			EmitSecuritySpecifier(statement);
		}
		
		protected virtual void EmitRevertStatement(RevertStatement statement)
		{
			Append(Keywords.Revert);
			Space();
			EmitRightSpecifier(statement);
			if (statement.Target != null)
			{
				Space();
				Append(Keywords.On);
				Space();
				EmitCatalogObjectSpecifier(statement.Target);
			}
			Space();
			Append(Keywords.For);
			Space();
			EmitSecuritySpecifier(statement);
		}
		
		protected virtual void EmitRightSpecifier(RightStatementBase statement)
		{
			switch (statement.RightType)
			{
				case RightSpecifierType.All : Append(Keywords.All); break;
				case RightSpecifierType.Usage : Append(Keywords.Usage); break;
				default:
					Append(Keywords.BeginList);
					Space();
					for (int index = 0; index < statement.Rights.Count; index++)
					{
						if (index > 0)
						{
							Append(Keywords.ListSeparator);
							Space();
						}
						Append(statement.Rights[index].RightName);
					}
					Space();
					Append(Keywords.EndList);
				break;
			}
		}
		
		protected virtual void EmitCatalogObjectSpecifier(CatalogObjectSpecifier specifier)
		{
			if (specifier.IsOperator)
				EmitOperatorSpecifier(specifier.ObjectName, specifier.FormalParameterSpecifiers);
			else
				Append(specifier.ObjectName);
		}
		
		protected virtual void EmitSecuritySpecifier(RightStatementBase statement)
		{
			switch (statement.GranteeType)
			{
				case GranteeType.User :
					Append(Keywords.User);
					Space();
					Append(@"""");
					Append(statement.Grantee.Replace(@"""", @""""""));
					Append(@"""i");
				break;
				
				case GranteeType.Role :
					Append(Keywords.Role);
					Space();
					Append(statement.Grantee);
					if (statement.IsInherited)
					{
						Space();
						Append(Keywords.Inherited);
					}
				break;
				
				case GranteeType.Group :
					Append(Keywords.Group);
					Space();
					Append(@"""""");
					Append(statement.Grantee.Replace(@"""", @""""""));
					Append(@"""""i");
					if (statement.IsInherited)
					{
						Space();
						Append(Keywords.Inherited);
					}
					if (statement.ApplyRecursively)
					{
						Space();
						Append(Keywords.Apply);
						Space();
						Append(Keywords.Recursively);
					}
					if (statement.IncludeUsers)
					{
						Space();
						Append(Keywords.Include);
						Space();
						Append(Keywords.Users);
					}
				break;
			}
		}
		
		protected virtual void EmitDefaultDefinitionBase(DefaultDefinitionBase statement)
		{
			if (statement is DefaultDefinition)
				EmitDefaultDefinition((DefaultDefinition)statement);
			else if (statement is AlterDefaultDefinition)
				EmitAlterDefaultDefinition((AlterDefaultDefinition)statement);
			else if (statement is DropDefaultDefinition)
				EmitDropDefaultDefinition((DropDefaultDefinition)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitSortDefinition(SortDefinition statement)
		{
			Append(Keywords.Sort);
			Space();
			EmitExpression(statement.Expression);
		}
		
		protected virtual void EmitCreateSortStatement(CreateSortStatement statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Sort);
			Space();
			Append(statement.ScalarTypeName);
			Space();
			Append(Keywords.Using);
			Space();
			EmitExpression(statement.Expression);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitAlterSortStatement(AlterSortStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Sort);
			Space();
			Append(statement.ScalarTypeName);
			Space();
			if (statement.Expression != null)
			{
				Append(Keywords.Using);
				Space();
				EmitExpression(statement.Expression);
			}
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropSortStatement(DropSortStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Sort);
			Space();
			Append(statement.ScalarTypeName);
		}
		
		protected virtual void EmitCreateRoleStatement(CreateRoleStatement statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Role);
			Space();
			Append(statement.RoleName);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitAlterRoleStatement(AlterRoleStatement statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Role);
			Space();
			Append(statement.RoleName);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropRoleStatement(DropRoleStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Role);
			Space();
			Append(statement.RoleName);
		}
		
		protected virtual void EmitCreateRightStatement(CreateRightStatement statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Right);
			Space();
			Append(statement.RightName);
		}
		
		protected virtual void EmitDropRightStatement(DropRightStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Right);
			Space();
			Append(statement.RightName);
		}
		
		protected virtual void EmitCreateConversionStatement(CreateConversionStatement statement)
		{
			Append(Keywords.Create);
			Space();
			Append(Keywords.Conversion);
			Space();
			EmitTypeSpecifier(statement.SourceScalarTypeName);
			Space();
			Append(Keywords.To);
			Space();
			EmitTypeSpecifier(statement.TargetScalarTypeName);
			Space();
			Append(Keywords.Using);
			Space();
			EmitIdentifierExpression(statement.OperatorName);
			Space();
			Append(statement.IsNarrowing ? Keywords.Narrowing : Keywords.Widening);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitDropConversionStatement(DropConversionStatement statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Conversion);
			Space();
			EmitTypeSpecifier(statement.SourceScalarTypeName);
			Space();
			Append(Keywords.To);
			Space();
			EmitTypeSpecifier(statement.TargetScalarTypeName);
		}
		
		protected virtual void EmitDefaultDefinition(DefaultDefinition statement)
		{
			Append(Keywords.Default);
			Space();
			Append(Keywords.BeginGroup);
			EmitExpression(statement.Expression);
			Append(Keywords.EndGroup);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateDefaultDefinition(DefaultDefinition statement)
		{
			Append(Keywords.Create);
			Space();
			EmitDefaultDefinition(statement);
		}
		
		protected virtual void EmitAlterDefaultDefinition(AlterDefaultDefinition statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Default);
			if (statement.Expression != null)
			{
				Space();
				Append(Keywords.BeginGroup);
				EmitExpression(statement.Expression);
				Append(Keywords.EndGroup);
			}
			Space();
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropDefaultDefinition(DropDefaultDefinition statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Default);
		}
		
		protected virtual void EmitClassDefinition(ClassDefinition statement)
		{
			if (statement != null)
			{
				Space();
				Append(Keywords.Class);
				Space();
				Append(@"""""");
				Append(statement.ClassName.Replace(@"""", @""""""));
				Append(@"""""");
				
				if (statement.Attributes.Count > 0)
				{
					Space();
					Append(Keywords.Attributes);
					Space();
					Append(Keywords.BeginList);
					Space();
					for (int index = 0; index < statement.Attributes.Count; index++)
					{
						if (index > 0)
							EmitListSeparator();
						EmitClassAttributeDefinition(statement.Attributes[index]);
					}
					Space();
					Append(Keywords.EndList);
				}
			}
		}
		
		protected virtual void EmitAlterClassDefinition(AlterClassDefinition statement)
		{
			if (statement != null)
			{
				Space();
				Append(Keywords.Alter);
				Space();
				Append(Keywords.Class);
				if (statement.ClassName != String.Empty)
				{
					Space();
					Append(@"""""");
					Append(statement.ClassName.Replace(@"""", @""""""));
					Append(@"""""");
				}
				if 
					(
						(statement.CreateAttributes.Count > 0) || 
						(statement.AlterAttributes.Count > 0) || 
						(statement.DropAttributes.Count > 0)
					)
				{
					Space();
					Append(Keywords.BeginList);
					Space();
					bool first = true;
					foreach (ClassAttributeDefinition attribute in statement.CreateAttributes)
					{
						if (!first)
							EmitListSeparator();
						else
							first = false;
						Append(Keywords.Create);
						Space();
						EmitClassAttributeDefinition(attribute);
					}
					
					foreach (ClassAttributeDefinition attribute in statement.AlterAttributes)
					{
						if (!first)
							EmitListSeparator();
						else
							first = false;
						Append(Keywords.Alter);
						Space();
						EmitClassAttributeDefinition(attribute);
					}
					
					foreach (ClassAttributeDefinition attribute in statement.DropAttributes)
					{
						if (!first)
							EmitListSeparator();
						else
							first = false;
						Append(Keywords.Drop);
						Space();
						Append(@"""""");
						Append(attribute.AttributeName.Replace(@"""", @""""""));
						Append(@"""""");
					}

					Space();
					Append(Keywords.EndList);
				}
			}
		}
		
		protected virtual void EmitClassAttributeDefinition(ClassAttributeDefinition statement)
		{
			Append(@"""""");
			Append(statement.AttributeName.Replace(@"""", @""""""));
			Append(@"""""");
			Space();
			Append(Keywords.Equal);
			Append(@"""""");
			Append(statement.AttributeValue.Replace(@"""", @""""""));
			Append(@"""""");
		}
		
		protected virtual void EmitNamedTypeSpecifier(NamedTypeSpecifier statement)
		{
			if (statement is FormalParameter)
				EmitFormalParameter((FormalParameter)statement);
			else
			{
				Append(statement.Identifier);
				Space();
				Append(Keywords.TypeSpecifier);
				Space();
				EmitTypeSpecifier(statement.TypeSpecifier);
			};
		}
		
		protected virtual void EmitFormalParameter(FormalParameter statement)
		{
			switch (statement.Modifier)
			{
				case Modifier.Var: Append(Keywords.Var); Space(); break;
				case Modifier.Const: Append(Keywords.Const); Space(); break;
			}
			Append(statement.Identifier);
			Space();
			Append(Keywords.TypeSpecifier);
			Space();
			EmitTypeSpecifier(statement.TypeSpecifier);
		}
		
		protected virtual void EmitFormalParameterSpecifier(FormalParameterSpecifier statement)
		{
			switch (statement.Modifier)
			{
				case Modifier.Var: Append(Keywords.Var); Space(); break;
				case Modifier.Const: Append(Keywords.Const); Space(); break;
			}
			EmitTypeSpecifier(statement.TypeSpecifier);
		}
		
		protected void EmitOperatorSpecifier(OperatorSpecifier specifier)
		{
			EmitOperatorSpecifier(specifier.OperatorName, specifier.FormalParameterSpecifiers);
		}
		
		protected virtual void EmitOperatorSpecifier(string operatorName, FormalParameterSpecifiers formalParameterSpecifiers)
		{
			Append(operatorName);
			Append(Keywords.BeginGroup);
			for (int index = 0; index < formalParameterSpecifiers.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitFormalParameterSpecifier(formalParameterSpecifiers[index]);
			}
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitTypeSpecifier(TypeSpecifier statement)
		{
			if (statement is GenericTypeSpecifier)
				EmitGenericTypeSpecifier((GenericTypeSpecifier)statement);
			else if (statement is ScalarTypeSpecifier)
				EmitScalarTypeSpecifier((ScalarTypeSpecifier)statement);
			else if (statement is RowTypeSpecifier)
				EmitRowTypeSpecifier((RowTypeSpecifier)statement);
			else if (statement is TableTypeSpecifier)
				EmitTableTypeSpecifier((TableTypeSpecifier)statement);
			else if (statement is ListTypeSpecifier)
				EmitListTypeSpecifier((ListTypeSpecifier)statement);
			else if (statement is CursorTypeSpecifier)
				EmitCursorTypeSpecifier((CursorTypeSpecifier)statement);
			else if (statement is TypeOfTypeSpecifier)
				EmitTypeOfTypeSpecifier((TypeOfTypeSpecifier)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitGenericTypeSpecifier(GenericTypeSpecifier statement)
		{
			Append(Keywords.Generic);
		}
		
		protected virtual void EmitScalarTypeSpecifier(ScalarTypeSpecifier statement)
		{
			if (statement.IsGeneric)
			{
				Append(Keywords.Generic);
				Space();
				Append(Keywords.Scalar);
			}
			else
				Append(statement.ScalarTypeName);
		}
		
		protected virtual void EmitRowTypeSpecifier(RowTypeSpecifier statement)
		{
			if (statement.IsGeneric)
			{
				Append(Keywords.Generic);
				Space();
				Append(Keywords.Row);
			}
			else
			{
				Append(Keywords.Row);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < statement.Columns.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					EmitNamedTypeSpecifier(statement.Columns[index]);
				}
				Space();
				Append(Keywords.EndList);
			}
		}

		protected virtual void EmitTableTypeSpecifier(TableTypeSpecifier statement)
		{
			if (statement.IsGeneric)
			{
				Append(Keywords.Generic);
				Space();
				Append(Keywords.Table);
			}
			else
			{
				bool first = true;
				Append(Keywords.Table);
				Space();
				Append(Keywords.BeginList);
				Space();
				for (int index = 0; index < statement.Columns.Count; index++)
				{
					if (!first)
						EmitListSeparator();
					else
						first = false;
					EmitNamedTypeSpecifier(statement.Columns[index]);
				}

				Space();
				Append(Keywords.EndList);
			}
		}

		protected virtual void EmitListTypeSpecifier(ListTypeSpecifier statement)
		{
			if (statement.IsGeneric)
			{
				Append(Keywords.List);
			}
			else
			{
				Append(Keywords.List);
				Append(Keywords.BeginGroup);
				EmitTypeSpecifier(statement.TypeSpecifier);
				Append(Keywords.EndGroup);
			}
		}
		
		protected virtual void EmitCursorTypeSpecifier(CursorTypeSpecifier statement)
		{
			if (statement.IsGeneric)
			{
				Append(Keywords.Generic);
				Space();
				Append(Keywords.Cursor);
			}
			else
			{
				Append(Keywords.Cursor);
				Append(Keywords.BeginGroup);
				EmitTypeSpecifier(statement.TypeSpecifier);
				Append(Keywords.EndGroup);
			}
		}
		
		protected virtual void EmitTypeOfTypeSpecifier(TypeOfTypeSpecifier statement)
		{
			Append(Keywords.TypeOf);
			Append(Keywords.BeginGroup);
			EmitExpression(statement.Expression);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitDeviceMapItem(DeviceMapItem statement)
		{
			if (statement is DeviceScalarTypeMapBase)
				EmitDeviceScalarTypeMapBase((DeviceScalarTypeMapBase)statement);
			else if (statement is DeviceOperatorMapBase)
				EmitDeviceOperatorMapBase((DeviceOperatorMapBase)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitDeviceScalarTypeMapBase(DeviceScalarTypeMapBase statement)
		{
			if (statement is DeviceScalarTypeMap)
				EmitDeviceScalarTypeMap((DeviceScalarTypeMap)statement);
			else if (statement is AlterDeviceScalarTypeMap)
				EmitAlterDeviceScalarTypeMap((AlterDeviceScalarTypeMap)statement);
			else if (statement is DropDeviceScalarTypeMap)
				EmitDropDeviceScalarTypeMap((DropDeviceScalarTypeMap)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitDeviceScalarTypeMap(DeviceScalarTypeMap statement)
		{
			Append(Keywords.Type);
			Space();
			Append(statement.ScalarTypeName);
			EmitClassDefinition(statement.ClassDefinition);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateDeviceScalarTypeMap(DeviceScalarTypeMap statement)
		{
			Append(Keywords.Create);
			Space();
			EmitDeviceScalarTypeMap(statement);
		}
		
		protected virtual void EmitAlterDeviceScalarTypeMap(AlterDeviceScalarTypeMap statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Type);
			Space();
			Append(statement.ScalarTypeName);
			EmitAlterClassDefinition(statement.AlterClassDefinition);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropDeviceScalarTypeMap(DropDeviceScalarTypeMap statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Type);
			Space();
			Append(statement.ScalarTypeName);
		}
		
		protected virtual void EmitDeviceOperatorMapBase(DeviceOperatorMapBase statement)
		{
			if (statement is DeviceOperatorMap)
				EmitDeviceOperatorMap((DeviceOperatorMap)statement);
			else if (statement is AlterDeviceOperatorMap)
				EmitAlterDeviceOperatorMap((AlterDeviceOperatorMap)statement);
			else if (statement is DropDeviceOperatorMap)
				EmitDropDeviceOperatorMap((DropDeviceOperatorMap)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected virtual void EmitDeviceOperatorMap(DeviceOperatorMap statement)
		{
			Append(Keywords.Operator);
			Space();
			EmitOperatorSpecifier(statement.OperatorSpecifier);
			if (statement.ClassDefinition != null)
				EmitClassDefinition(statement.ClassDefinition);
			EmitMetaData(statement.MetaData);
		}
		
		protected virtual void EmitCreateDeviceOperatorMap(DeviceOperatorMap statement)
		{
			Append(Keywords.Create);
			Space();
			EmitDeviceOperatorMap(statement);
		}
		
		protected virtual void EmitAlterDeviceOperatorMap(AlterDeviceOperatorMap statement)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Operator);
			Space();
			EmitOperatorSpecifier(statement.OperatorSpecifier);
			EmitAlterClassDefinition(statement.AlterClassDefinition);
			EmitAlterMetaData(statement.AlterMetaData);
		}
		
		protected virtual void EmitDropDeviceOperatorMap(DropDeviceOperatorMap statement)
		{
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Operator);
			Space();
			EmitOperatorSpecifier(statement.OperatorSpecifier);
		}
	}
}

