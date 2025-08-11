using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._1._1
{
    class HouseNode
    {
        public int HouseNumber {  get; set; }
        public string Address {  get; set; }
        public string HouseType { get; set; }
        public HouseNode Next { get; set; }

        public HouseNode(int houseNumber, string address, string houseType)
        {
            HouseNumber = houseNumber;
            Address = address;
            HouseType = houseType;
            Next = null;
        }
        public void PrintHouseInfo()
        {
            Console.Write($"{HouseNumber}, {Address}, {HouseType}");
        }
    }
}
