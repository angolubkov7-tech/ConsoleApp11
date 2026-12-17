using System;

namespace Medvedev
{
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public string Publisher { get; set; }

        public Book(string title, string author, string publisher)
        {
            Title = title;
            Author = author;
            Publisher = publisher;
        }

        public override string ToString()
        {
            return $"{Title} | {Author} | {Publisher}";
        }
    }

    delegate int BookComparison(Book a, Book b);

    class BookContainer
    {
        private Book[] books;

        public BookContainer(Book[] books)
        {
            this.books = books;
        }

        public void Sort(BookComparison comparison)
        {
            for (int i = 0; i < books.Length - 1; i++)
            {
                for (int j = i + 1; j < books.Length; j++)
                {
                    if (comparison(books[i], books[j]) > 0)
                    {
                        Book temp = books[i];
                        books[i] = books[j];
                        books[j] = temp;
                    }
                }
            }
        }

        public void Print()
        {
            foreach (Book b in books)
                Console.WriteLine(b);
        }
    }

    class Program
    {
        static int CompareByTitle(Book a, Book b)
        {
            return string.Compare(a.Title, b.Title, StringComparison.OrdinalIgnoreCase);
        }

        static int CompareByAuthor(Book a, Book b)
        {
            return string.Compare(a.Author, b.Author, StringComparison.OrdinalIgnoreCase);
        }

        static int CompareByPublisher(Book a, Book b)
        {
            return string.Compare(a.Publisher, b.Publisher, StringComparison.OrdinalIgnoreCase);
        }

        public static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Book[] books = new Book[]
            {
                new Book("Война и мир", "Толстой", "Эксмо"),
                new Book("Преступление и наказание", "Достоевский", "АСТ"),
                new Book("Мастер и Маргарита", "Булгаков", "Азбука"),
                new Book("Анна Каренина", "Толстой", "Эксмо")
            };

            BookContainer container = new BookContainer(books);

            Console.WriteLine("=== Исходный список ===");
            container.Print();

            Console.WriteLine("\n=== Сортировка по названию ===");
            container.Sort(CompareByTitle);
            container.Print();

            Console.WriteLine("\n=== Сортировка по автору ===");
            container.Sort(CompareByAuthor);
            container.Print();

            Console.WriteLine("\n=== Сортировка по издательству ===");
            container.Sort(CompareByPublisher);
            container.Print();
        }
    }
}