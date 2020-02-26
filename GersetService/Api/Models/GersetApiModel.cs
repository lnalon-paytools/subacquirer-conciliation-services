using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using BaseReader.Context;
using BaseReader.Models;
using BaseReader.Serializers;
using BaseReader.Serializers.Conciliation;
using Newtonsoft.Json;

namespace GersetService.Api.Models
{
    public class PageControl
    {
        [JsonProperty("page")]
        public int page { get; set; }

        [JsonProperty("page_size")]
        public int page_size { get; set; }

        [JsonProperty("total_pages")]
        public int total_pages { get; set; }
    }

    public class Term
    {
        [JsonProperty("net_id")]
        public int net_id { get; set; }

        [JsonProperty("acq")]
        public string acq { get; set; }

        [JsonProperty("serial")]
        public string serial { get; set; }

        [JsonProperty("tid")]
        public string tid { get; set; }

        [JsonProperty("tid2")]
        public object tid2 { get; set; }

        [JsonProperty("mid")]
        public string mid { get; set; }

        [JsonProperty("taxpayer")]
        public string taxpayer { get; set; }

        [JsonProperty("name")]
        public string name { get; set; }

        [JsonProperty("soft_desc")]
        public object soft_desc { get; set; }

        [JsonProperty("app_ver")]
        public string app_ver { get; set; }
    }

    public class Card
    {
        [JsonProperty("bin")]
        public string bin { get; set; }

        [JsonProperty("last4d")]
        public string last4d { get; set; }

        [JsonProperty("name")]
        public string name { get; set; }

        [JsonProperty("brand")]
        public string brand { get; set; }
    }

    public class Trans
    {
        [JsonProperty("type")]
        public int type { get; set; }

        [JsonProperty("amount")]
        public string amount { get; set; }

        [JsonProperty("stan")]
        public int stan { get; set; }

        [JsonProperty("idtrans")]
        public string idtrans { get; set; }

        [JsonProperty("datetime")]
        public string datetime { get; set; }

        [JsonProperty("entry")]
        public int entry { get; set; }

        [JsonProperty("media")]
        public int media { get; set; }

        [JsonProperty("inst")]
        public int? inst { get; set; }

        [JsonProperty("inst_mode")]
        public int inst_mode { get; set; }

        [JsonProperty("term")]
        public Term term { get; set; }

        [JsonProperty("approval")]
        public string approval { get; set; }

        [JsonProperty("response")]
        public int response { get; set; }

        [JsonProperty("status")]
        public int status { get; set; }

        [JsonProperty("card")]
        public Card card { get; set; }

        [JsonProperty("idtrans_orig")]
        public string idtrans_orig { get; set; }
    }

    public class Transaction
    {
        [JsonProperty("trans")]
        public Trans trans { get; set; }
    }

    public class GersetApiModel
    {
        [JsonProperty("page_control")]
        public PageControl page_control { get; set; }

        [JsonProperty("totalAmount")]
        public string totalAmount { get; set; }

        [JsonProperty("totalTransactions")]
        public string totalTransactions { get; set; }

        [JsonProperty("transactions")]
        public IList<Transaction> transactions { get; set; }
    }
}
