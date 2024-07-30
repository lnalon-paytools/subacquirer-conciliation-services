using System.ComponentModel.DataAnnotations;

namespace SplitData.DbContexts
{
    public partial class Bins
    {

        [Key]
        public int BinId { get; set; }

        public string BinCode { get; set; }

        public string Schema { get; set; }

        [StringLength(255)]
        public string Brand { get; set; }

        [StringLength(255)]
        public string Emitter { get; set; }

        [StringLength(255)]
        public string TypeCard { get; set; }

        [StringLength(255)]
        public string LevelCard { get; set; }

        [StringLength(255)]
        public string CountryName { get; set; }

        [StringLength(255)]
        public string Country { get; set; }

        [StringLength(255)]
        public string CountryShort { get; set; }

        public double? CountryCode { get; set; }

    }
}
