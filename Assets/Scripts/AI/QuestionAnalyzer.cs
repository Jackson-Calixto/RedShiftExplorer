namespace RedShift.AI
{
    public enum QuestionQuality
    {
        Vague,
        Moderate,
        Specific
    }

    public static class QuestionAnalyzer
    {
        public static QuestionQuality Evaluate(string question)
        {
            if (string.IsNullOrWhiteSpace(question))
                return QuestionQuality.Vague;

            string q = question.ToLower().Trim();
            int wordCount = q.Split(' ', System.StringSplitOptions.RemoveEmptyEntries).Length;

            bool hasContext = q.Contains("red shift") || q.Contains("scanner") || q.Contains("espectral")
                || q.Contains("minera") || q.Contains("material") || q.Contains("depósito")
                || q.Contains("raro") || q.Contains("pureza") || q.Contains("assinatura");

            bool hasSpecifics = q.Contains("como") || q.Contains("por que") || q.Contains("qual")
                || q.Contains("onde") || q.Contains("quando") || q.Contains("nível");

            if (wordCount >= 8 && hasContext && hasSpecifics)
                return QuestionQuality.Specific;

            if (wordCount >= 4 && hasContext)
                return QuestionQuality.Moderate;

            return QuestionQuality.Vague;
        }
    }
}
