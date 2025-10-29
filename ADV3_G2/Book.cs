using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV3_G2
{
    internal class Book
    {
        // Properties
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        // 1️⃣ User-defined delegate
        public delegate string fPtr();

        // Constructor
        public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        // ToString
        public override string ToString()
        {
            return $"ISBN: {ISBN}, Title: {Title}, Authors: {string.Join(", ", Authors)}, " +
                   $"Publication Date: {PublicationDate.ToShortDateString()}, Price: {Price}";
        }

        // Example methods
        public string GetTitle() => Title;
        public decimal GetPrice() => Price;

        public void ShowDelegates()
        {
            // User Defined Delegate
            fPtr getTitle = new fPtr(GetTitle);
            Console.WriteLine("Title: " + getTitle());

            //BCL Delegate (Func)
            Func<decimal> getPrice = GetPrice;
            Console.WriteLine("Price: " + getPrice());

            // Anonymous Method
            fPtr getISBN = delegate () { return ISBN; };
            Console.WriteLine("ISBN: " + getISBN());

            //Lambda Expression
            Func<DateTime> getDate = () => PublicationDate;
            Console.WriteLine("Publication Date: " + getDate().ToShortDateString());
        }
    }
}
