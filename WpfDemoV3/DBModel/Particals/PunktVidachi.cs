using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDemoV3.DBModel
{
    public partial class PunktVidachi
    {
       public string GetAddress {
            get
            {
                return $"{City}, {Street}, {NumberHouse}";
            }
        }   
    }
}
