using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Helpers
{
    public static class PropertyHelper
    {
        public static Dictionary<string, object> ListProperties(this object myTypee)
        {
            var dict = new Dictionary<string, object>();
            var myType = myTypee.GetType();

            var props = new List<PropertyInfo>(myType.GetProperties());

            foreach (PropertyInfo propertyInfo in props)
            {
                if (propertyInfo.CanRead)
                {
                    try
                    {
                        var o = propertyInfo.GetValue(myTypee, null);

                        var type = propertyInfo.PropertyType;

                        if (type.Assembly == typeof(decimal).Assembly)
                        {
                            dict.Add(propertyInfo.Name, o);
                        }
                    }
                    catch (Exception)
                    {

                        
                    }
                }
            }

            return dict;
        }
    }
}
