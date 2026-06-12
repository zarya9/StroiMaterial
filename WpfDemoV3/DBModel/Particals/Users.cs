using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfDemoV3.DBModel
{
    public partial class Users
    {
        public string UserFIO
        {
            get
            {
                if (Id == 0) return "Гость";
                else return $"{FIO}";
            }
        }
    }
}
