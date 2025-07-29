/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
namespace Alphora.Dataphor.DAE.Language.SQL
{
	using System;
	using System.Text;
	
	using Alphora.Dataphor.DAE.Language;
	
	public class SQLTextEmitter : BasicTextEmitter, ICloneable
	{
		private bool _useStatementTerminator = true;
		public bool UseStatementTerminator
		{
			set { _useStatementTerminator = value; }
			get { return _useStatementTerminator; }
		}

		private bool _useQuotedIdentifiers = true;
		public bool UseQuotedIdentifiers
		{
			set { _useQuotedIdentifiers = value;}
			get { return _useQuotedIdentifiers;}
		}
		
		protected override void EmitExpression(Expression expression)
		{
			if (expression is QualifiedFieldExpression)
				EmitQualifiedFieldExpression((QualifiedFieldExpression)expression);
			else if (expression is TableExpression)
				EmitTableExpression((TableExpression)expression);
			else if (expression is AggregateCallExpression)
				EmitAggregateCallExpression((AggregateCallExpression)expression);
			else if (expression is UserExpression)
				EmitUserExpression((UserExpression)expression);
			else if (expression is QueryParameterExpression)
				EmitQueryParameterExpression((QueryParameterExpression)expression);
			else if ((expression is QueryExpression) || (expression is SelectExpression))
				EmitSubQueryExpression(expression);
			else if (expression is SelectStatementExpression)
				EmitSelectStatement(((SelectStatementExpression)expression).SelectStatement);
			else if (expression is CastExpression)
				EmitCastExpression((CastExpression)expression);
			else if (expression is ListExpression)
				EmitListExpression((ListExpression)expression);
			else
				base.EmitExpression(expression);
		}
		
		protected virtual void EmitQueryParameterExpression(QueryParameterExpression expression)
		{
			Append("@");
			Append(expression.ParameterName);
		}

		protected virtual void EmitCastExpression(CastExpression expression)
		{
			Append("cast(");
			EmitExpression(expression.Expression);
			Append(" as ");
			Append(expression.DomainName);
			Append(")");
		}
		
		protected virtual void EmitListExpression(ListExpression expression)
		{
			Append("( ");
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitExpression(expression.Expressions[index]);
			}
			Append(" )");
		}
		
		protected override void EmitValueExpression(ValueExpression expression)
		{
			if (expression.Value.IsNull)
				Append(Keywords.Null);
			else if (expression.Token == TokenType.Decimal)
			{
				decimal tempValue = (decimal)expression.Value.AsDecimal;
				if (Decimal.Truncate(tempValue) == tempValue)
					Append(String.Format(System.Globalization.NumberFormatInfo.InvariantInfo, "{0:F0}.0", tempValue));
				else
					Append(String.Format(System.Globalization.NumberFormatInfo.InvariantInfo, "{0:G}", tempValue));
			}
			else
				base.EmitValueExpression(expression);
		}
		
		protected override void EmitUnaryExpression(UnaryExpression expression)
		{
			if (expression.Instruction == "iIsNull")
			{
				EmitExpression(expression.Expression);
				Append(" is null");
			}
			else if (expression.Instruction == "iIsNotNull")
			{
				EmitExpression(expression.Expression);
				Append(" is not null");
			}
			else
			{
				base.EmitUnaryExpression(expression);
			}
		}

		protected virtual void EmitTerminatedStatement(Statement statement)
		{
			if (statement is SelectStatement)
				EmitSelectStatement((SelectStatement)statement);
			else if (statement is InsertStatement)
				EmitInsertStatement((InsertStatement)statement);
			else if (statement is UpdateStatement)
				EmitUpdateStatement((UpdateStatement)statement);
			else if (statement is DeleteStatement)
				EmitDeleteStatement((DeleteStatement)statement);
			else if (statement is CreateTableStatement)
				EmitCreateTableStatement((CreateTableStatement)statement);
			else if (statement is AlterTableStatement)
				EmitAlterTableStatement((AlterTableStatement)statement);
			else if (statement is DropTableStatement)
				EmitDropTableStatement((DropTableStatement)statement);
			else if (statement is CreateViewStatement)
				EmitCreateViewStatement((CreateViewStatement)statement);
			else if (statement is AlterViewStatement)
				EmitAlterViewStatement((AlterViewStatement)statement);
			else if (statement is DropViewStatement)
				EmitDropViewStatement((DropViewStatement)statement);
			else if (statement is CreateIndexStatement)
				EmitCreateIndexStatement((CreateIndexStatement)statement);
			else if (statement is DropIndexStatement)
				EmitDropIndexStatement((DropIndexStatement)statement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
			EmitStatementTerminator();
		}
		
		protected override void EmitStatement(Statement statement)
		{
			if (statement is Batch)
				EmitBatch((Batch)statement);
			else
				EmitTerminatedStatement(statement);
		}
		
		protected virtual void EmitBatch(Batch batch)
		{
			for (int index = 0; index < batch.Statements.Count; index++)
			{
				if (index > 0)
					NewLine();
				EmitStatement(batch.Statements[index]);
			}
		}

		protected virtual void EmitSelectStatement(SelectStatement selectStatement)
		{
			Indent();
			EmitQueryExpression(selectStatement.QueryExpression);
			if (selectStatement.OrderClause != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Order);
				Space();
				Append(Keywords.By);
				Space();
				for (int index = 0; index < selectStatement.OrderClause.Columns.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					EmitOrderFieldExpression(selectStatement.OrderClause.Columns[index]);
				}
			}
		}
		
		protected virtual void EmitOrderFieldExpression(OrderFieldExpression orderFieldExpression)
		{
			EmitQualifiedFieldExpression(orderFieldExpression);
			Space();
			Append(orderFieldExpression.Ascending ? Keywords.Asc : Keywords.Desc);
		}
		
		protected virtual void EmitIdentifier(string identifier)
		{
			if (identifier == "*")
				Append(identifier);
			else
			{
				if (_useQuotedIdentifiers)
				{
					Append("\"");
					Append(identifier);
					Append("\"");
				}
				else
				{
					Append(identifier);
				}
			}
		}
		
		protected virtual void EmitQualifiedFieldExpression(QualifiedFieldExpression expression)
		{
			if (!String.IsNullOrEmpty(expression.TableAlias))
			{
				EmitIdentifier(expression.TableAlias);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(expression.FieldName);
		}
		
		protected virtual void EmitQueryExpression(QueryExpression queryExpression)
		{
			EmitSelectExpression(queryExpression.SelectExpression);
			foreach (TableOperatorExpression tableOperatorExpression in queryExpression.TableOperators)
				EmitTableOperatorExpression(tableOperatorExpression);
		}
		
		protected virtual string GetTableOperatorKeyword(TableOperator tableOperator)
		{
			switch (tableOperator)
			{
				case TableOperator.Union: return Keywords.Union;
				case TableOperator.Intersect: return Keywords.Intersect;
				case TableOperator.Difference: return Keywords.Minus;
				default: throw new LanguageException(LanguageException.Codes.UnknownInstruction, tableOperator.ToString());
			}
		}
		
		protected virtual void EmitTableOperatorExpression(TableOperatorExpression tableOperatorExpression)
		{
			NewLine();
			Indent();
			Append(GetTableOperatorKeyword(tableOperatorExpression.TableOperator));
			if (!tableOperatorExpression.Distinct)
			{
				Space();
				Append(Keywords.All);
			}

			NewLine();
			Indent();
			EmitSelectExpression(tableOperatorExpression.SelectExpression);
		}
		
		protected virtual void EmitSelectExpression(SelectExpression expression)
		{
			Append(Keywords.Select);
			Space();
			IncreaseIndent();
			EmitSelectClause(expression.SelectClause);
			EmitFromClause(expression.FromClause);
			EmitWhereClause(expression.WhereClause);
			EmitGroupClause(expression.GroupClause);
			EmitHavingClause(expression.HavingClause);
			DecreaseIndent();
		}
		
		protected virtual void EmitSelectClause(SelectClause clause)
		{
			NewLine();
			Indent();
			if (clause.Distinct)
			{
				Append(Keywords.Distinct);
				Space();
			}
			if (clause.Columns.Count == 0)
				Append(Keywords.Star);
			for (int index = 0; index < clause.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitColumnExpression(clause.Columns[index]);
			}
		}
		
		protected virtual void EmitColumnExpression(ColumnExpression expression)
		{
			EmitExpression(expression.Expression);
			if (!String.IsNullOrEmpty(expression.ColumnAlias))
			{
				Space();
				Append(Keywords.As);
				Space();
				EmitIdentifier(expression.ColumnAlias);
			}
		}
		
		protected virtual void EmitAggregateCallExpression(AggregateCallExpression expression)
		{
			Append(expression.Identifier);
			Append(Keywords.BeginGroup);
			if (expression.IsDistinct)
			{
				Append(Keywords.Distinct);
				Space();
			}
            for (int index = 0; index < expression.Expressions.Count; index++)
            {
                if (index > 0)
                    EmitListSeparator();
                EmitExpression(expression.Expressions[index]);
            }         
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitUserExpression(UserExpression expression)
		{
			string[] arguments = new string[expression.Expressions.Count];
			SQLTextEmitter emitter = Clone();
			for (int index = 0; index < arguments.Length; index++)
				arguments[index] = emitter.Emit(expression.Expressions[index]);
				
			AppendFormat(expression.TranslationString, arguments);
		}
		
		protected virtual void EmitFromClause(FromClause clause)
		{
			if (clause is AlgebraicFromClause)
				EmitAlgebraicFromClause((AlgebraicFromClause)clause);
			else if (clause is CalculusFromClause)
				EmitCalculusFromClause((CalculusFromClause)clause);
		}
		
		protected virtual void EmitAlgebraicFromClause(AlgebraicFromClause clause)
		{
			NewLine();
			Indent();
			Append(Keywords.From);
			Append(" ");
			EmitTableSpecifier(clause.TableSpecifier);
			IncreaseIndent();
			for (int index = 0; index < clause.Joins.Count; index++)
				EmitJoinClause(clause.Joins[index]);
			DecreaseIndent();
		}
		
		protected virtual void EmitJoinClause(JoinClause clause)
		{
			NewLine();
			Indent();
			if (clause.JoinType == JoinType.Cross)
			{
				Append(Keywords.Cross);
				Space();
				Append(Keywords.Join);
				Space();
				EmitTableSpecifier(clause.FromClause.TableSpecifier);
			}
			else
			{
				switch (clause.JoinType)
				{
					case JoinType.Inner : Append(Keywords.Inner); break;
					case JoinType.Left : Append(Keywords.Left); Append(" "); Append(Keywords.Outer); break;
					case JoinType.Right : Append(Keywords.Right); Append(" "); Append(Keywords.Outer); break;
					default : throw new LanguageException(LanguageException.Codes.InvalidJoinType, clause.JoinType.ToString());
				}

				Space();
				Append(Keywords.Join);
				Space();
				EmitTableSpecifier(clause.FromClause.TableSpecifier);
				Space();
				Append(Keywords.On);
				Space();
				EmitExpression(clause.JoinExpression);
			}
			
			IncreaseIndent();
			for (int index = 0; index < clause.FromClause.Joins.Count; index++)
				EmitJoinClause(clause.FromClause.Joins[index]);
			DecreaseIndent();
		}
		
		protected virtual void EmitCalculusFromClause(CalculusFromClause clause)
		{
			NewLine();
			Indent();
			Append(Keywords.From);
			Space();
			for (int index = 0; index < clause.TableSpecifiers.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitTableSpecifier(clause.TableSpecifiers[index]);
			}
		}
		
		protected virtual void EmitSubQueryExpression(Expression expression)
		{
			Append(Keywords.BeginGroup);
			if (expression is QueryExpression)
				EmitQueryExpression((QueryExpression)expression);
			else if (expression is SelectExpression)
				EmitSelectExpression((SelectExpression)expression);
			else if (expression is SelectStatementExpression)
				EmitSelectStatement(((SelectStatementExpression)expression).SelectStatement);
			else
				throw new LanguageException(LanguageException.Codes.UnknownExpressionClass, expression.GetType().Name);
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitTableSpecifier(TableSpecifier tableSpecifier)
		{
			if (tableSpecifier.TableExpression is TableExpression)
				EmitTableExpression((TableExpression)tableSpecifier.TableExpression);
			else
				EmitSubQueryExpression(tableSpecifier.TableExpression);
				
			if (!String.IsNullOrEmpty(tableSpecifier.TableAlias))
			{
				Append(" ");
				Append(Keywords.As);
				Space();
				EmitIdentifier(tableSpecifier.TableAlias);
			}
		}
		
		protected virtual void EmitWhereClause(WhereClause clause)
		{
			if (clause != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Where);
				Space();
				EmitExpression(clause.Expression);
			}
		}
		
		protected virtual void EmitGroupClause(GroupClause clause)
		{
			if (clause != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Group);
				Space();
				Append(Keywords.By);
				Space();
				for (int index = 0; index < clause.Columns.Count; index++)
				{
					if (index > 0)
						EmitListSeparator();
					EmitExpression(clause.Columns[index]);
				}
			}
		}
		
		protected virtual void EmitHavingClause(HavingClause clause)
		{
			if (clause != null)
			{
				NewLine();
				Indent();
				Append(Keywords.Having);
				Space();
				EmitExpression(clause.Expression);
			}
		}
		
		protected virtual void EmitInsertStatement(InsertStatement insertStatement)
		{
			Indent();
			Append(Keywords.Insert);
			Space();
			Append(Keywords.Into);
			Space();
			EmitExpression(insertStatement.InsertClause.TableExpression);
			Append(Keywords.BeginGroup);
			for (int index = 0; index < insertStatement.InsertClause.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitInsertFieldExpression(insertStatement.InsertClause.Columns[index]);
			}
			Append(Keywords.EndGroup);
			NewLine();
			IncreaseIndent();
			Indent();
			if (insertStatement.Values is ValuesExpression)
				EmitValuesExpression((ValuesExpression)insertStatement.Values);
			else if (insertStatement.Values is QueryExpression)
				EmitQueryExpression((QueryExpression)insertStatement.Values);
			else if (insertStatement.Values is SelectExpression)
				EmitSelectExpression((SelectExpression)insertStatement.Values);
			DecreaseIndent();
		}
		
		protected virtual void EmitInsertFieldExpression(InsertFieldExpression expression)
		{
			EmitIdentifier(expression.FieldName);
		}
		
		protected virtual void EmitTableExpression(TableExpression expression)
		{
			if (!String.IsNullOrEmpty(expression.TableSchema))
			{
				EmitIdentifier(expression.TableSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(expression.TableName);
		}
		
		protected virtual void EmitValuesExpression(ValuesExpression expression)
		{
			Append(Keywords.Values);
			Append(Keywords.BeginGroup);
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitExpression(expression.Expressions[index]);
			}
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitUpdateStatement(UpdateStatement updateStatement)
		{
			Indent();
			Append(Keywords.Update);
			Append(" ");
			EmitExpression(updateStatement.UpdateClause.TableExpression);
			NewLine();
			IncreaseIndent();
			Indent();
			Append(Keywords.Set);
			Space();
			for (int index = 0; index < updateStatement.UpdateClause.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitUpdateFieldExpression(updateStatement.UpdateClause.Columns[index]);
			}
			
			EmitWhereClause(updateStatement.WhereClause);
			DecreaseIndent();
		}
		
		protected virtual void EmitUpdateFieldExpression(UpdateFieldExpression expression)
		{
			EmitIdentifier(expression.FieldName);
			Space();
			Append(Keywords.Equal);
			Space();
			EmitExpression(expression.Expression);
		}
		
		protected virtual void EmitDeleteStatement(DeleteStatement deleteStatement)
		{
			Indent();
			Append(Keywords.Delete);
			Space();
			Append(Keywords.From);
			Space();
			EmitExpression(deleteStatement.DeleteClause.TableExpression);
			IncreaseIndent();
			EmitWhereClause(deleteStatement.WhereClause);
			DecreaseIndent();
		}
		
		protected virtual void EmitCreateTableStatement(CreateTableStatement statement)
		{
			Indent();
			Append(Keywords.Create);
			Space();
			Append(Keywords.Table);
			Space();
			if (!String.IsNullOrEmpty(statement.TableSchema))
			{
				EmitIdentifier(statement.TableSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.TableName);
			NewLine();
			Indent();
			Append(Keywords.BeginGroup);
			IncreaseIndent();
			
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				NewLine();
				Indent();
				EmitColumnDefinition(statement.Columns[index]);
			}
			
			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitColumnDefinition(ColumnDefinition column)
		{
			EmitIdentifier(column.ColumnName);
			Space();
			Append(column.DomainName);
			Space();
			if (column.IsNullable)
				Append(Keywords.Null);
			else
			{
				Append(Keywords.Not);
				Space();
				Append(Keywords.Null);
			}
		}
		
		protected virtual void EmitAlterColumnDefinition(AlterColumnDefinition column)
		{
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Column);
			Space();
			EmitIdentifier(column.ColumnName);
			Space();
			if (column.DomainName != null)
				Append(column.DomainName);
			if (column.AlterNullable)
				if (column.IsNullable)
					Append(Keywords.Null);
				else
				{
					Append(Keywords.Not);
					Space();
					Append(Keywords.Null);
				}
		}
		
		protected virtual void EmitAlterTableStatement(AlterTableStatement statement)
		{
			Indent();
			Append(Keywords.Alter);
			Space();
			Append(Keywords.Table);
			Space();
			if (!String.IsNullOrEmpty(statement.TableSchema))
			{
				EmitIdentifier(statement.TableSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.TableName);
			Space();
			
			bool first = true;
			for (int index = 0; index < statement.AddColumns.Count; index++)
			{
				if (!first)
				{
					Append(Keywords.ListSeparator);
					Space();
				}
				else
					first = false;
				Append(Keywords.Add);
				Space();
				EmitColumnDefinition(statement.AddColumns[index]);
			}
			
			for (int index = 0; index < statement.AlterColumns.Count; index++)
			{
				if (!first)
				{
					Append(Keywords.ListSeparator);
					Space();
				}
				else
					first = false;
				EmitAlterColumnDefinition(statement.AlterColumns[index]);
			}
			
			for (int index = 0; index < statement.DropColumns.Count; index++)
			{
				if (!first)
				{
					Append(Keywords.ListSeparator);
					Space();
				}
				else
					first = false;
				Append(Keywords.Drop);
				Space();
				Append(Keywords.Column);
				Space();
				EmitIdentifier(statement.DropColumns[index].ColumnName);
			}
		}
		
		protected virtual void EmitDropTableStatement(DropTableStatement statement)
		{
			Indent();
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Table);
			Space();
			if (!String.IsNullOrEmpty(statement.TableSchema))
			{
				EmitIdentifier(statement.TableSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.TableName);
		}
		
		protected virtual void EmitCreateViewStatement(CreateViewStatement statement)
		{
			Indent();
			Append(Keywords.Create);
			Space();
			Append(Keywords.View);
			Space();
			if (!String.IsNullOrEmpty(statement.ViewSchema))
			{
				EmitIdentifier(statement.ViewSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.ViewName);
			NewLine();
			Indent();
			Append(Keywords.BeginGroup);
			IncreaseIndent();

            EmitExpression(statement.Expression);

			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitAlterViewStatement(AlterViewStatement statement)
		{
			Indent();
			Append(Keywords.Alter);
			Space();
			Append(Keywords.View);
			Space();
			if (!String.IsNullOrEmpty(statement.ViewSchema))
			{
				EmitIdentifier(statement.ViewSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.ViewName);
			NewLine();
			Indent();
			Append(Keywords.BeginGroup);
			IncreaseIndent();

            EmitExpression(statement.Expression);

			DecreaseIndent();
			NewLine();
			Indent();
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitDropViewStatement(DropViewStatement statement)
		{
			Indent();
			Append(Keywords.Drop);
			Space();
			Append(Keywords.View);
			Space();
			if (!String.IsNullOrEmpty(statement.ViewSchema))
			{
				EmitIdentifier(statement.ViewSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.ViewName);
		}
		
		protected virtual void EmitCreateIndexStatement(CreateIndexStatement statement)
		{
			Indent();
			Append(Keywords.Create);
			Space();
			if (statement.IsUnique)
				Append(Keywords.Unique);
			if (statement.IsClustered)
				Append(Keywords.Clustered);
			Space();
			Append(Keywords.Index);
			Space();
			if (!String.IsNullOrEmpty(statement.IndexSchema))
			{
				EmitIdentifier(statement.IndexSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.IndexName);
			Space();
			Append(Keywords.On);
			Space();
			if (!String.IsNullOrEmpty(statement.TableSchema))
			{
				EmitIdentifier(statement.TableSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.TableName);
			Append(Keywords.BeginGroup);
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(statement.Columns[index]);
			}
			Append(Keywords.EndGroup);
		}
		
		protected virtual void EmitOrderColumnDefinition(OrderColumnDefinition column)
		{
			EmitIdentifier(column.ColumnName);
			if (!column.Ascending)
			{
				Space();
				Append(Keywords.Desc);
			}
		}
		
		protected virtual void EmitDropIndexStatement(DropIndexStatement statement)
		{
			Indent();
			Append(Keywords.Drop);
			Space();
			Append(Keywords.Index);
			Space();
			if (!String.IsNullOrEmpty(statement.IndexSchema))
			{
				EmitIdentifier(statement.IndexSchema);
				Append(Keywords.Qualifier);
			}
			EmitIdentifier(statement.IndexName);
		}

		override protected void EmitStatementTerminator()
		{
			if (UseStatementTerminator)
				Append(";");
		}

		protected override string GetInstructionKeyword(string instruction)
		{
			if (instruction == "iConcatenation")
				return "||";
			else
				return base.GetInstructionKeyword(instruction);
		}

		public virtual SQLTextEmitter Clone()
		{
			SQLTextEmitter emitter = (SQLTextEmitter)Activator.CreateInstance(GetType());
			emitter.UseQuotedIdentifiers = UseQuotedIdentifiers;
			emitter.UseStatementTerminator = UseStatementTerminator;
			return emitter;
		}
		
		object ICloneable.Clone()
		{
			return Clone();
		}
	}
}
