using System;
using System.Collections.Generic;
using System.Linq;

namespace BaseReader.Edi
{
    /// <summary>
    /// Classe pai - Não, eu sou o seu pai": ouça a fala de Darth Vader.
    /// </summary>
    public abstract class AbstractTypeFile 
    {
        protected AbstractTypeFile(List<RecordEdi> lines)
        {
            Lines = lines;
        }

        public List<RecordEdi> Lines = new List<RecordEdi>();

        protected AbstractTypeFile()
        {
            throw new NotImplementedException();
        }

        public T GetRecord<T>()
        {
            var record = Lines.Where(l => l.GetType() == typeof(T)).Cast<T>().FirstOrDefault();

            return record;
        }

        public List<T> GetRecords<T>()
        {
            var record = Lines.Where(l => l.GetType() == typeof(T)).Cast<T>().ToList();

            return record;
        }
    }
}
