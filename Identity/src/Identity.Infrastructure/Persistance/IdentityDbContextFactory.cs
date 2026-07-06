// using Microsoft.EntityFrameworkCore;
// using Microsoft.EntityFrameworkCore.Design;
// using Microsoft.Extensions.Configuration;

// namespace Identity.Infrastructure.Persistence;

// public sealed class IdentityDbContextFactory : IDesignTimeDbContextFactory<IdentityDbContext>
// {
//     public IdentityDbContext CreateDbContext(string[] args)
//     {
//         var configuration = new ConfigurationBuilder()
//             .SetBasePath(Directory.GetCurrentDirectory())
//             .AddJsonFile("../Identity.Host/appsettings.json", optional: false)
//             .AddJsonFile("../Identity.Host/appsettings.Development.json", optional: true)
//             .Build();

//         var connectionString = configuration.GetConnectionString("IdentityDb")
//             ?? throw new InvalidOperationException("Connection string 'IdentityDb' not found.");

//         var optionsBuilder = new DbContextOptionsBuilder<IdentityDbContext>();

//         optionsBuilder.UseSqlServer(connectionString);

//         return new IdentityDbContext(optionsBuilder.Options);
//     }
// }