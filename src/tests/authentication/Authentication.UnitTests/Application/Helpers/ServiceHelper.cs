namespace Authentication.UnitTests.Application.Helpers
{
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using System;
    using System.Collections.Generic;

    public static class ServiceHelper
    {
        public static RoleModel CreateTestRoleModel(Guid? id = null, string name = "TestRole", string code = "TESTROLE")
        {
            return new RoleModel
            {
                Id = id ?? Guid.NewGuid(),
                Name = name,
                Code = code,
                CreatedBy = "test@hexasystems.com",
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                RuleActions = new List<RuleActionModel>()
            };
        }

        public static Role CreateTestRole(Guid? id = null, string name = "TestRole", string code = "TESTROLE")
        {
            return new Role
            {
                Id = id ?? Guid.NewGuid(),
                Name = name,
                Code = code,
                NormalizedName = name.ToUpper(),
                CreatedBy = "test@hexasystems.com",
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                ConcurrencyStamp = Guid.NewGuid().ToString("D"),
                Users = new List<UserBO>(),
                RuleActions = new List<RuleAction>()
            };
        }

        public static UserBOModel CreateTestUserBOModel(Guid? id = null, string email = "test@hexasystems.com")
        {
            return new UserBOModel
            {
                Id = id ?? Guid.NewGuid(),
                Email = email,
                CreatedBy = "admin@hexasystems.com",
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                RoleId = Guid.NewGuid(),
                PersonModel = new PersonModel
                {
                    Id = Guid.NewGuid(),
                    Name = "Test",
                    LastName = "User",
                    NickName = "TestUser",
                    BiometricId = "123456789",
                    CreatedBy = "test@hexasystems.com",
                    CreatedAt = DateTime.UtcNow
                }
            };
        }

        public static UserBO CreateTestUserBO(Guid? id = null, string email = "test@hexasystems.com")
        {
            return new UserBO
            {
                Id = id ?? Guid.NewGuid(),
                Email = email,
                NormalizedEmail = email.ToUpper(),
                UserName = email,
                NormalizedUserName = email.ToUpper(),
                CreatedBy = "admin@hexasystems.com",
                CreatedAt = DateTime.UtcNow,
                IsActive = true,
                EmailConfirmed = true,
                ConcurrencyStamp = Guid.NewGuid().ToString("D"),
                SecurityStamp = Guid.NewGuid().ToString("D"),
                RoleId = Guid.NewGuid(),
                Person = new Person
                {
                    Id = Guid.NewGuid(),
                    Name = "Test",
                    LastName = "User",
                    NickName = "TestUser",
                    BiometricId = "123456789",
                    CreatedBy = "test@hexasystems.com",
                    CreatedAt = DateTime.UtcNow
                }
            };
        }

        public static PersonModel CreateTestPersonModel(Guid? id = null)
        {
            return new PersonModel
            {
                Id = id ?? Guid.NewGuid(),
                Name = "Test",
                LastName = "Person",
                NickName = "TestPerson",
                CreatedBy = "test@hexasystems.com",
                CreatedAt = DateTime.UtcNow
            };
        }

        public static Person CreateTestPerson(Guid? id = null)
        {
            return new Person
            {
                Id = id ?? Guid.NewGuid(),
                Name = "Test",
                LastName = "Person",
                NickName = "TestPerson",
                BiometricId = "123456789",
                CreatedBy = "test@hexasystems.com",
                CreatedAt = DateTime.UtcNow
            };
        }

        public static SettingModel CreateTestSettingModel(Guid? id = null)
        {
            return new SettingModel
            {
                Id = id ?? Guid.NewGuid(),
                AddressEmailServer = "test@example.com",
                PasswordEmailServer = "password",
                HostEmailServer = "smtp.example.com",
                PortEmailServer = 587,
                CreatedBy = "test@hexasystems.com",
                CreatedAt = DateTime.UtcNow
            };
        }

        public static Setting CreateTestSetting(Guid? id = null)
        {
            return new Setting
            {
                Id = id ?? Guid.NewGuid(),
                AddressEmailServer = "test@example.com",
                PasswordEmailServer = "password",
                HostEmailServer = "smtp.example.com",
                PortEmailServer = 587,
                CreatedBy = "test@hexasystems.com",
                CreatedAt = DateTime.UtcNow
            };
        }
    }
}
