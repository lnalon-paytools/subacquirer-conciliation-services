using System;

namespace BaseReader.Base
{
    public class Error
    {
        public string Message { get; set; }

        public string Details { get; set; }

        public DateTime Date { get; set; }

        public Error()
        {
            Date = DateTime.Now;
        }
    }
}
