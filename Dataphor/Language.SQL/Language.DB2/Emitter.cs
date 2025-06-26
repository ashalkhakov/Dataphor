/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
namespace Alphora.Dataphor.DAE.Language.DB2
{
	using System;
	using System.Text;
	
	using Alphora.Dataphor.DAE.Language;
	using Alphora.Dataphor.DAE.Language.SQL;
	using DB2 = Alphora.Dataphor.DAE.Language.DB2;
	
	public class DB2TextEmitter : SQLTextEmitter
	{		
		public const string UDB = "UDB";
		public const string ISeries = "iSeries";
		
		// Product
		private string _product;
		public string Product
		{
			get { return _product; }
			set { _product = value; }
		}
		
		protected override string GetTableOperatorKeyword(TableOperator tableOperator)
		{
			switch (tableOperator)
			{
				case TableOperator.Union: return SQL.Keywords.Union;
				case TableOperator.Intersect: return SQL.Keywords.Intersect;
				case TableOperator.Difference: return SQL.Keywords.Except;
				default: throw new LanguageException(LanguageException.Codes.UnknownInstruction, tableOperator.ToString());
			}
		}
		
		protected override void EmitColumnDefinition(ColumnDefinition column)
		{
			EmitIdentifier(column.ColumnName);
			Space();
			Append(column.DomainName);
			if (!column.IsNullable)
			{
				Space();
				Append(SQL.Keywords.Not);
				Space();
				Append(SQL.Keywords.Null);
			}
		}

		protected override void EmitTableSpecifier(TableSpecifier tableSpecifier)
		{
			if (tableSpecifier.TableExpression is TableExpression)
				EmitTableExpression((TableExpression)tableSpecifier.TableExpression);
			else
			{
				if (_product == UDB)
				{
					Append(SQL.Keywords.Table);
					Space();
				}
				EmitSubQueryExpression(tableSpecifier.TableExpression);
			}	
			if (tableSpecifier.TableAlias != String.Empty)
			{
				Space();
				Append(SQL.Keywords.As);
				Space();
				EmitIdentifier(tableSpecifier.TableAlias);
			}
		}
			
		protected override void EmitCreateIndexStatement(CreateIndexStatement statement)
		{   
			Indent();
			Append(SQL.Keywords.Create);
			Space();
			if (statement.IsUnique)
			{
				Append(SQL.Keywords.Unique);
				Space();
			}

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
			if ((_product == UDB) && statement.IsClustered)
			{
				Append(DB2.Keywords.Cluster);
				Space();
			}
		}
		
		protected override void EmitBinaryExpression(BinaryExpression expression)
		{
			if (expression.Instruction == "iMod")
			{
				Append("Mod(");
				EmitExpression(expression.LeftExpression);
				Append(", ");
				EmitExpression(expression.RightExpression);
				Append(")");
			}
			else
				base.EmitBinaryExpression (expression);
		}
		
		protected override void EmitJoinClause(JoinClause clause)
		{			
			if (clause.JoinType == JoinType.Cross)
			{
				NewLine();
				Indent();
				Append(Alphora.Dataphor.DAE.Language.SQL.Keywords.Inner);
				Space();
				Append(Alphora.Dataphor.DAE.Language.SQL.Keywords.Join);
				Space();
				EmitTableSpecifier(clause.FromClause.TableSpecifier);
				Space();
				Append(Alphora.Dataphor.DAE.Language.SQL.Keywords.On);
				Append(" 1 = 1");
			}
			else
			{
				base.EmitJoinClause(clause);
			}
		}
	}
}
