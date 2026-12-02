
using MovieApplication.Data;
using MovieApplication.Models;

namespace MovieApplication.Services
{
    public class CustomerService
    {
        private readonly ApplicationDbContext _context;

        // Constructeur
        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Récupérer les clients abonnés avec une réduction supérieure à 10 %
        public List<Customer> GetSubscribedCustomerWithDiscount()
        {
            return _context.Customers
                .Where(c => c.IsSubscribed == true
                    && c.Membershipstype.DiscountRate > 10)
                .ToList();
        }
    }
}
