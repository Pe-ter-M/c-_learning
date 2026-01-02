namespace Book
{
    public class Book
    {
        private string _title;
        private string _author;

        private string _ISBN;

        private DateTime _publicationYear;
        private bool _isAvailable;

        public Book(string title, string author, string ISBN, DateTime publicationYear, bool isAvailable)
        {
            _title = title;
            _author = author;
            _ISBN = ISBN;
            _publicationYear = publicationYear;
            _isAvailable = isAvailable;
        }
    }
}