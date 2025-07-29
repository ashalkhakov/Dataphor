/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/

using System;
using System.IO;
using System.Xml;
using System.Collections;

using Alphora.Dataphor;
using Alphora.Dataphor.DAE;
using Alphora.Dataphor.DAE.Compiling;
using Alphora.Dataphor.DAE.Server;
using Alphora.Dataphor.DAE.Streams;
using Alphora.Dataphor.DAE.Runtime;
using Alphora.Dataphor.DAE.Runtime.Data;
using Alphora.Dataphor.DAE.Runtime.Instructions;
using Schema = Alphora.Dataphor.DAE.Schema;

using Alphora.Dataphor.Frontend.Server.Device;	
using Alphora.Dataphor.Frontend.Server.Derivation;
using Alphora.Dataphor.Frontend.Server.Elaboration;
using Alphora.Dataphor.Frontend.Server.Structuring;
using Alphora.Dataphor.Windows;

namespace Alphora.Dataphor.Frontend.Server
{
	// operator Frontend.Create(const ALibraryName : Name, const AName : Name, const ADocumentType : String);
	public class CreateNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			device.CreateDocument(program, (string)arguments[0].AsString, (string)arguments[1].AsString, (string)arguments[2].AsString, true);
			return null;
		}
	}
	
	// operator Frontend.Delete(const ALibraryName : Name, const AName : Name);
	public class DeleteNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			device.DeleteDocument(program, (string)arguments[0].AsString, (string)arguments[1].AsString, true);
			return null;
		}
	}
	
	// operator Frontend.Rename(const AOldLibraryName : Name, const AOldName : Name, const ANewLibraryName : Name, const ANewName : Name);
	public class RenameNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			device.RenameDocument
			(
				program, 
				(string)arguments[0].AsString, 
				(string)arguments[1].AsString,
				(string)arguments[2].AsString,
				(string)arguments[3].AsString,
				true
			);
			return null;
		}
	}
	
	// operator Frontend.Exists(const AOldLibraryName : Name, const AOldName : Name, const ANewLibraryName : Name, const ANewName : Name);
	public class ExistsNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			return device.HasDocument(program, (string)arguments[0].AsString, (string)arguments[1].AsString);
		}
	}
	
	// operator Frontend.Load(const ALibraryName : Name, const AName : Name) : String;
	public class LoadNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			return 
				FrontendDevice.GetFrontendDevice(program).LoadDocument
				(
					program, 
					(string)arguments[0].AsString, 
					(string)arguments[1].AsString
				);
		}
	}

	// operator LoadAndProcess(const ALibraryName : Name, const AName : Name) : String
	public class LoadAndProcessNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			return 
				FrontendDevice.GetFrontendDevice(program).LoadAndProcessDocument
				(
					program, 
					(string)arguments[0].AsString, 
					(string)arguments[1].AsString
				);
		}
	}
	
	// create operator Merge(const AForm : String, const ADelta : String) : String
	public class MergeNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			return 
				FrontendDevice.GetFrontendDevice(program).Merge
				(
					(string)arguments[0].AsString, 
					(string)arguments[1].AsString
				);
		}
	}

	// operator Difference(const AForm : String, const ADelta : String) : String
	public class DifferenceNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			return 
				FrontendDevice.GetFrontendDevice(program).Difference
				(
					(string)arguments[0].AsString, 
					(string)arguments[1].AsString
				);
		}
	}

	// operator LoadCustomization(const ADilxDocument : String) : String
	public class LoadCustomizationNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			return 
				FrontendDevice.GetFrontendDevice(program).LoadCustomization
				(
					program, 
					(string)arguments[0].AsString
				);
		}
	}
	
	// operator Frontend.LoadBinary(const ALibraryName : Name, const AName : Name) : Binary;
	public class LoadBinaryNode : InstructionNode
	{
		public const int NativeSizeThreshold = 4096;

		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice frontendDevice = FrontendDevice.GetFrontendDevice(program);
			MemoryStream data = frontendDevice.LoadBinary(program, (string)arguments[0].AsString, (string)arguments[1].AsString);

			if (data.Length > NativeSizeThreshold)
				return new TaggedValue((object)frontendDevice.RegisterBinary(program, data));
			else
				return new TaggedValue((object)data.GetBuffer());
		}
	}

	// operator Frontend.Image(const ALibraryName : Name, const AName : Name) : Graphic;
	public class ImageNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice frontendDevice = FrontendDevice.GetFrontendDevice(program);
			MemoryStream data = frontendDevice.LoadBinary(program, (string)arguments[0].AsString, (string)arguments[1].AsString);

			if (data.Length > LoadBinaryNode.NativeSizeThreshold)
				return new TaggedValue((object)frontendDevice.RegisterBinary(program, data));
			else
				return new TaggedValue((object)data.GetBuffer());
		}
	}

	// operator Frontend.Save(const ALibraryName : Name, const AName : Name, const ADocument : Scalar);
	public class SaveNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			if (arguments[2].Tag == TaggedValue.TagKind.String)
				device.SaveDocument(program, (string)arguments[0].AsString, (string)arguments[1].AsString, (string)arguments[2].AsString);
			else
			{
				Stream stream = 
				(
					arguments[2].AsObject is byte[] 
						? new Scalar(program.ValueManager, program.DataTypes.SystemBinary, arguments[2])
						: new Scalar(program.ValueManager, program.DataTypes.SystemBinary, (StreamID)arguments[2].AsObject)
				).OpenStream();
				try
				{
					device.SaveBinary(program, (string)arguments[0].AsString, (string)arguments[1].AsString, stream);
				}
				finally
				{
					stream.Close();
				}
			}
			return null;
		}
	}

	// operator GetDocumentType(const ALibraryName : Name, const AName : Name) : String
	public class GetDocumentTypeNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			return device.GetDocumentType(program, (string)arguments[0].AsString, (string)arguments[1].AsString);
		}
	}
	
	// operator Frontend.Derive(const APageType : PageType, const AQuery : String, const AMasterKeyNames : String, const ADetailKeyNames : String, const AElaborate : Boolean) : String;
	public class DeriveNode : InstructionNode
	{
		public const string DefaultPageType = "Browse";
		public const bool DefaultElaborate = true;

		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			string query = (string)arguments[0].AsString;
			string pageType = DefaultPageType;
			string masterKeyNames = String.Empty;
			string detailKeyNames = String.Empty;
			bool elaborate = DefaultElaborate;
			if (arguments.Length >= 2)
			{
				if (Operator.Operands[1].DataType.Equals(program.DataTypes.SystemString))
				{
					pageType = (string)arguments[1].AsString;
					if (arguments.Length == 3)
						elaborate = (bool)arguments[2].AsBool;
					else if (arguments.Length >= 4)
					{
						masterKeyNames = (string)arguments[2].AsString;
						detailKeyNames = (string)arguments[3].AsString;
						if (arguments.Length == 5)
							elaborate = (bool)arguments[4].AsBool;
					}
				}
				else
					elaborate = (bool)arguments[1].AsBool;
			}
			FrontendServer server = FrontendServer.GetFrontendServer(program.ServerProcess.ServerSession.Server);
			FrontendSession session = server.GetFrontendSession(program.ServerProcess.ServerSession);
			DerivationSeed seed = new DerivationSeed(pageType, query, elaborate, masterKeyNames, detailKeyNames);

			XmlDocument document;
			if (session.UseDerivationCache)
			{
				lock (session.DerivationCache)
				{
					session.EnsureDerivationCacheConsistent();
					DerivationCacheItem item;
					if (!session.DerivationCache.TryGetValue(seed, out item))
					{
						document = BuildInterface(program, seed);
						session.DerivationCache.Add(seed, new DerivationCacheItem(document));
					}
					else
						document = item.Document;
				}
			}
			else
				document = BuildInterface(program, seed);
				
			return document.OuterXml;
		}	

		protected XmlDocument BuildInterface(Program program, DerivationSeed seed)
		{
			return new InterfaceBuilder(program, seed).Build();
		}
	}
	
	// operator ExecuteScript(const ADocumentName : Name);
	// operator ExecuteScript(const ALibraryName : Name, const ADocumentName : Name);
	public class ExecuteScriptNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			string libraryName;
			string documentName;
			if (arguments.Length == 2)
			{
				libraryName = (string)arguments[0].AsString;
				documentName = (string)arguments[1].AsString;
			}
			else
			{
				libraryName = program.Plan.CurrentLibrary.Name;
				documentName = (string)arguments[0].AsString;
			}
			
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			
			string documentType = device.GetDocumentType(program, libraryName, documentName);

			QueryLanguage saveLanguage = program.ServerProcess.ProcessInfo.Language;

			if (documentType == "sql")
				program.ServerProcess.ProcessInfo.Language = QueryLanguage.RealSQL;

			try
			{
				SystemExecuteNode.ExecuteScript
				(
					program.ServerProcess,
					program, 
					this,
					device.LoadDocument
					(
						program, 
						libraryName,
						documentName
					),
					new DAE.Debug.DebugLocator("doc:" + libraryName + ":" + documentName, 1, 1)
				);
			}
			finally
			{
				if (documentType == "sql")
					program.ServerProcess.ProcessInfo.Language = saveLanguage;
			}

			return null;
		}
	}

	// operator Refresh(const ALibraryName : Name);
	public class RefreshNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice.GetFrontendDevice(program).RefreshDocuments(program, (string)arguments[0].AsString);
			return null;
		}
	}

	// operator Copy(const ASourceLibrary : Name, const ASourceDocument : Name, const ATargetLibrary : Name, const ATargetDocument : Name);
	public class CopyNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			device.CopyDocument
			(
				program,
				(string)arguments[0].AsString,
				(string)arguments[1].AsString,
				(string)arguments[2].AsString,
				(string)arguments[3].AsString
			);
			return null;
		}
	}

	// operator Move(const ASourceLibrary : Name, const ASourceDocument : Name, const ATargetLibrary : Name, const ATargetDocument : Name);
	public class MoveNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendDevice device = FrontendDevice.GetFrontendDevice(program);
			device.MoveDocument
			(
				program,
				(string)arguments[0].AsString,
				(string)arguments[1].AsString,
				(string)arguments[2].AsString,
				(string)arguments[3].AsString
			);
			return null;
		}
	}

	// operator ClearDerivationCache();
	public class ClearDerivationCacheNode : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			FrontendServer.GetFrontendServer(program.ServerProcess.ServerSession.Server).GetFrontendSession(program.ServerProcess.ServerSession).ClearDerivationCache();
			return null;
		}
	}

	// operator GetCRC32(AValue : generic) : Integer
	public class GetCRC32Node : InstructionNode
	{
		public override TaggedValue InternalExecute(Program program, Span<TaggedValue> arguments)
		{
			IDataValue tempValue = arguments[0].Tag == TaggedValue.TagKind.Object ? arguments[0].AsObject as IDataValue : null;
			if (tempValue == null)
				tempValue = DataValue.FromNative(program.ValueManager, arguments[0]);

			if (tempValue.IsPhysicalStreaming)
			{
				using (Stream stream = tempValue.OpenStream())
				{
					return (int)CRC32Utility.GetCRC32(stream);
				}
			}
			else
			{
				byte[] physical = new byte[tempValue.GetPhysicalSize(true)];
				tempValue.WriteToPhysical(physical, 0, true);
				return (int)CRC32Utility.GetCRC32(physical);
			}
		}
	}
	
	// operator GetLibraryFiles(const AEnvironment : String, const ALibraries : table { Library_Name : Name }) : table { Name : String, TimeStamp : DateTime, IsDotNetAssembly : Boolean, ShouldRegister : Boolean };
	public class GetLibraryFilesNode : TableNode
	{
		public override void DetermineDataType(Plan plan)
		{
			DetermineModifiers(plan);
			_dataType = new Schema.TableType();
			_tableVar = new Schema.ResultTableVar(this);
			_tableVar.Owner = plan.User;
			
			DataType.Columns.Add(new Schema.Column("Library_Name", plan.DataTypes.SystemString));
			DataType.Columns.Add(new Schema.Column("Name", plan.DataTypes.SystemString));
			DataType.Columns.Add(new Schema.Column("TimeStamp", plan.DataTypes.SystemDateTime));
			DataType.Columns.Add(new Schema.Column("IsDotNetAssembly", plan.DataTypes.SystemBoolean));
			DataType.Columns.Add(new Schema.Column("ShouldRegister", plan.DataTypes.SystemBoolean));
			foreach (Schema.Column column in DataType.Columns)
				TableVar.Columns.Add(new Schema.TableVarColumn(column));
				
			TableVar.Keys.Add(new Schema.Key(new Schema.TableVarColumn[]{TableVar.Columns["Name"]}));

			TableVar.DetermineRemotable(plan.CatalogDeviceSession);
			Order = Compiler.FindClusteringOrder(plan, TableVar);
			
			// Ensure the order exists in the orders list
			if (!TableVar.Orders.Contains(Order))
				TableVar.Orders.Add(Order);
		}
		
		private void PopulateRequiredFiles(Program program, string environment, Schema.Library library, Table table, Row row)
		{
			foreach (Schema.FileReference file in library.Files)
			{
				if (file.Environments.Contains(environment))
				{
					string fullFileName = ((DAE.Server.Server)program.ServerProcess.ServerSession.Server).GetFullFileName(library, file.FileName);
					row["Library_Name"] = library.Name;
					row["Name"] = file.FileName;
					row["TimeStamp"] = File.GetLastWriteTimeUtc(fullFileName);
					row["IsDotNetAssembly"] = FileUtility.IsAssembly(fullFileName);
					row["ShouldRegister"] = file.IsAssembly;
					if (!table.FindKey(row))
						table.Insert(row);
				}
			}
			
			foreach (Schema.LibraryReference localLibrary in library.Libraries)
				PopulateRequiredFiles(program, environment, program.Catalog.Libraries[localLibrary.Name], table, row);
		}
		
		public override TaggedValue InternalExecute(Program program)
		{
			string environment = (string)Nodes[0].Execute(program).AsString;
			using (ITable libraries = (ITable)Nodes[1].Execute(program).AsObject)
			{
				LocalTable result = new LocalTable(this, program);
				try
				{
					result.Open();

					// Populate the result
					using (Row row = new Row(program.ValueManager, result.DataType.RowType))
					{
						row.ValuesOwned = false;
						
						using (Row libraryRow = new Row(program.ValueManager, libraries.DataType.RowType))
						{
							while (libraries.Next())
							{
								libraries.Select(libraryRow);
								PopulateRequiredFiles(program, environment, program.Catalog.Libraries[(string)libraryRow["Library_Name"].AsString], result, row);
							}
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
		}
	}
}
