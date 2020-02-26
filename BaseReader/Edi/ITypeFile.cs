using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Models;

namespace BaseReader.Edi
{
    public interface ITypeFile
    {
        void Import(new_conciliationEntities db);
    }
}
