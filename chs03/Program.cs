namespace chs03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1st answer
            int pages = 300;
            double p = pages;
            Console.WriteLine(p);
            //2nd answer
            double price = 49.99;
            Console.WriteLine((int)price);
            //3rd answer
            string pagesText = "464";
            int n =  Convert.ToInt32(pagesText);
            Console.WriteLine(n);
            //4th answer
            string yearText = "2023";
            Console.WriteLine(int.Parse(yearText));
            string badText = "abc";
            if(int.TryParse(badText, out int result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Invalid number");
            }
            //5th answer
            pages = 464;
            Console.WriteLine(pages.ToString());
            Console.WriteLine(pages.GetType());
            //6th answer
            //Boxing
            int copies = 100;
            object obj = copies;
            //Unboxing
            int copies2 = (int)obj;
            Console.WriteLine(copies2);
            //7th answer
            if (pages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }
            //8th answer
            bool isAvailable = true;
            if (isAvailable && pages > 300)
            {
                Console.WriteLine("You can borrow this book");
            }
            else
            {
                Console.WriteLine("Book is not available");
            }

        }
        //G-ASP-NET-101-C#Basics-03
    }
}
