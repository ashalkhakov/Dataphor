/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
namespace Alphora.Dataphor.DAE.Language
{
	using System;
	using System.Text;
	
	public abstract class TextEmitter
	{
		private StringBuilder _text;
		private int _indent;
		
		protected void IncreaseIndent()
		{
			_indent++;
		}
		
		protected void DecreaseIndent()
		{
			if (_indent > 0)
				_indent--;
		}
		
		protected void NewLine()
		{
			_text.Append('\r');
			_text.Append('\n');
		}
		
		protected void Indent()
		{
			for (int index = 0; index < _indent; index++)
				_text.Append('\t');
		}

		protected void AppendFormat(string format, string[] arguments)
		{
			_text.AppendFormat(format, arguments);
		}

		protected void Space()
		{
			_text.Append(' ');
		}
		
		protected void Append(string stringValue)
		{
			_text.Append(stringValue);
		}

		protected void Append(int integerValue)
		{
			_text.Append(integerValue);
		}

		protected void Append(decimal decimalValue)
		{
			_text.Append(decimalValue);
		}

		protected abstract void InternalEmit(Statement statement);
		
		public string Emit(Statement statement)
		{
			_text = new StringBuilder();
			_indent = 0;
			InternalEmit(statement);
			return _text.ToString();
		}
	}
	
	public class BasicTextEmitter : TextEmitter
	{
		protected virtual void EmitExpression(Expression expression)
		{
			if (expression is UnaryExpression)
				EmitUnaryExpression((UnaryExpression)expression);
			else if (expression is BinaryExpression)
				EmitBinaryExpression((BinaryExpression)expression);
			else if (expression is CallExpression)
				EmitCallExpression((CallExpression)expression);
			else if (expression is ValueExpression)
				EmitValueExpression((ValueExpression)expression);
			else if (expression is IdentifierExpression)
				EmitIdentifierExpression((IdentifierExpression)expression);
			else if (expression is CaseExpression)
				EmitCaseExpression((CaseExpression)expression);
			else if (expression is BetweenExpression)
				EmitBetweenExpression((BetweenExpression)expression);
			else if (expression is QualifierExpression)
				EmitQualifierExpression((QualifierExpression)expression);
			else
				throw new LanguageException(LanguageException.Codes.UnknownExpressionClass, expression == null ? "null" : expression.GetType().Name);
		}

		public static string InstructionNameToKeyword(string instruction)
		{
			switch (instruction)
			{
				case "iNot": return "not";
				case "iNegate": return "-";
				case "iBitwiseNot": return "~";
				case "iExists": return "exists";
				case "iAddition": return "+";
				case "iSubtraction": return "-";
				case "iMultiplication": return "*";
				case "iDivision": return "/";
				case "iDiv": return "div";
				case "iMod": return "mod";
				case "iPower": return "**";
				case "iEqual": return "=";
				case "iNotEqual": return "<>";
				case "iLess": return "<";
				case "iInclusiveLess": return "<=";
				case "iGreater": return ">";
				case "iInclusiveGreater": return ">=";
				case "iCompare": return "?=";
				case "iAnd": return "and";
				case "iOr": return "or";
				case "iXor": return "xor";
				case "iIn": return "in";
				case "iLike": return "like";
				case "iMatches": return "matches";
				case "iBitwiseAnd": return "&";
				case "iBitwiseOr": return "|";
				case "iBitwiseXor": return "^";
				case "iShiftLeft": return "<<";
				case "iShiftRight": return ">>";
				default: throw new LanguageException(LanguageException.Codes.UnknownInstruction, instruction);
			}
		}
		
		protected virtual string GetInstructionKeyword(string instruction)
		{
			return InstructionNameToKeyword(instruction);
		}

		protected virtual void EmitUnaryExpression(UnaryExpression expression)
		{
			Append(GetInstructionKeyword(Schema.Object.Unqualify(expression.Instruction)));
			Append("(");
			EmitExpression(expression.Expression);
			Append(")");
		}
		
		protected virtual void EmitBinaryExpression(BinaryExpression expression)
		{
			Append("(");
			EmitExpression(expression.LeftExpression);
			Append(" ");
			Append(GetInstructionKeyword(Schema.Object.Unqualify(expression.Instruction)));
			Append(" ");
			EmitExpression(expression.RightExpression);
			Append(")");
		}
		
		protected virtual void EmitCallExpression(CallExpression expression)
		{
			Append(expression.Identifier);
			Append("(");
			for (int index = 0; index < expression.Expressions.Count; index++)
			{
				if (index > 0)
				{
					Append(", ");
				}
				EmitExpression(expression.Expressions[index]);
			}
			Append(")");
		}
		
		protected virtual void EmitBetweenExpression(BetweenExpression expression)
		{
			Append("(");
			EmitExpression(expression.Expression);
			Append(" between ");
			EmitExpression(expression.LowerExpression);
			Append(" and ");
			EmitExpression(expression.UpperExpression);
			Append(")");
		}

		protected virtual void EmitQualifierExpression(QualifierExpression expression)
		{
			EmitExpression(expression.LeftExpression);
			Append(".");
			EmitExpression(expression.RightExpression);
		}
		
		protected virtual void EmitValueExpression(ValueExpression expression)
		{
			switch (expression.Token)
			{
				case TokenType.Nil : Append(SQL.Keywords.Null); break;
				case TokenType.String : Append("'" + ((string)expression.Value.AsString).Replace("'", "''") + "'"); break;
				case TokenType.Decimal: Append(String.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}d", expression.Value)); break;
				case TokenType.Money : Append(String.Format(System.Globalization.CultureInfo.InvariantCulture, "${0}", expression.Value)); break;
				case TokenType.Boolean : Append(((bool)expression.Value.AsBool ? "true" : "false")); break;
				case TokenType.Hex: ((long)expression.Value.AsInt64).ToString("X"); break;
				default : Append(String.Format(System.Globalization.CultureInfo.InvariantCulture, "{0}", expression.Value)); break;
			}
		}
		
		protected virtual void EmitIdentifierExpression(IdentifierExpression expression)
		{
			Append(expression.Identifier);
		}
		
		protected virtual void EmitCaseExpression(CaseExpression expression)
		{
			Append("case");

			if (expression.Expression != null)
			{
				Append(" ");
				EmitExpression(expression.Expression);
			}
			
			for (int index = 0; index < expression.CaseItems.Count; index++)
			{
				Append(" when ");
				EmitExpression(expression.CaseItems[index].WhenExpression);
				Append(" then ");
				EmitExpression(expression.CaseItems[index].ThenExpression);
			}
			
			if (expression.ElseExpression != null)
			{
				Append(" else ");
				EmitExpression(((CaseElseExpression)expression.ElseExpression).Expression);
			}

			Append(" end");
		}
		
		protected virtual void EmitStatement(Statement statement)
		{
			throw new LanguageException(LanguageException.Codes.UnknownStatementClass, statement.GetType().Name);
		}
		
		protected override void InternalEmit(Statement statement)
		{
			if (statement is Expression)
				EmitExpression((Expression)statement);
			else if (statement is EmptyStatement)
			{
				// do nothing;
			}
			else
				EmitStatement(statement);
		}
		
		protected virtual void EmitListSeparator()
		{
			Append(", ");
		}
		
		protected virtual void EmitStatementTerminator()
		{
			Append(";");
		}
	}
}

