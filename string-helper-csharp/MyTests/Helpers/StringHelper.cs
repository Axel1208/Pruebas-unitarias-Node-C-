namespace MyTests.Helpers
{
    public class StringHelper
    {
        public string Truncate(string text, int maxLength, string suffix = "...")
        {
            if (maxLength <= 0)
            {
                throw new ArgumentException("maxLength debe ser mayor que 0");
            }

            if (text.Length <= maxLength)
            {
                return text;
            }

            return text.Substring(0, maxLength) + suffix;
        }

        public string ToSlug(string text)
        {
            return text
                .ToLower()
                .Trim()
                .Replace(" ", "-");
        }

        public int CountWords(string text)
        {
            var clean = text.Trim();

            if (string.IsNullOrWhiteSpace(clean))
            {
                return 0;
            }

            return clean
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Length;
        }
    }
}