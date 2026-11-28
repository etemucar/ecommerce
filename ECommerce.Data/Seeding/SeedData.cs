using Microsoft.EntityFrameworkCore;
using ECommerce.Core.Seeding;
using ECommerce.Core.Model;

namespace ECommerce.Data.Seeding
{
    public static class DataSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Status>().HasData(InitialSeedData.Statuses);
            modelBuilder.Entity<BusinessInterType>().HasData(InitialSeedData.BusinessInterTypes);
            modelBuilder.Entity<Language>().HasData(InitialSeedData.Languages);
            modelBuilder.Entity<LocalizableFields>().HasData(InitialSeedData.LocalizableFields);
            modelBuilder.Entity<Currency>().HasData(InitialSeedData.Currencies);
            modelBuilder.Entity<PartyRoleType>().HasData(InitialSeedData.PartyRoleTypes);
        }
    }
}