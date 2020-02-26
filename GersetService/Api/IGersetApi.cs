using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GersetService.Api.Models;
using RestEase;

namespace GersetService.Api
{
    public interface IGersetApi
    {
        [Post("auth/token")]
        [Header("Accept", "application/x-www-for")]
        Task<GetsetTokenModel> PostToken([Body]string body);

        [Get("histrans/v1/searchtrans")]
        Task<GersetApiModel> GetSearchTrans([Header("Authorization")] string authorization, [Query("net_id")] int netId, [Query("initial_date")] string initialDate, [Query("final_date")] string finishTime, [Query("page_size")] int pageSize, [Query("page")] int page);
    }
}
