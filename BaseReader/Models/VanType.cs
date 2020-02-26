using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Models
{
    public enum VanType
    {
        [Description("Tivit")]
        Tivit,

        [Description("Accesstage")]
        Accesstage,

        [Description("GrixcoAmex")]
        GrixcoAmex,

        [Description("RiverSoft")]
        RiverSoft,

        [Description("Pagtrue")]
        Pagtrue
    }
}
