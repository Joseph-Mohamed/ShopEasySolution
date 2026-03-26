using ShopEasy.Data;
using ShopEasy.Modles;

namespace ShopEasy.Services
{
    internal class CustomerProfileService
    {
        private readonly AppDbContext _context = new AppDbContext();

        public void UpdateProfile(int customerId, string address, string phone)
        {
            using var transaction = _context.Database.BeginTransaction();

           
                var customer = _context.Customers.Find(customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found!");
                    return;
                }

                customer.PhoneNumber = phone;

                var profile = _context.customerProfiles.FirstOrDefault(p => p.CustomerId == customerId);

                if (profile == null)
                {
                    profile = new CustomerProfile
                    {
                        CustomerId = customerId,
                        Address = address,
                        City = "Unknown"
                    };
                    _context.customerProfiles.Add(profile);
                }
                else
                {
                    profile.Address = address;
                }

                _context.SaveChanges();
                transaction.Commit();

                Console.WriteLine("\n[Success] Profile and Phone updated successfully!");
            
          
        }
    }
}