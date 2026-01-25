using BattleOfBooks.Models;
using BattleOfBooks.Services;

namespace BattleOfBooks
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("╔════════════════════════════════════════╗");
            Console.WriteLine("║   Welcome to Battle of Books Trainer   ║");
            Console.WriteLine("╚════════════════════════════════════════╝");

            // Load sample books
            var books = LoadSampleBooks();

            var quizService = new QuizService(books);

            while (true)
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1. View Book List");
                Console.WriteLine("2. Start Quiz");
                Console.WriteLine("3. Add New Book");
                Console.WriteLine("4. Add Question to Book");
                Console.WriteLine("5. Exit");
                Console.Write("\nSelect an option: ");

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        quizService.DisplayBookList();
                        break;
                    case "2":
                        StartQuizMenu(quizService);
                        break;
                    case "3":
                        AddNewBook(books);
                        break;
                    case "4":
                        AddQuestionToBook(books);
                        break;
                    case "5":
                        Console.WriteLine("\nThank you for using Battle of Books Trainer! Keep reading! 📚");
                        return;
                    default:
                        Console.WriteLine("\nInvalid option. Please try again.");
                        break;
                }
            }
        }

        static List<Book> LoadSampleBooks()
        {
            var books = new List<Book>();

            // Sample Book 1: Harry Potter and the Sorcerer's Stone
            var book1 = new Book("Harry Potter and the Sorcerer's Stone", "J.K. Rowling");
            book1.AddQuestion(new Question("What is the name of Harry Potter's owl?", "Hedwig"));
            book1.AddQuestion(new Question("What house is Harry sorted into at Hogwarts?", "Gryffindor"));
            book1.AddQuestion(new Question("Who is the headmaster of Hogwarts?", "Dumbledore"));
            book1.AddQuestion(new Question("What is hidden in the school that Voldemort wants?", "Sorcerer's Stone"));
            books.Add(book1);

            // Sample Book 2: Charlotte's Web
            var book2 = new Book("Charlotte's Web", "E.B. White");
            book2.AddQuestion(new Question("What is the name of the pig in Charlotte's Web?", "Wilbur"));
            book2.AddQuestion(new Question("What type of animal is Charlotte?", "Spider"));
            book2.AddQuestion(new Question("What word does Charlotte first write in her web?", "Terrific"));
            book2.AddQuestion(new Question("What is the name of the rat in the story?", "Templeton"));
            books.Add(book2);

            // Sample Book 3: Wonder
            var book3 = new Book("Wonder", "R.J. Palacio");
            book3.AddQuestion(new Question("What is the main character's full name?", "August Pullman"));
            book3.AddQuestion(new Question("What condition does Auggie have?", "Facial deformity"));
            book3.AddQuestion(new Question("What is the name of Auggie's dog?", "Daisy"));
            book3.AddQuestion(new Question("What school does Auggie attend?", "Beecher Prep"));
            books.Add(book3);

            // Sample Book 4: The Lightning Thief
            var book4 = new Book("The Lightning Thief", "Rick Riordan");
            book4.AddQuestion(new Question("Who is Percy Jackson's father?", "Poseidon"));
            book4.AddQuestion(new Question("What was stolen from Zeus?", "Lightning bolt"));
            book4.AddQuestion(new Question("What is Grover?", "Satyr"));
            book4.AddQuestion(new Question("Who is the daughter of Athena?", "Annabeth"));
            books.Add(book4);

            return books;
        }

        static void StartQuizMenu(QuizService quizService)
        {
            Console.Write("\nHow many questions would you like to answer? ");
            if (int.TryParse(Console.ReadLine(), out int numQuestions) && numQuestions > 0)
            {
                quizService.StartQuiz(numQuestions);
            }
            else
            {
                Console.WriteLine("Invalid number. Please enter a positive number.");
            }
        }

        static void AddNewBook(List<Book> books)
        {
            Console.Write("\nEnter book title: ");
            string? title = Console.ReadLine();
            
            Console.Write("Enter author name: ");
            string? author = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(title) && !string.IsNullOrWhiteSpace(author))
            {
                var newBook = new Book(title, author);
                books.Add(newBook);
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✓ Book \"{title}\" by {author} has been added!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("\nInvalid input. Book not added.");
            }
        }

        static void AddQuestionToBook(List<Book> books)
        {
            if (books.Count == 0)
            {
                Console.WriteLine("\nNo books available. Please add a book first.");
                return;
            }

            Console.WriteLine("\nSelect a book:");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {books[i].Title}");
            }

            Console.Write("\nEnter book number: ");
            if (int.TryParse(Console.ReadLine(), out int bookIndex) && bookIndex > 0 && bookIndex <= books.Count)
            {
                var selectedBook = books[bookIndex - 1];

                Console.Write("\nEnter question: ");
                string? questionText = Console.ReadLine();

                Console.Write("Enter answer: ");
                string? answer = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(questionText) && !string.IsNullOrWhiteSpace(answer))
                {
                    var question = new Question(questionText, answer);
                    selectedBook.AddQuestion(question);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✓ Question added to \"{selectedBook.Title}\"!");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine("\nInvalid input. Question not added.");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid book number.");
            }
        }
    }
}
