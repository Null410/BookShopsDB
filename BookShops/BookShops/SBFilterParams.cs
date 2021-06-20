using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookShops
{
    public class SBFilterParams: BFilterParams
    {
        public decimal Price { get; set; }
        public int Count { get; set; }
        public string Date_come { get; set; }
        public SBFilterParams(): base()
        {
            Price = Count = -1;
            Date_come = null;
        }
        SBFilterParams(string name, int language_id,
            int author_id, int publish_id, int year_publish,
            int price, int count, string date_come) 
            : base(name, language_id, author_id, publish_id, year_publish)
        {
            Price = price;
            Count = count;
            Date_come = date_come;
        }

        public bool isEqual(SBFilterParams f)
        {
            return base.isEqual(f) &&
                f.Price == Price &&
                f.Count == Count &&
                f.Date_come == Date_come;
        }
    }
}
