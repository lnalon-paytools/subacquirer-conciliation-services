using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Edi;
using BaseReader.Edi.Enuns;

namespace BaseReader.EDI
{
    public class LineTypeAttribute : Attribute
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DelimitationType DelimitationType { get; set; }
        public string Description { get; set; }
        public TypeRecordEdi TypeRecordEdi { get; set; }

        public Type Model { get; set; }

        public LineTypeAttribute(string id, string name, DelimitationType delimitationType, TypeRecordEdi typeRecordEdi, Type model = null, string description = null)
        {
            Id = id;
            Name = name;
            Model = model;
            DelimitationType = delimitationType;
            Description = description;
            TypeRecordEdi = typeRecordEdi;
        }
    }
}
