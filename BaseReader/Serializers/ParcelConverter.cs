using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace BaseReader.Serializers
{
    public class ParcelConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            throw new NotImplementedException();
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            var value = "";

            value = reader.Value.ToString() == "00" ? "0" : reader.Value.ToString();

            var intValue = Convert.ChangeType(value, typeof(int)) as int?;

            if (intValue != null && intValue == 0)
            {
                intValue = 1;
            }

            return intValue;
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            throw new NotImplementedException();
        }
    }
}
