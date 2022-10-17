using System;
using System.Linq;
using BaseReader.Context;

namespace BaseReader.Services
{
    public class ImporterService : BaseService
    {
        public Context.Importer GetImporter(string assembly)
        {
            var importer = Db.Importer.Include("Acquirer").Include("VanAcquirer").FirstOrDefault(i => i.Assembly == assembly);

            return importer;
        }

        public void WriteHistory(int importerId, int fileCount, DateTime started, DateTime endAt, int totalBytes)
        {
            var importHistory = new ImportersRunHistory()
            {
                EventDate = DateTime.UtcNow,
                Elapsed = Convert.ToInt32((endAt - started).TotalSeconds),
                EndAt = endAt,
                FileCount = fileCount,
                Started = started,
                TotalBytes = totalBytes,
                ImporterId = importerId,
            };

            Db.ImportersRunHistory.Add(importHistory);
            Db.SaveChanges();
        }

        public void WriteRunDate(int importerId, DateTime date)
        {
            var Db = new Context.new_conciliationEntities();
            var importer = Db.Importer.FirstOrDefault(i => i.ImporterId == importerId);

            if (importer != null)
            {
                importer.LastRunDate = date;

                Db.SaveChanges();
            }
        }

        public void WriteError(int importerId, string title, string error, string exception, string trace)
        {
            var Db = new Context.new_conciliationEntities();
            var importer = new ImporterError
            {
                ImporterId = importerId,
                Error = $"{ DateTime.Now} - {error} ",
                InnerException = exception,
                Title = title,
                Trace = trace
            };

            Db.ImporterError.Add(importer);
            Db.SaveChanges();
        }

        public DateTime? GetLastRunDate(int importerId)
        {
            using (var Db = new Context.new_conciliationEntities())
            {
                var importer = Db.Importer.FirstOrDefault(i => i.ImporterId == importerId);

                return importer.LastRunDate;
            }
        }
    }
}
