using System.Text;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Fun01();
            Fun02();
            Fun03();
            Fun04();
            Fun05();
            Fun06();
            Fun07();
            Fun08();
            Fun09();
            Fun10();
            Fun11();
            Fun12();
            Fun13();
            Fun14();
            Fun15();
            Fun16();
            Fun17();
            PrintFirstBook();

        }

    // Question 1
      static void Fun01()
        {
            string title = "clean code";
            string upperTitle = title.ToUpper();

            Console.WriteLine(title);
            Console.WriteLine(upperTitle);
            Console.WriteLine();
        }

        // Question 2
        static void Fun02()
        { 
            string s1 = "Clean Code";
            string s2 = "Clean Code";
            Console.WriteLine(ReferenceEquals(s1, s2));
            Console.WriteLine();
        }


        // Question 3
        static void Fun03()
        {
            StringBuilder bookList = new StringBuilder();

            bookList.Append("Book List");
            bookList.Append(" - Updated");

            Console.WriteLine(bookList);
            Console.WriteLine();

        }

        // Question 4
        static void Fun04()
        {
            StringBuilder bookList = new StringBuilder();

            bookList.Append("Book List");
            bookList.Append(" - Updated");
            bookList.Replace("Book List", "Library");


            Console.WriteLine(bookList);
            Console.WriteLine();
        }

        // Question 5
        static void Fun05()
        {
            string title = "Clean Code";
            int pages = 464;

            Console.WriteLine("Book: " + title + ", Pages: " + pages);
            Console.WriteLine();

        }

        // Question 6
        static void Fun06()
        {
            string title = "Clean Code";
            int pages = 464;

            Console.WriteLine($"Book: {title}, Pages: {pages}");
            Console.WriteLine();

        }

        // Question 7
        static void Fun07()
        {
            string title = "Clean Code";
            int pages = 464;

            string sentence = string.Format(
                "Book: {0}, Pages: {1}",
                title,
                pages
            );

            Console.WriteLine(sentence);
            Console.WriteLine();

        }

        // Question 8
        static void Fun08()
        {
            int pages = 464;

            if (pages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Short Book");
            }
            Console.WriteLine();
        }

        // Question 9
        static void Fun09()
        {
            int pages = 464;
            bool isAvailable = true;

            if (pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }
            Console.WriteLine();

        }

        // Question 10
        static void Fun10()
        {
            string title = "Refactoring";

            switch (title)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;
                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;
                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }
            Console.WriteLine();
        }

        // Question 11
        static void Fun11()
        {
            int pages = 464;

            string result = pages > 300 ? "Long Book" : "Short Book";

            Console.WriteLine(result);
            Console.WriteLine();

        }

        // Question 12
        static void Fun12()
        {

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i+ 1}. {books[i]}");
            }
            Console.WriteLine();

        }

        // Question 13
        static void Fun13()
        {

            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            int i = 0;
            while (i < books.Length)
            {
                Console.WriteLine(books[i]);
                i++;
            }
            Console.WriteLine();

        }

        // Question 14
        static void Fun14()
        {
            int count = 0;

            do {
                Console.WriteLine("Checking book...");
                count++;
            }
            while (count < 3);
            Console.WriteLine();
        }


        // Question 15
        static void Fun15()
        { 
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            foreach(string book in books)
            {
                Console.WriteLine(book);
            }
            Console.WriteLine();
        }

        // Question 16
        static void Fun16()
        {
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            foreach (string book in books)
            {
                if (book == "Refactoring")
                {
                    Console.WriteLine("Refactoring!");
                    break;
                }
            }
                Console.WriteLine();

        }

        // Question 17
        static void Fun17()
        {
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };
            foreach(string book in books)
            {
               if(book == "The Pragmatic Programmer")
                {
                    continue;
                }
                    Console.WriteLine(book);

            }
            Console.WriteLine();

        }

        // Question 18
        static void PrintFirstBook()
        {
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            if (books.Length == 0)
            {
                return;
            }

            Console.WriteLine(books[0]);

        }



        }
}