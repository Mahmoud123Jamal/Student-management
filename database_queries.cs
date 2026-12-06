using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;

namespace WindowsFormsApplication1
{
  
   public class db_param
    {
        public string Name;
        public object Value;

        public db_param(string name, object value)
        {
            Name = name;
            Value = value ?? DBNull.Value;
        }
    }

   
    public static class database_queries
    {
        public static db_param Parameter(string name, object value)
        {
            return new db_param(name, value);
        }

        
        public static int ExecuteNonQuery(string sql, params db_param[] parameters)
        {
            using (DbConnection connection = database_connection.GetConnection())
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }

        
        public static object ExecuteScalar(string sql, params db_param[] parameters)
        {
            using (DbConnection connection = database_connection.GetConnection())
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                AddParameters(command, parameters);
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        
        public static DataTable ExecuteTable(string sql, params db_param[] parameters)
        {
            using (DbConnection connection = database_connection.GetConnection())
            using (DbCommand command = connection.CreateCommand())
            {
                command.CommandText = sql;
                AddParameters(command, parameters);
                connection.Open();

                DataTable table = new DataTable();
                using (DbDataReader reader = command.ExecuteReader())
                {
                    table.Load(reader);
                }

                return table;
            }
        }

       
        public static int InsertRegistrations(int studentId, int academicYear, int termNumber, List<int> subjectIds)
        {
            int inserted = 0;

            using (DbConnection connection = database_connection.GetConnection())
            {
                connection.Open();

                using (DbTransaction transaction = connection.BeginTransaction())
                {
                    foreach (int subjectId in subjectIds)
                    {
                        using (DbCommand command = connection.CreateCommand())
                        {
                            command.Transaction = transaction;
                            command.CommandText =
                                "INSERT INTO dbo.Registrations (StudentId, SubjectId, AcademicYear, TermNumber) " +
                                "VALUES (@StudentId, @SubjectId, @AcademicYear, @TermNumber)";

                            AddParameter(command, "@StudentId", studentId);
                            AddParameter(command, "@SubjectId", subjectId);
                            AddParameter(command, "@AcademicYear", academicYear);
                            AddParameter(command, "@TermNumber", termNumber);

                            inserted += command.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                }
            }

            return inserted;
        }

        private static void AddParameters(DbCommand command, db_param[] parameters)
        {
            if (parameters == null)
            {
                return;
            }

            foreach (db_param parameter in parameters)
            {
                AddParameter(command, parameter.Name, parameter.Value);
            }
        }

        private static void AddParameter(DbCommand command, string name, object value)
        {
            DbParameter parameter = command.CreateParameter();
            parameter.ParameterName = name;
            parameter.Value = value ?? DBNull.Value;
            command.Parameters.Add(parameter);
        }
    }
}
