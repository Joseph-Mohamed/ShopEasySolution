using Microsoft.EntityFrameworkCore;
using ShopEasy.Data;
using ShopEasy.Modles;

namespace ShopEasy.Services
{
    internal class CustomerService
    {
        private readonly AppDbContext _context;

        public CustomerService()
        {
            _context = new AppDbContext();
        }

        public void RegisterCustomer(string fullName, string email, string phone, string address, string city, string nationalId)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                var customer = new Customer { FullName = fullName, Email = email, PhoneNumber = phone };
                _context.Customers.Add(customer);
                _context.SaveChanges();

                var profile = new CustomerProfile
                {
                    CustomerId = customer.CustomerId,
                    Address = address,
                    City = city,
                    NationalId = nationalId,
                    PostalCode = "11511"
                };

                _context.customerProfiles.Add(profile);
                _context.SaveChanges();
                transaction.Commit();
                Console.WriteLine("Done! Customer and Profile registered successfully.");
            }
            catch (Exception ex)
            {
                transaction.Rollback();
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public void ViewCustomerProfile(int id)
        {
            var customer = _context.Customers
                .Include(c => c.CustomerProfile)
                .Include(c => c.Orders)
                .SingleOrDefault(c => c.CustomerId == id);

            if (customer == null)
            {
                Console.WriteLine("Customer not found.");
                return;
            }

            Console.WriteLine($"Name: {customer.FullName}, Email: {customer.Email}");
        }

        public void UpdateCustomerAddress(int customerId, string newAddress)
        {
            var customer = _context.Customers.Find(customerId);
            if (customer == null) return;

            _context.Entry(customer).Reference(c => c.CustomerProfile).Load();

            if (customer.CustomerProfile == null)
            {
                customer.CustomerProfile = new CustomerProfile { Address = newAddress };
            }
            else
            {
                customer.CustomerProfile.Address = newAddress;
            }

            _context.SaveChanges();
            Console.WriteLine("Address updated successfully.");
        }
    }
}