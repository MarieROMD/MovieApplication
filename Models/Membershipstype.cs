namespace MovieApplication.Models
{
    public class Membershipstype
    {


        public Guid Id { get; set; }
        public string Name { get; set; }
        public int DiscountRate { get; set; }
        public int DurationInMonths { get; set; }


        public ICollection<Customer> Customers { get; set; } = new List<Customer>();




    }
}
