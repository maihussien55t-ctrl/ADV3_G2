using static ADV3_G2.Program;

namespace ADV3_G2
{
    internal class Program
    {
        public delegate string BookDelegate(Book B);
        static void Main(string[] args)
        {
            #region Q1
            /* Book b1 = new Book("12345", "C# Made Easy", new string[] { "Mai", "Omar" }, DateTime.Now, 250.5m);
             b1.ShowDelegates();*/
            #endregion
            //////////////////////////////////////////////////////////////////////////
            #region Q2
            // 2️⃣ إنشاء كائن كتاب
            Book b = new Book("111", "C# Basics", new string[] { "Mai" }, new DateTime(2024, 5, 1), 200);

            // ✅ (a) User Defined Delegate
            BookDelegate d1 = BookFunctions.GetTitle;
            Console.WriteLine("Title: " + d1(b));

            // ✅ (b) Built-in Delegate (Func)
            Func<Book, string> d2 = BookFunctions.GetPrice;
            Console.WriteLine("Price: " + d2(b));

            // ✅ (c) Anonymous Method
            Func<Book, string> d3 = delegate (Book x)
            {
                return x.ISBN;
            };
            Console.WriteLine("ISBN: " + d3(b));

            // ✅ (d) Lambda Expression
            Func<Book, string> d4 = x => x.PublicationDate.ToShortDateString();
            Console.WriteLine("Date: " + d4(b));
            #endregion
        }
    }
}
