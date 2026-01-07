namespace QuizSystem
{
    public class Category
    {
        public int CategoryID { get; }
        public string CategoryName { get; set; }
        public string CategoryDescription { get; set; }

        private static int nextId = 1;

        public Category()
        {
            CategoryID = nextId++;
        }

        public Category(string name, string description) : this()
        {
            CategoryName = name;
            CategoryDescription = description;
        }
    }
}
