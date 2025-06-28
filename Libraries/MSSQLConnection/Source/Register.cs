/*
	Dataphor
	© Copyright 2000-2008 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/
using Alphora.Dataphor.DAE.Connection.MSSQL;

namespace Alphora.Dataphor.DAE.Connection.MSSQL
{
	using System;
	using System.Reflection;
	
	using Alphora.Dataphor;
	using Alphora.Dataphor.BOP;

	class DAERegister
	{
        protected const string D4ClassDefinitionNameSpace = "MSSQLConnection";

		public static SettingsList GetClasses()
		{
			SettingsList classes = new SettingsList();

            classes.Add(new SettingsItem(String.Concat(D4ClassDefinitionNameSpace, ".", "MSSQLConnection"), typeof(MSSQLConnection).AssemblyQualifiedName));
			classes.Add(new SettingsItem(String.Concat(D4ClassDefinitionNameSpace, ".", "MSSQLCommand"), typeof(MSSQLCommand).AssemblyQualifiedName));
			classes.Add(new SettingsItem(String.Concat(D4ClassDefinitionNameSpace, ".", "MSSQLServerCursor"), typeof(MSSQLServerCursor).AssemblyQualifiedName));
			
			return classes;
		}
	}
}