using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace BaseReader.Serializers
{
    public class DecimalConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(KeyValuePair<string, int>);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            try
            {
                var doubleValue = Convert.ChangeType(reader.Value, reader.ValueType) as double?;

                var decimalValue = Convert.ToDecimal(doubleValue / 100);

                var teteete = $"{decimalValue:0.00}";

                var deieiee = Convert.ToDecimal(teteete);

                return deieiee;
            }
            catch (Exception e)
            {

                return 0;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var item = (KeyValuePair<string, int>)value;
            writer.WriteValue(item.Value);
            writer.Flush();
        }
    }

    public class DecimalIntConverter : JsonConverter
    {
        public override bool CanConvert(Type objectType)
        {
            return objectType == typeof(KeyValuePair<string, int>);
        }

        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            try
            {
                var doubleValue = Convert.ChangeType(reader.Value, reader.ValueType) as Int64?;

                var decimalValue = Convert.ToDecimal(doubleValue ) / 100;

                var teteete = $"{decimalValue:0.00}";

                var deieiee = Convert.ToDecimal(teteete);

                return deieiee;
            }
            catch (Exception e)
            {

                return 0;
            }
        }

        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var item = (KeyValuePair<string, int>)value;
            writer.WriteValue(item.Value);
            writer.Flush();
        }
    }
}
