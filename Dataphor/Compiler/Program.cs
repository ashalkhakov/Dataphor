using System;
using System.IO;
using System.Runtime.InteropServices;
using Alphora.Dataphor.DAE;
using Alphora.Dataphor.DAE.Runtime;
using Alphora.Dataphor.DAE.Runtime.Data;
using Alphora.Dataphor.DAE.Schema;
using Alphora.Dataphor.DAE.Server;

namespace Compiler
{
    public static class MyProgram
    {
		public static void Main(string[] args)
		{
			var engine = new Server();
			engine.Name = Alphora.Dataphor.DAE.Schema.Object.NameFromGuid(Guid.NewGuid()).ToString();
			engine.LoggingEnabled = true;
			engine.CatalogStoreClassName = "Alphora.Dataphor.DAE.Store.SQLite.SQLiteStore,Alphora.Dataphor.DAE.SQLite";
			engine.CatalogStoreConnectionString = @"Data Source=%CatalogPath%\DAECatalog";

			var librariesReturnPath =
				Environment.OSVersion.Platform == PlatformID.Win32NT
				? @"\..\..\..\..\Libraries"
				: @"/../../../../../Libraries";

			var libraries = Path.GetFullPath(System.Environment.CurrentDirectory + librariesReturnPath);
			engine.LibraryDirectory =
				string.Join(";",
					Environment.OSVersion.Platform == PlatformID.Unix
					? "/Users/User/source/projects/Dataphor/Dataphor/bin"
					: @"C:\Users\User\source\projects\Dataphor\Dataphor\bin",
					Path.GetFullPath(System.Environment.CurrentDirectory),
					libraries);
			engine.Start();

			var catalog = engine.Catalog;

			var sessionInfo = new Alphora.Dataphor.DAE.SessionInfo()
			{
				DefaultLibraryName = "System",
				UsePlanCache = false
			};
			var session = engine.Connect(sessionInfo);

			var processInfo = new Alphora.Dataphor.DAE.ProcessInfo()
			{

			};
			var process = session.StartProcess(processInfo);

			process.BeginTransaction(Alphora.Dataphor.DAE.IsolationLevel.Browse);

			var nativeResult = Calculate(process, "select 1 + 2");

			Console.WriteLine("Hello {0}", nativeResult);

			var scriptPgsql = File.ReadAllText(@"LibrarySetup.d4");

			Execute(process, scriptPgsql);

			var script = @$"
AttachLibrary(""SimpleDevice"", ""C:\Users\User\source\projects\Dataphor\Libraries\SimpleDevice\"");
RegisterLibrary(""SimpleDevice"");

create device SampleDevice class ""SimpleDevice.SimpleDevice"";

EnsureGenerators(); // Ensure Autoincrement Generators
";
			var script2 = 
@"
//* Row Types
var LRow : row { ID : Integer };
LRow := row { 1 ID };
select LRow;

//* Table Types
var LTable : table { ID : Integer };
LTable := table { row { 1 ID }, row { 2 ID } };
select LTable;

//* Initializer
var LVariable := table { row { 1 ID, ""Joe"" Name }, row { 2, ""Carlos"" } };
select LVariable;

//*
// Operators
////////////

create operator GetRow(ID : Integer) : row { ID : Integer }
begin
	result := row { ID ID };
end;

select GetRow(1);

create operator TakesGetRow(ARow : typeof(GetRow(1))) : row { ID : Integer }
begin
	result := ARow;
end;

select TakesGetRow(GetRow(1));

// Unary Table & Row
// Retrieve
select Devices;

// Project
select Devices over { ID, Name };
select row { 1 ID, ""Joe"" Name } over { Name };

// Remove
select Devices remove { Library_Name };

// Extend
select Devices add { Library_Name + ""."" + Name NewColumn } over { NewColumn };

// Rename
select Devices rename { Library_Name DumbColumn };

// Specify
select Devices { ID, Name, Library_Name + ""."" + Name NewColumn };

// Restrict
select Devices where ID = 1 where not(IsGenerated);
select Devices where ID = 1 and not(IsGenerated);

// Quota
select Devices return 1 by { Library_Name };

// Group
select Count(Devices);
select Sum(X from (Libraries add { case when DefaultDeviceName.IsNotNil() then 1 else 0 end X }));
select Devices group by { Library_Name } add { Count() Count } where Count > 1;

// Binary Table & Row
// Union
select Devices where Library_Name = 'Frontend' union (Devices where Library_Name = 'System')

select Devices where Library_Name in (Devices { Name })

// Difference
var x := Devices minus (Devices where Library_Name = 'System');
select x;

// Join
select Objects join Devices;
select (Libraries rename L) join (Devices rename D) by L.Name = D.Library_Name

select (Libraries rename L) left join (Devices rename D) by L.Name = D.Library_Name include rowexists 

select Libraries { Name Library_Name, DefaultDeviceName Device_Name }
	left join (Devices { Name Device_Name })
	include rowexists;

	
select Libraries where Name = 'Sample.Common'
select Devices where Name = 'SampleDevice';

select Devices rename { Library_Name Dumb_Library_Name }


// Having
select Libraries { Name Library_Name, DefaultDeviceName Device_Name } having (Devices { Name Device_Name });

// Without
select Libraries { Name Library_Name, DefaultDeviceName Device_Name } without (Devices { Name Device_Name });
";

			Execute(process, script);
			Calculate(process, "select Libraries");

			engine.Stop();
		}

		private static object Calculate(IServerProcess process, string expression)
		{
			var parms = new Alphora.Dataphor.DAE.Runtime.DataParams();
			var plan = process.PrepareExpression(expression, parms);
			var result = plan.Evaluate(parms);
			if (result is CursorValue cursor)
			{
				

				return null;
			}
			else
			{
				var nativeResult = result.AsNative;
				return nativeResult;
			}
		}

		private static void Execute(IServerProcess process, string command)
		{
			var parms = new Alphora.Dataphor.DAE.Runtime.DataParams();
			var plan = process.PrepareScript(command);
			plan.Execute(parms);
		}
	}
}
