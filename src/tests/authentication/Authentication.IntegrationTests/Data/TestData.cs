namespace Authentication.IntegrationTests.Data
{
    using Authentication.Application.Models;
    using Authentication.Domain.Entities;
    using Microsoft.AspNetCore.Identity;
    using System;
    using System.Collections.Generic;

    public static class TestData
    {
        #region GUIDs

        public static readonly Guid AdminUserId = Guid.Parse("dbc0c664-0d10-4781-bfaf-1f3ae82fad4f");
        public static readonly Guid AdminPersonId = Guid.NewGuid();

        public static readonly Guid RoleId3 = Guid.Parse("dc44771b-6541-4f70-9e1a-d8a282a894be");
        public static readonly Guid RoleId4 = Guid.Parse("1c8d8fa8-0fa3-474b-b204-840a0fe5eb2f");
        public static readonly Guid RoleId5 = Guid.Parse("47d4402b-96d5-483a-b2a6-5bf2e5ec6947");
        public static readonly Guid RoleId6 = Guid.Parse("69c64e79-1efa-4717-81fd-3179a745f10a");
        public static readonly Guid RoleId7 = Guid.Parse("eb0f54dc-b78e-4e2f-8c3f-5a647e3435bd");
        public static readonly Guid RoleId8 = Guid.Parse("b07e5f9f-0231-436b-8bb1-6fe2199b5a9c");
        public static readonly Guid RoleId9 = Guid.Parse("d0078e9c-3f74-4e3e-b17a-73801708ac47");
        public static readonly Guid RoleId10 = Guid.Parse("eb2812be-2e25-4e4e-893f-0586c9833451");
        public static readonly Guid RoleId11 = Guid.Parse("4e6de650-a436-481a-b8fe-edee3c0b889d");
        public static readonly Guid RoleId12 = Guid.Parse("35b8a5dc-3c53-48dd-af85-fa8339eab7bf");
        public static readonly Guid RoleCreateId = Guid.Parse("1a166791-a95f-4f8d-a564-2d9889b662bb");
        public static readonly Guid RoleServiceInsertId = Guid.Parse("9940d5bc-21e3-4c3c-b572-e9b3d90479e6");

        public static readonly Guid UserId1 = Guid.Parse("77c8a408-30d7-4a87-9298-0b0c83bd5430");
        public static readonly Guid UserId2 = Guid.Parse("e50990ac-1434-4c59-b258-47a7da33bf82");
        public static readonly Guid UserId3 = Guid.Parse("8914fc1e-9f40-478c-8802-ec2c1eda6b00");
        public static readonly Guid UserId4 = Guid.Parse("33f4c634-921d-43c4-be75-b597caf29c4b");
        public static readonly Guid UserId5 = Guid.Parse("846bfa95-3277-45dd-a233-d990ae744c2b");
        public static readonly Guid UserId6 = Guid.Parse("1fdc4475-6efe-46a3-8bc3-25a8e3a763ed");
        public static readonly Guid UserServiceInsertId = Guid.Parse("46f122da-1a9e-4c3b-bf58-387f28ad2280");
        public static readonly Guid UserPresentationInsertId = Guid.Parse("1a166791-a95f-4f8d-a564-2d9889b662bb");

        public static readonly Guid PersonId1 = Guid.Parse("4013c57c-74af-4464-90ab-20021fcf4be1");
        public static readonly Guid PersonId2 = Guid.Parse("ec1983e3-69b8-4cc4-bdf8-e9c7c9a4fde0");
        public static readonly Guid PersonId3 = Guid.Parse("29a49198-dc6c-4518-9be8-1e0f4889ecfb");
        public static readonly Guid PersonId4 = Guid.Parse("d6eed103-032c-4366-bfa2-606c30d41d4a");
        public static readonly Guid PersonId5 = Guid.Parse("213a4ec0-7c46-4c26-b9cb-25b440ac4142");
        public static readonly Guid PersonId6 = Guid.Parse("58e5293d-527c-4105-8573-cc0da977f56c");
        public static readonly Guid PersonServiceInsertId = Guid.Parse("029d872c-2d5c-4573-9c30-38c47f88b307");
        public static readonly Guid PersonPresentationInsertId = Guid.Parse("f939b5e8-72ac-43a4-b3ec-c5ceb4feed3e");

        #endregion

        #region Roles

        public static Role AdminRole => new()
        {
            Id = Guid.NewGuid(),
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Admin",
            Code = "ADMIN",
            NormalizedName = "Admin".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            RuleActions = new List<RuleAction>()
        };

        public static Role Role3 => new()
        {
            Id = RoleId3,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role3",
            Code = "ROLE3",
            NormalizedName = "role3".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            RuleActions = new List<RuleAction>()
        };

        public static Role Role4 => new()
        {
            Id = RoleId4,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role4",
            Code = "ROLE4",
            NormalizedName = "role4".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            RuleActions = new List<RuleAction>()
        };

        public static Role Role5 => new()
        {
            Id = RoleId5,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role5",
            Code = "ROLE5",
            NormalizedName = "role5".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        public static Role Role6 => new()
        {
            Id = RoleId6,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role6",
            Code = "ROLE6",
            NormalizedName = "role6".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        public static Role Role7 => new()
        {
            Id = RoleId7,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role7",
            Code = "ROLE7",
            NormalizedName = "role7".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        public static Role Role8 => new()
        {
            Id = RoleId8,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role8",
            Code = "ROLE8",
            NormalizedName = "role8".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        public static Role Role9 => new()
        {
            Id = RoleId9,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role9",
            Code = "ROLE9",
            NormalizedName = "role9".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        public static Role Role10 => new()
        {
            Id = RoleId10,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role10",
            Code = "ROLE10",
            NormalizedName = "role10".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        public static Role Role11 => new()
        {
            Id = RoleId11,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role11",
            Code = "ROLE11",
            NormalizedName = "role11".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        public static Role Role12 => new()
        {
            Id = RoleId12,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Name = "Role12",
            Code = "ROLE12",
            NormalizedName = "role12".ToUpper(),
            IsActive = true,
            ConcurrencyStamp = Guid.NewGuid().ToString("D")
        };

        #endregion

        #region Users

        public static UserBO AdminUser => new()
        {
            Id = AdminUserId,
            AccessFailedCount = 3,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            IsActive = true,
            EmailConfirmed = true,
            Email = "test@Hexasystems.com",
            NormalizedEmail = "test@Hexasystems.com".ToUpper(),
            NormalizedUserName = "test@Hexasystems.com".ToUpper(),
            PhoneNumberConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("D"),
            UserName = "test@Hexasystems.com",
            Person = new Person
            {
                Id = AdminPersonId,
                BiometricId = "123456789",
                Name = "Hexa",
                LastName = "Systems",
                NickName = "Hexa80",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = AdminRole.Id
        };

        public static UserBO User1 => new()
        {
            Id = UserId1,
            AccessFailedCount = 3,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            IsActive = true,
            EmailConfirmed = true,
            Email = "user1@Hexasystems.com",
            NormalizedEmail = "user1@Hexasystems.com".ToUpper(),
            NormalizedUserName = "user1@Hexasystems.com".ToUpper(),
            PhoneNumberConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("D"),
            UserName = "user1@Hexasystems.com",
            Person = new Person
            {
                Id = PersonId1,
                BiometricId = "11000000",
                Name = "User1",
                LastName = "Systems",
                NickName = "User180",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId3
        };

        public static UserBO User2 => new()
        {
            Id = UserId2,
            AccessFailedCount = 3,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            IsActive = true,
            EmailConfirmed = true,
            Email = "user2@Hexasystems.com",
            NormalizedEmail = "user2@Hexasystems.com".ToUpper(),
            NormalizedUserName = "user2@Hexasystems.com".ToUpper(),
            PhoneNumberConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("D"),
            UserName = "user2@Hexasystems.com",
            Person = new Person
            {
                Id = PersonId2,
                BiometricId = "12000000",
                Name = "User2",
                LastName = "Systems",
                NickName = "User280",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId4
        };

        public static UserBO User3 => new()
        {
            Id = UserId3,
            AccessFailedCount = 3,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            IsActive = true,
            EmailConfirmed = true,
            Email = "user3@Hexasystems.com",
            NormalizedEmail = "user3@Hexasystems.com".ToUpper(),
            NormalizedUserName = "user3@Hexasystems.com".ToUpper(),
            PhoneNumberConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("D"),
            UserName = "user3@Hexasystems.com",
            Person = new Person
            {
                Id = PersonId3,
                BiometricId = "13000000",
                Name = "User3",
                LastName = "Systems",
                NickName = "User380",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId7
        };

        public static UserBO User4 => new()
        {
            Id = UserId4,
            AccessFailedCount = 3,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            IsActive = true,
            EmailConfirmed = true,
            Email = "user4@Hexasystems.com",
            NormalizedEmail = "user4@Hexasystems.com".ToUpper(),
            NormalizedUserName = "user4@Hexasystems.com".ToUpper(),
            PhoneNumberConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("D"),
            UserName = "user4@Hexasystems.com",
            Person = new Person
            {
                Id = PersonId4,
                BiometricId = "14000000",
                Name = "User4",
                LastName = "Systems",
                NickName = "User480",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId8
        };

        public static UserBO User5 => new()
        {
            Id = UserId5,
            AccessFailedCount = 3,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            IsActive = true,
            EmailConfirmed = true,
            Email = "user5@Hexasystems.com",
            NormalizedEmail = "user5@Hexasystems.com".ToUpper(),
            NormalizedUserName = "user5@Hexasystems.com".ToUpper(),
            PhoneNumberConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("D"),
            UserName = "user5@Hexasystems.com",
            Person = new Person
            {
                Id = PersonId5,
                BiometricId = "15000000",
                Name = "User5",
                LastName = "Systems",
                NickName = "User580",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId9
        };

        public static UserBO User6 => new()
        {
            Id = UserId6,
            AccessFailedCount = 3,
            ConcurrencyStamp = Guid.NewGuid().ToString("D"),
            IsActive = true,
            EmailConfirmed = true,
            Email = "user6@Hexasystems.com",
            NormalizedEmail = "user6@Hexasystems.com".ToUpper(),
            NormalizedUserName = "user6@Hexasystems.com".ToUpper(),
            PhoneNumberConfirmed = true,
            SecurityStamp = Guid.NewGuid().ToString("D"),
            UserName = "user6@Hexasystems.com",
            Person = new Person
            {
                Id = PersonId6,
                BiometricId = "16000000",
                Name = "User6",
                LastName = "Systems",
                NickName = "User680",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId10
        };

        #endregion

        #region Settings

        public static Setting Setting => new()
        {
            Id = Guid.NewGuid(),
            AddressEmailServer = "testhexasystems@gmail.com",
            PasswordEmailServer = "zxtjsmgkxtukvury",
            HostEmailServer = "smtp.gmail.com",
            PortEmailServer = 587,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
        };

        #endregion

        #region Insert Models

        public static RoleModel CreateRolePresentationModel => new()
        {
            Id = RoleCreateId,
            IsActive = true,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Code = "ROLEPR",
            Name = "RolePr",
            RuleActions = new List<RuleActionModel>()
        };

        public static RoleModel CreateRoleServiceModel => new()
        {
            Id = RoleServiceInsertId,
            IsActive = true,
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            Code = "ROLEAP",
            Name = "RoleAp",
            RuleActions = new List<RuleActionModel>()
        };

        public static UserBOModel CreateUserServiceModel => new()
        {
            Id = UserServiceInsertId,
            IsActive = true,
            Email = "userap@Hexasystems.com",
            PersonModel = new PersonModel
            {
                Id = PersonServiceInsertId,
                BiometricId = "20000000",
                Name = "Userap",
                LastName = "Userap",
                NickName = "Userap80",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId7
        };

        public static UserBOModel CreateUserPresentationModel => new()
        {
            Id = UserPresentationInsertId,
            IsActive = true,
            Email = "user7@Hexasystems.com",
            PersonModel = new PersonModel
            {
                Id = PersonPresentationInsertId,
                BiometricId = "17000000",
                Name = "user7",
                LastName = "Systems",
                NickName = "user780",
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
            },
            CreatedBy = "test@Hexasystems.com",
            CreatedAt = DateTime.UtcNow,
            RoleId = RoleId11
        };

        #endregion
    }
}
