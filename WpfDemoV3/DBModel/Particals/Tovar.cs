using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfDemoV3.DBModel
{
    public partial class Tovar
    {
        public string ProductImage {
            get
            {
                string Path = string.IsNullOrWhiteSpace(PhotoPath) ? "picture.png" : PhotoPath;
                return $"/Resources/{Path}";
            }
        }
        public string RowColor
        {
            get
            {
                if (Sale >= 12)
                {
                    return "#F4A460";
                }
                if (Count == 0)
                {
                    return "lightblue";
                }
                return "#FFFFFF";
            }
        }
        public string FinalPrice
        {
            get
            {
                if (Sale > 0)
                {
                    decimal Final = (decimal)(Cost - Cost * Sale / 100);
                    return $"Цена: {Final}";
                }
                else
                {
                    return Cost.ToString();
                }
            }
        }
    }
}
