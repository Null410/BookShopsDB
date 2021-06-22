using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShops
{
    public class SFilterParams
    {
        public string Shop_number { get; set;}
        public int District_id { get; set; }
        public int Type_id { get; set; }
        public int Year_open { get; set; }
        public SFilterParams()
        {
            Shop_number = null;
            District_id = Type_id = 
                Year_open = -1;
        }
        public SFilterParams(string name, int district_id,
            int type_id, int publish_id, int year_open)
        {
            Shop_number = name;
            District_id = district_id;
            Type_id = type_id;
            Year_open = year_open;
        }

        public bool isEqual(SFilterParams f)
        {
            return f.Shop_number == Shop_number &&
                    f.District_id == District_id &&
                    f.Type_id == Type_id &&
                    f.Year_open == Year_open;
        }
    }
}
