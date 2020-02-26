using BaseReader.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Services
{
    public abstract class BaseService
    {
        public new_conciliationEntities Db;

        protected BaseService()
        {
            Db = new Context.new_conciliationEntities();
        }
    }
}
