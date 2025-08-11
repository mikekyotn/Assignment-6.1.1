namespace Assignment_6._1._1
{
    //Implement a single linked list with each node representing a house.
    //Each house (node) is linked to next.
    //Add data in it like house number, brief address, type of house ( like Ranch, Colonial).
    //Allow user to search a house by its number and then display the details.
    //Status: Complete
    internal class Program
    {
        static void Main(string[] args)
        {
            NeighborhoodList myNeighborhood = new NeighborhoodList();
            myNeighborhood.AddToFront(123, "Park Street", "Single Detached");
            myNeighborhood.AddToEnd(124, "Park Street", "Single Detached");
            myNeighborhood.AddToEnd(1220, "Elm Street", "Townhome");
            myNeighborhood.DisplayHouseNumbers();//123 124 1220
            myNeighborhood.RemoveFirst();
            myNeighborhood.DisplayHouseNumbers(); //124 1220
            myNeighborhood.RemoveLast();
            myNeighborhood.DisplayHouseNumbers(); //124
            HouseNode foundHouse = null;
            int numberQuery = 1220;
            if (myNeighborhood.SearchByHouseNumber(numberQuery, out foundHouse))
            {
                foundHouse.PrintHouseInfo();
            }
            else
            {
                Console.WriteLine($"House Number {numberQuery} not Found");
            }
            
            Console.ReadKey();
        }
    }
}
