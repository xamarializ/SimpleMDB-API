namespace SimpleMDB.shared
{
    public class Movie
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Year { get; set; }
        public string Description { get; set; }
        public float Rating { get; set; }

        public Movie(int id, string title, string year, string description, float rating)
        {
            Id = id;
            Title = title;
            Year = year;
            Description = description;
            Rating = rating;
        }

        public override string ToString()
        {
            return $"Movie[Id={Id}, Title={Title}, Year={Year}, Description={Description}, Rating={Rating}]";
        }
    }
}
