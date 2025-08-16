namespace tdd_oop_inheritance.CSharp.Main
{
    public class Author
    {
        public string Name { get; }
        public string ContactInfo { get; }
        public string Website { get; }

        public Author(string name, string contactInfo, string website)
        {
            Name = name;
            ContactInfo = contactInfo;
            Website = website;
        }
    }
}