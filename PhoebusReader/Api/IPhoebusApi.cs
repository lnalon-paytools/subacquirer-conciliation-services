using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PhoebusReader.Api.Models;
using RestEase;

namespace PhoebusReader.Api
{
    //[Header("Authorization", "Bearer eyJ0eXAiOiJKV1QiLCJhbGciOiJIUzI1NiJ9.eyJuYmYiOjE1MTM5MDgwMDAsInN1Yl9hY3F1aXJlcl9zcGVjaWZpY19pZCI6IjQiLCJ0eXBlIjoiNDg5NDYxNSIsImV4cCI6MTU0NjMwNzk5OSwiaWF0IjoxNTEzOTcxNzgzfQ.BCaQGAqYvHjcrb3FJucI8vsrEY2ED-PqslaxOoiv7Hc")]
    public interface IPhoebusApi
    {
        [Get("api/v1/payments")]
        Task<PhoebusApiResult<PaymentApiModel>> GetPayments([Header("Authorization")] string authorization,[Query("date")] string date, [Query("init_time")] string initTime, [Query("finish_time")] string finishTime, [Query("page_size")] int pageSize, [Query("page")] int page);

        [Get("api/v1/payments")]
        Task<PhoebusApiResult<PaymentApiModelBasic>> GetPaymentsNew([Header("Authorization")] string authorization, [Query("date")] string date, [Query("init_time")] string initTime, [Query("finish_time")] string finishTime, [Query("page_size")] int pageSize, [Query("page")] int page);

        [Get("v1/pix/payments")]
        Task<PhoebusApiResult<PaymentApiModelBasicPix>> GetPaymentsNewPix([Header("Authorization")] string authorization, [Query("processingDateTime")] string date, [Query("page_size")] int pageSize, [Query("page")] int page);
    }
}
