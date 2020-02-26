using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Edi
{
    public interface IEdiMaster
    {
        
    }

    public abstract class EdiFileAbstract
    {
        public LineIdentifierAttribute EdiMaster { get; set; }

        protected EdiFileAbstract()
        {
            EdiMaster = GetEdiMaster();
        }

        private LineIdentifierAttribute GetEdiMaster()
        {
            var ediMasterAttribute = this.GetType().GetCustomAttributes(true).FirstOrDefault() as LineIdentifierAttribute;

            return ediMasterAttribute;
        }
    }
}
