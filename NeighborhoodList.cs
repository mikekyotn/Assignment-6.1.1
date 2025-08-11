using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_6._1._1
{
    internal class NeighborhoodList
    {
        private HouseNode head;
        private HouseNode tail;
        private int size;

        public int Size
        {
            get { return size; }
        }

        public NeighborhoodList()
        {
            head = null;
            tail = null;
            size = 0;
        }

        public bool IsEmpty()
        {
            return size == 0;
        }

        //O(1) time - AddToFront
        public void AddToFront (int number, string address, string type)
        {
            HouseNode newHouse = new HouseNode(number, address, type);
            if (IsEmpty())
                tail = newHouse;
            else
                newHouse.Next = head;
            head = newHouse;
            size++;
        }
        //O(1) time - AddToEnd
        public void AddToEnd (int number, string address, string type)
        {
            HouseNode newHouse = new HouseNode(number, address, type);
            if (IsEmpty())            
                head = newHouse;               
            else            
                tail.Next = newHouse;      
            tail = newHouse;
            size++;
        }
        //O(1) time - RemoveFromFront
        public void RemoveFirst()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Neighborhood is Empty");
                return;
            }
            head = head.Next;
            size--;
            if (IsEmpty())
                tail = null; //if the list becomes empty because of node removal
        }
        //O(n) - RemoveLast - must iterate to size-1
        public void RemoveLast()
        {
            if (IsEmpty())
            {
                Console.WriteLine("Neighborhood is Empty");
                return;
            }
            if (size == 1)
            {
                head = null;
                tail = null;
                size--;
                return;
            }
            HouseNode temp = head;
            int i = 1;
            while (i < size - 1)
            {
                temp = temp.Next;
                i++;
            }
            tail = temp;
            tail.Next = null;
            size--;            
        }
        //O(n) time - Display - iterating through LL
        public void DisplayHouseNumbers()
        {
            if (IsEmpty())            
                Console.WriteLine("Neighborhood is Empty");            
            else
            {
                HouseNode temp = head;
                int i = 1;
                while (i < size)
                {
                    Console.Write($"{temp.HouseNumber}-->");
                    temp = temp.Next;
                    i++;
                }
                Console.WriteLine(temp.HouseNumber);
            }
        }
        //O(n) time - Search - iterating through LL
        public bool SearchByHouseNumber (int numberQuery, out HouseNode foundHouse)
        {
            if (IsEmpty())
            {
                Console.WriteLine("House not found, neighborhood is empty");
                foundHouse = null;
                return false;
            }
            HouseNode temp = head;
            while (temp != null)
            {
                if (temp.HouseNumber == numberQuery)
                {
                    foundHouse = temp;
                    return true;
                }
                else
                    temp = temp.Next;
            }
            foundHouse = null;
            return false;            
        }
        


    }
}
