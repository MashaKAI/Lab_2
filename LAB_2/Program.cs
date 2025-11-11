using System.Collections;

namespace LOGIC
{
    class Program
    {
        static void Main()
        {

            Book[] array = new Book[]
            {
                new Book(1, "Harry Potter", 1997, 200, 5000),
                new Book(2, "The Hobbit", 1937, 150, 3000)
            };

            List<Book> list = new List<Book>
            {
                new Book(3, "Dune", 1965, 250, 4000),
                new Book(4, "1984", 1949, 180, 2000)
            };

            ArrayList arrayList = new ArrayList
            {
                new Book(5, "Metro 2033", 2002, 140, 2500)
            };

            list.Add(new Book(6, "Fahrenheit 451", 1953, 170, 1500));
            list.RemoveAt(1);
            list[0] = new Book(7, "Brave New World", 1932, 190, 2200);

            var found = list.Find(b => b.SerialNumber == 6);

            Console.WriteLine("Array:");
            foreach (var b in array) b.PrintInfo();

            Console.WriteLine("\nList:");
            foreach (var b in list) b.PrintInfo();

            Console.WriteLine("\nArrayList:");
            foreach (Book b in arrayList) b.PrintInfo();

            Console.WriteLine($"\nFound: {(found != null ? found.Title : "Not found")}");

            var tree = new BinaryTree<Book>();

            tree.Insert(new Book(10, "Book A", 2010, 100, 300));
            tree.Insert(new Book(11, "Book B", 2012, 80, 500));
            tree.Insert(new Book(12, "Book C", 2005, 150, 200));
            tree.Insert(new Book(13, "Book D", 2001, 60, 800));
            tree.Insert(new Book(14, "Book E", 2018, 200, 100));

            tree.PostOrderTraversal();

            Console.WriteLine("\nTree foreach (postorder):");
            foreach (var book in tree)
                book.PrintInfo();
        }
    }
}
