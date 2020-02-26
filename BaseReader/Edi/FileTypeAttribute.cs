using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Edi
{
    public class FileTypeAttribute : Attribute
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Order { get; set; }
        public int AcquirerId { get; set; }

        public FileTypeAttribute(string id, string name, int acquirerId, string description = null, int order = 1)
        {
            Id = id;
            Name = name;
            Description = description;
            Order = order;
            AcquirerId = acquirerId;
        }
    }
}
