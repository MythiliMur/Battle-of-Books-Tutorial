namespace BattleOfBooks.Models
{
    public class Question
    {
        public string Text { get; set; } = string.Empty;
        public string Answer { get; set; } = string.Empty;
        public List<string> MultipleChoiceOptions { get; set; } = new List<string>();
        public QuestionType Type { get; set; }

        public Question(string text, string answer, QuestionType type = QuestionType.OpenEnded)
        {
            Text = text;
            Answer = answer;
            Type = type;
        }
    }

    public enum QuestionType
    {
        OpenEnded,
        MultipleChoice
    }
}
