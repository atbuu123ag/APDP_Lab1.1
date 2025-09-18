namespace Lab1._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
                
            var book = new Book("C# Programming", 49.99m, 10, "John Doe");
            Console.WriteLine(book.ToString()); // C# Programming by John Doe
            //book.SellCopy();
            //book.OrderCopies(5);
            

            var magazine = new Magazine("Tech Monthly", 5.99m, 20, 100, 1);
            Console.WriteLine(magazine.ToString()); // Tech Monthly (Issue 101)
            //magazine.SellCopy();
            //magazine.AdjustQty(120);
            //magazine.RecNewIssue(2);
        }
    }
}
