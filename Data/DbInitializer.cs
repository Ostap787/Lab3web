using Lab1Web.Models;

namespace Lab1Web.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Перевірка, чи є записи
            if (context.Clients.Any())
                return;

            var clients = new Client[]
            {
                new Client { FirstName = "Ostap", LastName = "Ivanets", Email = "ostap@example.com", Phone = "+380123456789", DateOfBirth = new DateTime(2000,1,1) },
                new Client { FirstName = "Anna", LastName = "Petrenko", Email = "anna@example.com", Phone = "+380987654321", DateOfBirth = new DateTime(1995,5,5) }
            };
            context.Clients.AddRange(clients);

            var tours = new Tour[]
            {
                new Tour { Name="Paris Trip", Country="France", City="Paris", DurationDays=7, Price=1200, Description="Exciting trip to Paris" },
                new Tour { Name="Rome Adventure", Country="Italy", City="Rome", DurationDays=5, Price=900, Description="Historic Rome tour" }
            };
            context.Tours.AddRange(tours);

            context.SaveChanges();
        }
    }
}
