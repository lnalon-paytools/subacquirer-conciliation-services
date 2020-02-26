
using Hangfire.Console;
using Hangfire.Server;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Batch;
using BaseReader.Context;
using BaseReader.Edi;
using FirstDataReader;
using System.Reflection;
using BaseReader.Models;
using BaseReader.Services;
using BaseReader.Ultility;
using Microsoft.Azure.Batch;
using Microsoft.Azure.Batch.Auth;
using Microsoft.Azure.Batch.Common;

namespace FirstDataImporter
{
    public class JobParameter
    {
        public int VanId { get; set; }
        public int ImporterId { get; set; }
    }


    public class MyJobActivator : IJobs
    {
        private const string BatchAccountName = "veripagconciliation";
        private const string BatchAccountKey = "LiybW6AqmRXq8Dr89wzj3BnJnKOgC7sStf5nZViIQXdqXZi1L2v/pNk3UHNHIdZl+l25jvXk0OotrmDZFhfxRg==";
        private const string BatchAccountUrl = "https://veripagconciliation.centralus.batch.azure.com";

        private const string PoolId = "firstpool";
        private const string JobId = "firstjob";

        [DisplayName("firsdata-importer")]
        public void RunTestA(PerformContext context, int importerId, int vanId)
        {
            var ediGlobal = new FisrtDataEdi();
            var fileService = new FileService();
            var db = new BaseReader.Context.new_conciliationEntities();
            var startAt = DateTime.UtcNow;

            context.WriteLine(startAt);

            var listAcquirerFile = new List<AcquirerReaderFile>();

            try
            {
                var files = ediGlobal.ListFiles(@"C:\Users\veripag\Downloads\EDI- massa e testes VERSAO 6\EDI");

                #region Files
                context.WriteLine($"ARQUIVOS: {files.Count}");

                if (!files.Any())
                {
                    context.SetTextColor(ConsoleTextColor.DarkRed);
                    context.WriteLine(":warning: Não foi listados arquivos para importação.");
                    context.ResetTextColor();

                    return;
                }

                var progress = context.WriteProgressBar();

                context.WriteLine("DECODIFICANDO ARQUIVOS");

                foreach (var item in files.WithProgress(progress))
                {
                    if (fileService.VerifieFileName(item.InfoFile.Name))
                    {
                        continue;
                    }

                    var readerFile = ediGlobal.GetReaderFile(item);

                    var fileSaved = new AcquirerFileModel()
                    {
                        AcquirerId = readerFile.FileType.AcquirerId,
                        FileName = readerFile.EdiFileText.InfoFile.Name,
                        VanId = vanId,
                        AcquirerName = db.Acquirers.FirstOrDefault(t => t.AcquirerId == readerFile.FileType.AcquirerId).Code
                    };

                    var fileIten = fileService.SaveFile(fileSaved, item.Read());

                    readerFile.FileId = fileIten.FileId;

                    context.WriteLine(item.InfoFile.Name);

                    listAcquirerFile.Add(readerFile);
                }
                #endregion

                #region Process
                var processFiles = listAcquirerFile.OrderBy(o => o.FileType.Order).ToList();

                var timer = new Stopwatch();
                timer.Start();

                context.WriteLine("BATCH");

                progress = context.WriteProgressBar();

                foreach (var item in processFiles.WithProgress(progress))
                {
                    //var p = new Process();
                    //p.StartInfo.FileName = @"C:\Services\Clients\xpago\Batch\AdiqBatch.exe";
                    //p.StartInfo.Arguments = $"{item.BatchId} {item.IBatchFiled}";
                    //p.Start();
                    //p.WaitForExit();

                    item.TypeFile.Import(db, new Importer() { ImporterId = importerId }, item.FileId);
                }

                //var cred = new BatchSharedKeyCredentials(BatchAccountUrl, BatchAccountName, BatchAccountKey);

                //using (var batchClient = BatchClient.Open(cred))
                //{
                //    try
                //    {
                //        var pool = batchClient.PoolOperations.CreatePool(poolId: PoolId, targetDedicatedComputeNodes: listAcquirerFile.Count, virtualMachineSize: "small", cloudServiceConfiguration: new CloudServiceConfiguration(osFamily: "4"));

                //        pool.ApplicationPackageReferences = new List<ApplicationPackageReference>
                //        {
                //            new ApplicationPackageReference
                //            {
                //                ApplicationId = "AdiqBatch",
                //                Version = "1.0.0"
                //            }
                //        };

                //        pool.Commit();
                //    }
                //    catch (BatchException be)
                //    {
                //        context.SetTextColor(ConsoleTextColor.DarkRed);
                //        context.WriteLine(be.Message);
                //        context.ResetTextColor();

                //        return;
                //    }

                //    var job = batchClient.JobOperations.CreateJob();
                //    job.Id = JobId;
                //    job.PoolInformation = new PoolInformation { PoolId = PoolId };

                //    job.Commit();

                //    progress = context.WriteProgressBar();

                //    int i = 1;
                //    foreach (var item in processFiles.WithProgress(progress))
                //    {
                //        var task = new CloudTask($"BATCH_FIRSTDATA_{i}", $"cmd /c %AZ_BATCH_APP_PACKAGE_ADIQBATCH%\\AdiqBatch.exe {item.FileType.AcquirerId}")
                //        {
                //            ApplicationPackageReferences = new List<ApplicationPackageReference>
                //            {
                //                new ApplicationPackageReference
                //                {
                //                    ApplicationId = "BinFirstDataBatch",
                //                    Version = "1.0.0"
                //                }
                //            }
                //        };

                //        batchClient.JobOperations.AddTask(JobId, task);

                //        i++;
                //    }

                //    MonitorTasks(context, batchClient, JobId, TimeSpan.FromMinutes(30)).GetAwaiter().GetResult();

                //    timer.Stop();

                //    batchClient.JobOperations.DeleteJob(JobId);

                //    batchClient.PoolOperations.DeletePool(PoolId);
                //}

                var endAt = DateTime.UtcNow;
                var totalBytes = 0;

                if (processFiles.Any())
                {
                    totalBytes = processFiles.Select(s => s.EdiFileText.Bytes).Sum(s => s.Length);
                }

                context.WriteLine($":white_check_mark: Arquivos importados com sucesso. Total de arquivos: {files.Count:D5}. Importado em {(endAt - startAt):g}. Total MB {ByteArrayCompressionUtility.SizeSuffix(Convert.ToInt64(totalBytes), 2) }");
                #endregion
            }
            catch (Exception ex)
            {
                context.SetTextColor(ConsoleTextColor.DarkRed);
                context.WriteLine(ex.Message);
                context.ResetTextColor();
            }
        }

        private async Task<bool> MonitorTasks(PerformContext context, BatchClient batchClient, string jobId, TimeSpan timeout)
        {
            var allTasksSuccessful = true;
            const string successMessage = "All tasks reached state Completed.";
            const string failureMessage = "One or more tasks failed to reach the Completed state within the timeout period.";

            // Obtain the collection of tasks currently managed by the job. Note that we use a detail level to
            // specify that only the "id" property of each task should be populated. Using a detail level for
            // all list operations helps to lower response time from the Batch service.
            var detail = new ODATADetailLevel(selectClause: "id");
            var tasks = await batchClient.JobOperations.ListTasks(JobId, detail).ToListAsync();

            context.WriteLine("Awaiting task completion, timeout in {0}...", timeout.ToString());

            // We use a TaskStateMonitor to monitor the state of our tasks. In this case, we will wait for all tasks to
            // reach the Completed state.
            var taskStateMonitor = batchClient.Utilities.CreateTaskStateMonitor();

            try
            {
                await taskStateMonitor.WhenAll(tasks, TaskState.Completed, timeout);
            }
            catch (TimeoutException)
            {
                await batchClient.JobOperations.TerminateJobAsync(jobId, failureMessage);
                context.WriteLine(failureMessage);

                return false;
            }

            await batchClient.JobOperations.TerminateJobAsync(jobId, successMessage);

            // All tasks have reached the "Completed" state, however, this does not guarantee all tasks completed successfully.
            // Here we further check each task's ExecutionInfo property to ensure that it did not encounter a scheduling error
            // or return a non-zero exit code.

            // Update the detail level to populate only the task id and executionInfo properties.
            // We refresh the tasks below, and need only this information for each task.
            detail.SelectClause = "id, executionInfo";

            foreach (var task in tasks)
            {
                // Populate the task's properties with the latest info from the Batch service
                await task.RefreshAsync(detail);

                if (task.ExecutionInformation.ExitCode == 0) continue;

                // A task with failure information set indicates there was a problem with the task. It is important to note that
                // the task's state can be "Completed," yet still have encountered a failure.

                allTasksSuccessful = false;

                context.WriteLine("WARNING: Task [{0}] encountered a failure: {1}", task.Id, "");

                if (task.ExecutionInformation.ExitCode != 0)
                {
                    // A non-zero exit code may indicate that the application executed by the task encountered an error
                    // during execution. As not every application returns non-zero on failure by default (e.g. robocopy),
                    // your implementation of error checking may differ from this example.

                    context.WriteLine("WARNING: Task [{0}] returned a non-zero exit code - this may indicate task execution or completion failure.", task.Id);
                }
            }

            if (allTasksSuccessful)
            {
                context.WriteLine("Success! All tasks completed successfully within the specified timeout period.");
            }

            return allTasksSuccessful;
        }
    }
}
