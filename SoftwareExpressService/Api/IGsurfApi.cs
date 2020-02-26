using SoftwareExpressService.Models;
using RestEase;
using SoftwareExpressService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareExpressService.Api
{
    public interface IGsurfApi
    {
        [Get("transacoes/buscadata")]
        Task<ResulModel> GetPayments([Header("Authorization")] string authorization, [Query("datatrn")] string date);
    }
}
