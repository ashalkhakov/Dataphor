/*
	Dataphor
	© Copyright 2000-2010 Alphora
	This file is licensed under a modified BSD-license which can be found here: http://dataphor.org/dataphor_license.txt
*/

using System;
using System.Data;
using System.Data.Common;

namespace Alphora.Dataphor.DAE.Server.Tests.Utilities
{
    using Alphora.Dataphor.DAE.Language.D4;
    using Alphora.Dataphor.DAE.Server;
    using Cysharp.Text;
    using Npgsql;

    class PGSQLServerConfigurationManager : ServerConfigurationManager
    {
        public override ServerConfiguration GetTestConfiguration(string AInstanceName)
        {
            var LResult = base.GetTestConfiguration(AInstanceName);

            LResult.CatalogStoreClassName = "Alphora.Dataphor.DAE.Store.PGSQL.PGSQLStore,Alphora.Dataphor.DAE.PGSQL";
            LResult.CatalogStoreConnectionString = "Server=192.168.50.15;Database=dataphor_dev;UserId=dataphor_dev;Password=S0rtd3cl+;";

            return LResult;
        }

        public override void ResetInstance()
        {
            base.ResetInstance();

            // Delete the DAECatalog database if this is an PGSQL store regression test
            ResetPGSQLCatalog();
        }

        public static void ResetDatabase(string ADatabaseName)
        {
            using (NpgsqlConnection LConnection = new NpgsqlConnection("Server=192.168.50.15;Initial Catalog=postgres;UserId=dataphor_dev;Password=S0rtd3cl+;"))
            {
                LConnection.Open();
                using (NpgsqlCommand LCommand = LConnection.CreateCommand())
                {
                    LCommand.CommandType = CommandType.Text;
                    LCommand.CommandText = $"DROP DATABASE IF EXISTS {ADatabaseName} WITH (FORCE)";
                    LCommand.ExecuteNonQuery();
                }
            }
        }

        private void ResetPGSQLCatalog()
        {
            DbConnectionStringBuilder LBuilder = new DbConnectionStringBuilder();
            LBuilder.ConnectionString = TestConfiguration.CatalogStoreConnectionString;

            string LDatabaseName = null;
            if (LBuilder.ContainsKey("Initial Catalog"))
            {
                LDatabaseName = (string)LBuilder["Initial Catalog"];
                LBuilder["Initial Catalog"] = "postgres";
            }
            else if (LBuilder.ContainsKey("Database"))
            {
                LDatabaseName = (string)LBuilder["Database"];
                LBuilder["Database"] = "postgres";
            }

            if (!String.IsNullOrEmpty(LDatabaseName))
            {
                if (!Parser.IsValidIdentifier(LDatabaseName))
                    throw new ArgumentException("Database name specified in store connection string is not a valid identifier.");

                using (NpgsqlConnection LConnection = new NpgsqlConnection(LBuilder.ConnectionString))
                {
                    LConnection.Open();
                    using (NpgsqlCommand LCommand = LConnection.CreateCommand())
                    {
                        LCommand.CommandType = CommandType.Text;
                        LCommand.CommandText = $"DROP DATABASE IF EXISTS {LDatabaseName} WITH (FORCE)";
                        LCommand.ExecuteNonQuery();
                    }
                }
            }
        }
    }
}
