namespace Day6.Models
{
    public class Event
    {
        public int id { get; set; }
        public string? title { get; set; }

        public List<Registration>? Registrations { get; set; }



    }
}
