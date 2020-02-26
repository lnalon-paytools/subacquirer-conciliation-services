using System;
using System.Collections.Generic;

namespace BaseReader.Ultility
{
    public class BaseRs
    {
        public bool Success { get; set; }

        public List<Error> Errors { get; set; }

        public BaseRs()
        {
            Success = true;
            Errors = new List<Error>();
        }

        public static BaseRs ExceptionToResponse(Exception ex)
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


            return new BaseRs
            {
                Success = false,
                Errors = errors
            };
        }
    }
}
