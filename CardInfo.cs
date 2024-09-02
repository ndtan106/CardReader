using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardReader
{
    public class CardInfo
    {
        public int CardType { get; set; }
        public string CardSerial { get; set; }
        public List<string> CardData { get; set; }
    }
}
