namespace ICE5_Prog7312
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HashTable ht = new HashTable(15);

            // Insert key-value pairs (some will collide)
            ht.Add("Mango", "Red");
            ht.Add("Baby Mango", "Yellow");
            ht.Add("Mommy Mango", "Purple");
            ht.Add("Daddy Mango", "Yellow");
            ht.Add("Aunt Peach", "Pink");
            ht.Add("Uncle Cherry", "Red");
            ht.Add("Grandpa Orange", "Orange");
            ht.Add("Cousin Watermelon", "Green");
            ht.Add("Blueberry", "Blue");
            ht.Add("Strawberry", "Red");

            Console.WriteLine("After inserting 10 items:");
            ht.Print();

            // Update a key
            ht.Add("Strawberry", "Green");
            Console.WriteLine("After updating 'Strawberry':");
            ht.Print();

            // Remove a key
            ht.Remove("Mango");
            Console.WriteLine("After removing 'Mango':");
            ht.Print();

            // Check contains
            Console.WriteLine("Contains Mango? " + ht.Contains("Mango"));
            Console.WriteLine("Contains Aunt Peach? " + ht.Contains("Aunt Peach"));

            // Get value
            Console.WriteLine("Value of Blueberry: " + ht.Get("Blueberry"));
            Console.WriteLine("Value of Strawberry: " + ht.Get("Strawberry"));
            Console.WriteLine("Value of Uncle Cherry: " + ht.Get("Uncle Cherry"));
        }
    }
}
