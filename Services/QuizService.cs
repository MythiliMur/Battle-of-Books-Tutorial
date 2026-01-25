using BattleOfBooks.Models;

namespace BattleOfBooks.Services
{
    public class QuizService
    {
        private List<Book> books;
        private Random random;
        private int correctAnswers;
        private int totalQuestions;

        public QuizService(List<Book> books)
        {
            this.books = books;
            this.random = new Random();
            this.correctAnswers = 0;
            this.totalQuestions = 0;
        }

        public void StartQuiz(int numberOfQuestions)
        {
            if (books.Count == 0 || !books.Any(b => b.Questions.Count > 0))
            {
                Console.WriteLine("No books with questions available!");
                return;
            }

            Console.WriteLine("\n=== Battle of Books Quiz ===\n");

            for (int i = 0; i < numberOfQuestions; i++)
            {
                var question = GetRandomQuestion();
                if (question == null)
                {
                    Console.WriteLine("No more questions available!");
                    break;
                }

                AskQuestion(question, i + 1);
            }

            DisplayResults();
        }

        private Question? GetRandomQuestion()
        {
            var booksWithQuestions = books.Where(b => b.Questions.Count > 0).ToList();
            if (booksWithQuestions.Count == 0)
                return null;

            var randomBook = booksWithQuestions[random.Next(booksWithQuestions.Count)];
            var randomQuestion = randomBook.Questions[random.Next(randomBook.Questions.Count)];

            return randomQuestion;
        }

        private void AskQuestion(Question question, int questionNumber)
        {
            totalQuestions++;
            Console.WriteLine($"\nQuestion {questionNumber}:");
            Console.WriteLine(question.Text);

            if (question.Type == QuestionType.MultipleChoice && question.MultipleChoiceOptions.Count > 0)
            {
                Console.WriteLine("\nOptions:");
                for (int i = 0; i < question.MultipleChoiceOptions.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {question.MultipleChoiceOptions[i]}");
                }
            }

            Console.Write("\nYour answer: ");
            string? userAnswer = Console.ReadLine()?.Trim();

            if (IsCorrectAnswer(userAnswer, question.Answer))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("✓ Correct!");
                Console.ResetColor();
                correctAnswers++;
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"✗ Incorrect. The correct answer is: {question.Answer}");
                Console.ResetColor();
            }
        }

        private bool IsCorrectAnswer(string? userAnswer, string correctAnswer)
        {
            if (string.IsNullOrWhiteSpace(userAnswer))
                return false;

            return userAnswer.Equals(correctAnswer, StringComparison.OrdinalIgnoreCase);
        }

        private void DisplayResults()
        {
            Console.WriteLine("\n" + new string('=', 40));
            Console.WriteLine("QUIZ RESULTS");
            Console.WriteLine(new string('=', 40));
            Console.WriteLine($"Correct Answers: {correctAnswers}");
            Console.WriteLine($"Total Questions: {totalQuestions}");
            
            double percentage = totalQuestions > 0 ? (double)correctAnswers / totalQuestions * 100 : 0;
            Console.WriteLine($"Score: {percentage:F1}%");
            
            if (percentage >= 90)
                Console.WriteLine("Outstanding! You're a Battle of Books champion! 🏆");
            else if (percentage >= 70)
                Console.WriteLine("Great job! Keep practicing! 👍");
            else if (percentage >= 50)
                Console.WriteLine("Good effort! Review the books and try again! 📚");
            else
                Console.WriteLine("Keep studying! You'll get better with practice! 💪");
            
            Console.WriteLine(new string('=', 40));
        }

        public void DisplayBookList()
        {
            Console.WriteLine("\n=== Available Books ===\n");
            for (int i = 0; i < books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. \"{books[i].Title}\" by {books[i].Author}");
                Console.WriteLine($"   Questions available: {books[i].Questions.Count}");
            }
        }
    }
}
