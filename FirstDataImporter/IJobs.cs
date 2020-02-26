using Hangfire.Server;
using System;
using BaseReader.Context;

namespace FirstDataImporter
{
    public interface IJobs
    {
        void RunTestA(PerformContext context, int importerId, int vanId);
    }
}

