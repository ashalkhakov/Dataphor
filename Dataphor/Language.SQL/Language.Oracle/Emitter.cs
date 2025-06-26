/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
namespace Alphora.Dataphor.DAE.Language.Oracle
{
	using System;
	using System.Text;
	
	using Alphora.Dataphor.DAE.Language;
	using SQL = Alphora.Dataphor.DAE.Language.SQL;
	
	public class OracleTextEmitter : SQL.SQLTextEmitter
	{
		public OracleTextEmitter()
		{
			// this is the default for the Oracle device, but it can be ovveridden.
			UseStatementTerminator = false;
		}

		protected override void EmitExpression(Expression expression)
		{
			if (expression is OuterJoinFieldExpression)
			{
				EmitQualifiedFieldExpression((SQL.QualifiedFieldExpression)expression);
				Append("(+)");
			}
			else
				base.EmitExpression(expression);
		}
		
		protected override void EmitAlterTableStatement(SQL.AlterTableStatement statement)
		{
			Indent();
			Append(SQL.Keywords.Alter);
			Space();
			Append(SQL.Keywords.Table);
			Space();
			EmitIdentifier(statement.TableName);
			
			for (int index = 0; index < statement.AddColumns.Count; index++)
			{
				Space();
				Append(SQL.Keywords.Add);
				Space();
				Append(SQL.Keywords.BeginGroup);
				EmitColumnDefinition(statement.AddColumns[index]);
				Append(SQL.Keywords.EndGroup);
			}
			
			for (int index = 0; index < statement.AlterColumns.Count; index++)
			{
				SQL.AlterColumnDefinition definition = statement.AlterColumns[index];
				if (definition.AlterNullable)
				{
					Space();
					Append("modify");
					Space();
					EmitIdentifier(definition.ColumnName);
					Space();
					if (definition.IsNullable)
						Append(SQL.Keywords.Null);
					else
					{
						Append(SQL.Keywords.Not);
						Space();
						Append(SQL.Keywords.Null);
					}
				}
			}
			
			for (int index = 0; index < statement.DropColumns.Count; index++)
			{
				Space();
				Append(SQL.Keywords.Drop);
				Space();
				Append(SQL.Keywords.BeginGroup);
				EmitIdentifier(statement.DropColumns[index].ColumnName);
				Append(SQL.Keywords.EndGroup);
			}
		}

		protected override void EmitTableSpecifier(SQL.TableSpecifier tableSpecifier)
		{
			if (tableSpecifier.TableExpression is SQL.TableExpression)
				EmitTableExpression((SQL.TableExpression)tableSpecifier.TableExpression);
			else
				EmitSubQueryExpression(tableSpecifier.TableExpression);
				
			if (tableSpecifier.TableAlias != String.Empty)
			{
				Space();
				EmitIdentifier(tableSpecifier.TableAlias);
			}
		}

		protected override void EmitSelectExpression(SQL.SelectExpression expression)
		{
			Append(SQL.Keywords.Select);
			Append(" /*+ ");
			Append(expression is SelectExpression ? ((SelectExpression)expression).OptimizerHints : "FIRST_ROWS(20)");
			Append("*/ ");
			IncreaseIndent();
			EmitSelectClause(expression.SelectClause);
			EmitFromClause(expression.FromClause);
			EmitWhereClause(expression.WhereClause);
			EmitGroupClause(expression.GroupClause);
			EmitHavingClause(expression.HavingClause);
			DecreaseIndent();
		}

		protected override void EmitCreateIndexStatement(SQL.CreateIndexStatement statement)
		{
			Indent();
			Append(SQL.Keywords.Create);
			Space();
			if (statement.IsUnique)
			{
				Append(SQL.Keywords.Unique);
				Space();
			}
			//if (AStatement.IsClustered)
			//	AppendFormat("{0} ", SQL.Keywords.Clustered);
			Append(SQL.Keywords.Index);
			Space();
			if (statement.IndexSchema != String.Empty)
			{
				EmitIdentifier(statement.IndexSchema);
				Append(SQL.Keywords.Qualifier);
			}
			EmitIdentifier(statement.IndexName);
			Space();
			Append(SQL.Keywords.On);
			Space();
			if (statement.TableSchema != String.Empty)
			{
				EmitIdentifier(statement.TableSchema);
				Append(SQL.Keywords.Qualifier);
			}
			EmitIdentifier(statement.TableName);
			Append(SQL.Keywords.BeginGroup);
			for (int index = 0; index < statement.Columns.Count; index++)
			{
				if (index > 0)
					EmitListSeparator();
				EmitOrderColumnDefinition(statement.Columns[index]);
			}
			Append(SQL.Keywords.EndGroup);
		}
	}
}
