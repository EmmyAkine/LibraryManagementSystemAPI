namespace LibraryManagementSystemAPI.Models {
    public class Book {
        public int Id { get; set; }
        public string Title { get; set; } = ""; 
        public string Author { get; set; } = "";
        public string ISBN { get; set; } = "";
        public int CopiesAvailable { get; set; }
        public int TimesBorrowed { get; set; }
    }
}
