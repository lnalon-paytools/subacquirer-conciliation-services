using GSurfReader.Models;
using RestEase;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GSurfReader.Api
{
    public interface IGsurfApi
    {
        [Get("transacoes/buscadata")]
        Task<ResulModel> GetPayments([Header("Authorization")] string authorization, [Query("datatrn")] string date);
    }
}
