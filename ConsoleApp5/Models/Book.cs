namespace ConsoleApp5
{
    public class Book
    {
        // Q1: private field -> only accessible inside the Book class itself
        private string password = "secret";

        // Q2: internal field -> accessible anywhere in the same assembly (project),
        
        internal int copiesInStock = 5;

        // Q3: public field -> accessible from anywhere
        public string Title;

        // Q4: public property of type Genre
        public Genre Genre { get; set; }

      
        public string GetPasswordFromInsideClass()
        {
            return password; 
        }
    }
}
