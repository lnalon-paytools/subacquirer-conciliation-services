using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BaseReader.Data
{
    class TestService
    {
        public static List<Dragon> GetAll()
        {
            return DbContext.Current.All<Dragon>().OrderBy(d => d.Name).ToList();
        }
        public static List<Dragon> Find(string keyword)
        {
            List<Dragon> dragons = null;
            if (keyword.Length > 0)
            {
                dragons = DbContext.Current.All<Dragon>().Where(d =>
                    d.Name.ToLower().Contains(keyword.ToLower())).OrderBy(d => d.Name).ToList();
            }
            else
            {
                dragons = GetAll();
            }
            return dragons;
        }
        public static void Save(Dragon dragon)
        {
            DbContext.Current.Add(dragon);
        }
        public static void Delete(Dragon dragon)
        {
            DbContext.Current.Delete<Dragon>(d => d.Id == dragon.Id);
        }
    }
}
