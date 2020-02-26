using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading.Tasks;
using ServiceStack.DataAnnotations;
using ServiceStack.OrmLite;

namespace GSurfReader
{
    public static class MsSqlDbConnectionExtensions
    {

        /// <summary>
        /// Try to get an SqlConnection from an IDbConnection by safely handling the case where it might
        /// be an OrmliteConnection (if we using the microrm rather than raw sql)
        /// </summary>
        /// <param name="dbConn"></param>
        /// <returns></returns>
        public static SqlConnection AsSqlConnection(this IDbConnection dbConn)
        {
            return (SqlConnection)((dbConn as OrmLiteConnection)?.ToDbConnection() ?? dbConn);
        }


        /// <summary>
        /// Try to get an SqlTransaction from an IDbTransaction by safely handling the case where it might
        /// be an OrmliteTransaction (if we using the microrm rather than raw sql)
        /// </summary>
        private static SqlTransaction AsSqlTransaction(this IDbTransaction trans)
        {
            return (SqlTransaction)((trans as OrmLiteTransaction)?.ToDbTransaction() ?? trans);
        }


        /// <summary>
        /// https://forums.servicestack.net/t/how-to-insert-multiple-records-with-1-insert/6494/2
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="openconn"></param>
        /// <param name="copyOptions"></param>
        /// <param name="openTransaction"></param>
        /// <param name="list"></param>
        /// <param name="bulkCopyTimeoutInSeconds"></param>
        /// <returns></returns>
        public static void BulkInsertMsSql<T>(
            this IDbConnection openconn,
            IEnumerable<T> list,
            IDbTransaction openTransaction = null,
            SqlBulkCopyOptions copyOptions = SqlBulkCopyOptions.Default,
            int bulkCopyTimeoutInSeconds = 600
        )
        {
            using (SqlBulkCopy copy = new SqlBulkCopy(openconn.AsSqlConnection(), copyOptions, openTransaction.AsSqlTransaction()))
            {
                copy.BulkCopyTimeout = bulkCopyTimeoutInSeconds;
                var tableName = openconn.GetTableName<T>();
                copy.DestinationTableName = tableName;
                DataTable autoTable = list.ToList().ToDataTable();
                autoTable.TableName = tableName;
                copy.WriteToServer(autoTable);
            }
        }


        /// <summary>
        /// https://forums.servicestack.net/t/how-to-insert-multiple-records-with-1-insert/6494/2
        /// </summary>
        /// <typeparam name="TTable"></typeparam>
        /// <param name="openconn"></param>
        /// <param name="list"></param>
        /// <param name="copyOptions"></param>
        /// <param name="bulkCopyTimeoutInSeconds"></param>
        /// <param name="openTransaction"></param>
        /// <returns></returns>
        public static async Task BulkInsertAsyncMsSql<TTable>(
            this IDbConnection openconn,
            IEnumerable<TTable> list,
            IDbTransaction openTransaction = null,
            SqlBulkCopyOptions copyOptions = SqlBulkCopyOptions.Default,
            int bulkCopyTimeoutInSeconds = 600
        )
        {
            using (SqlBulkCopy copy = new SqlBulkCopy(
                openconn.AsSqlConnection(),
                SqlBulkCopyOptions.Default,
                openTransaction.AsSqlTransaction())
            )
            {
                copy.BulkCopyTimeout = bulkCopyTimeoutInSeconds;
                var tableName = openconn.GetTableName<TTable>();
                copy.DestinationTableName = tableName;
                DataTable autoTable = list.ToList().ToDataTable();
                autoTable.TableName = tableName;
                await copy.WriteToServerAsync(autoTable);
            }
        }


        /// <summary>
        /// https://forums.servicestack.net/t/how-to-insert-multiple-records-with-1-insert/6494/2
        /// </summary>
        /// <typeparam name="TTable"></typeparam>
        /// <param name="data"></param>
        /// <returns></returns>
        public static DataTable ToDataTable<TTable>(this IEnumerable<TTable> data)
        {
            var insertableColumnsIndices = new HashSet<int>();

            PropertyDescriptorCollection props = TypeDescriptor.GetProperties(typeof(TTable));
            DataTable table = new DataTable();
            for (int i = 0; i < props.Count; i++)
            {
                PropertyDescriptor prop = props[i];
                var isPropertyBulkInsertable = IsPropertyBulkInsertable(prop);

                if (isPropertyBulkInsertable)
                {
                    insertableColumnsIndices.Add(i);

                    if (prop.PropertyType.Name == "Nullable`1")
                    {
                        table.Columns.Add(prop.Name, prop.PropertyType.GenericTypeArguments.First()).AllowDBNull = true;
                    }
                    else
                    {
                        table.Columns.Add(prop.Name, prop.PropertyType);
                    }
                }
            }

            object[] values = new object[insertableColumnsIndices.Count];
            var indexableArray = insertableColumnsIndices.ToArray();
            foreach (TTable item in data)
            {
                for (int i = 0; i < indexableArray.Length; i++)
                {
                    values[i] = props[indexableArray[i]].GetValue(item);
                }
                table.Rows.Add(values);
            }

            return table;
        }


        /// <summary>
        /// We need to explicitly skip the Ormlite-specific Ignore and Reference attributes so that BulkInsert
        /// does not try to insert those as columns
        /// </summary>
        /// <param name="prop"></param>
        /// <returns></returns>
        private static bool IsPropertyBulkInsertable(PropertyDescriptor prop)
        {
            if (prop.Attributes.OfType<IgnoreAttribute>().Any()) return false;
            if (prop.Attributes.OfType<ReferenceAttribute>().Any()) return false;
            return true;
        }

    }
}