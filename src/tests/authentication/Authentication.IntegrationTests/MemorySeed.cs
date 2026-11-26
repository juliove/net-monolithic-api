namespace Authentication.IntegrationTests
{
    using Authentication.Domain.Entities;
    using Authentication.IntegrationTests.Data;
    using DataContext;
    using Microsoft.AspNetCore.Identity;

    public static class MemorySeed
    {
        public static async Task<bool> Seed(ContextDB context, IPasswordHasher<UserBO> passwordHasher)
        {
            bool created = context.Database.EnsureCreated();
            if (!created) return false;

            var adminRole = TestData.AdminRole;
            context.Add(adminRole);

            context.AddRange(TestData.Role3, TestData.Role4,
                             TestData.Role5, TestData.Role6, TestData.Role7, TestData.Role8,
                             TestData.Role9, TestData.Role10, TestData.Role11, TestData.Role12);

            var adminUser = TestData.AdminUser;
            adminUser.RoleId = adminRole.Id;
            adminUser.PasswordHash = passwordHasher.HashPassword(adminUser, "Hexa2106*");
            context.Add(adminUser);

            var user1 = TestData.User1;
            user1.PasswordHash = passwordHasher.HashPassword(user1, "Password1234");
            context.Add(user1);

            var user2 = TestData.User2;
            user2.PasswordHash = passwordHasher.HashPassword(user2, "Password1234");
            context.Add(user2);

            var user3 = TestData.User3;
            user3.PasswordHash = passwordHasher.HashPassword(user3, "Password1234");
            context.Add(user3);

            var user4 = TestData.User4;
            user4.PasswordHash = passwordHasher.HashPassword(user4, "Password1234");
            context.Add(user4);

            var user5 = TestData.User5;
            user5.PasswordHash = passwordHasher.HashPassword(user5, "Password1234");
            context.Add(user5);

            var user6 = TestData.User6;
            user6.PasswordHash = passwordHasher.HashPassword(user6, "Password1234");
            context.Add(user6);

            context.Add(TestData.Setting);

            await context.SaveChangesAsync();

            return true;
        }
    }
}
