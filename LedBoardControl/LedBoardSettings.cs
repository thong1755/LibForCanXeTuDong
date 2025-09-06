using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace LedBoardControl
{
    public class LedBoardSettings
    {
        public bool UseIP { get; set; }

        public string IpOrSerial { get; set; }

        public int Width { get; set; }

        public int Height { get; set; }

        public string FontName { get; set; }

        public int FontSize { get; set; }

        public LedBoardSettings()
        {
            UseIP = true;
            IpOrSerial = "192.168.2.200";
            Width = 64;
            Height = 16;
            FontName = "Arial";
            FontSize = 13;
        }

    }
}
