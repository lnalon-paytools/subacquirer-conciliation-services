using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Models
{
    public class WebhookModel
    {
        public bool SendToSubAcquirer { get; set; }
        public bool SendToRecurrence { get; set; }
    }
}
