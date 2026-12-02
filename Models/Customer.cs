namespace MovieApplication.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public bool IsSubscribed { get; set; }
        
        
        public Guid? MembershiptypeID { get; set; }
        public Membershipstype? Membershipstype { get; set; }
        public  ICollection<Movie>Movies { get; set; } = new List<Movie>();
    }
}
