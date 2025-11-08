namespace SimpleMDB.shared
{
    public class Actor
    {
        public int Id { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public string Bio { get; set; }
        public float Rating { get; set; }

        public Actor(int id, string firstname, string lastname, string bio, float rating)
        {
            Id = id;
            Firstname = firstname;
            Lastname = lastname;
            Bio = bio;
            Rating = rating;
        }
    
        public override string ToString()
        {
            return $"Actor[Id={Id}, Firstname={Firstname}, Lastname={Lastname}, Bio={Bio}, Rating={Rating}]"; 
        }
    }
}
