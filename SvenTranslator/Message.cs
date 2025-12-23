namespace SvenTranslator
{
    public class Message
    {
        public string? Lang { get; set; }
        public string Sender { get; set; }
        public string Text { get; set; }

        public Message(string sender, string text)
        {
            Sender = sender;
            Text = text;
        }
        public override string ToString()
            => $"{Sender}: {Text}";
    }
}
