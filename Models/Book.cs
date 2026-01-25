namespace BattleOfBooks.Models
{
    public class Book
    {
        public string Title { get; set; } = string.Empty;
        public string Author { get; set; } = string.Empty;
        public List<Question> Questions { get; set; } = new List<Question>();

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }

        public void AddQuestion(Question question)
        {
            Questions.Add(question);
        }
    }
}
