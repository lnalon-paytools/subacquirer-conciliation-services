using System;
using System.Collections.Generic;

namespace BaseReader.Base
{
    public class BaseRS
    {
        public bool Success { get; set; }

        public List<Error> Errors { get; set; }

        public BaseRS()
        {
            Success = true;
            Errors = new List<Error>();
        }

        public static BaseRS ExceptionToResponse(Exception ex)
        {
            var errors = new List<Error>
            {
                new Error
                {
                    Message = ex.Message,
                    Details = ex.InnerException?.Message ?? string.Empty,
                    Date = DateTime.Now
                }
            };


            return new BaseRS
            {
                Success = false,
                Errors = errors
            };
        }
    }
}
