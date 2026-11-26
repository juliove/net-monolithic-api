namespace Authentication.Infrastructure.Persistence
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Authentication.Domain.Entities;
    using DataContext;
    using Microsoft.AspNetCore.Identity;
    using Action = Domain.Entities.Action;

    public static class AuthenticationSeed
    {
        static private List<Action> _actionsList = new List<Action>();
        static private List<Rule> _ruleList = new List<Rule>();
        static private List<RuleAction> _ruleActionList = new List<RuleAction>();
        static private Role _role = new Role();
        static private Setting _setting = new Setting();

        #region Start seed

        public static async Task<bool> SeedAsync(ContextDB context, IPasswordHasher<UserBO> passwordHasher)
        {
            var connection = await context.Database.CanConnectAsync();

            if (connection)
            {
                if (!context.Action.Any())
                {
                    _actionsList = _actionSeedData();

                    foreach (var action in _actionsList)
                    {
                        context.Add(action);
                        await context.SaveChangesAsync();
                    }
                }

                if (!context.Rule.Any())
                {
                    _ruleList = _rulesSeedData();

                    foreach (var Rule in _ruleList)
                    {
                        context.Add(Rule);
                        await context.SaveChangesAsync();
                    }
                }

                if (!context.Set<Role>().Any())
                {
                    _role = _roleSeedData(context);
                    context.Add(_role);
                    await context.SaveChangesAsync();
                }

                if (!context.Set<UserBO>().Any())
                {
                    var userBO = _userSeedData(passwordHasher, context);
                    context.Add(userBO);
                    await context.SaveChangesAsync();
                }

                if (!context.Setting.Any())
                {
                    _setting = SettingSeedData();
                    context.Add(_setting);
                    await context.SaveChangesAsync();
                }

                return true;
            }

            return false;
        }

        #endregion

        #region Methods

        private static List<Action> _actionSeedData()
        {
            return new List<Action>
                {
                    new Action
                    {
                        Code = "CREATE",
                        Name = "Create",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    },
                    new Action
                    {
                        Code = "READ",
                        Name = "Read",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    },
                    new Action
                    {
                        Code = "UPDATE",
                        Name = "Update",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    },
                    new Action
                    {
                        Code = "DELETE",
                        Name = "Delete",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    },
                    new Action
                    {
                        Code = "NA",
                        Name = "NA",
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    }
                };
        }

        private static List<Rule> _rulesSeedData()
        {
            return new List<Rule>
                {
                    new Rule
                    {
                        Code = "Home",
                        Name = "Home",
                        Module = "Home",
                        Url = "/home",
                        Parent = null,
                        Level = 0,
                        Order = 1,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null,
                        Icon = "bx:home-circle"
                    },

                    new Rule
                    {
                        Code = "Security",
                        Name = "Security",
                        Module = "Security",
                        Url = "/security/",
                        Parent = null,
                        Level = 0,
                        Order = 2,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null,
                        Icon = "bx:bx-lock"
                    },

                    new Rule
                    {
                        Code = "Role",
                        Name = "Role",
                        Module = "Role",
                        Url = "/role",
                        Parent = "Security",
                        Level = 1,
                        Order = 1,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null,
                        Icon = "bx:sitemap"
                    },

                    new Rule
                    {
                        Code = "User",
                        Name = "User",
                        Module = "User",
                        Url = "/user",
                        Parent = "Security",
                        Level = 1,
                        Order = 2,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null,
                        Icon = "bx:user"
                    },

                    new Rule
                    {
                        Code = "Setting",
                        Name = "Setting",
                        Module = "Setting",
                        Url = "/setting",
                        Parent = null,
                        Level = 0,
                        Order = 3,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null,
                        Icon = "bx:bx-cog"
                    },
                };
        }

        private static List<RuleAction> _ruleActionSeedData()
        {
            var ruleActions = new List<RuleAction>();

            foreach (var item in _ruleList)
            {
                if (item.Code.Contains("Setting"))
                {
                    ruleActions.Add(new RuleAction
                    {
                        Id = Guid.NewGuid(),
                        ActionId = _actionsList.Where(c => c.Code == "UPDATE").First().Id,
                        RuleId = item.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    });
                }
                else if (item.Code.Contains("Home"))
                {
                    ruleActions.Add(new RuleAction
                    {
                        Id = Guid.NewGuid(),
                        ActionId = _actionsList.Where(c => c.Code == "READ").First().Id,
                        RuleId = item.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    });
                }
                else if (item.Code.Contains("Security"))
                {
                    ruleActions.Add(new RuleAction
                    {
                        Id = Guid.NewGuid(),
                        ActionId = _actionsList.Where(c => c.Code == "NA").First().Id,
                        RuleId = item.Id,
                        CreatedAt = DateTime.UtcNow,
                        CreatedBy = "test@hexasystems.com",
                        UpdatedAt = null,
                        UpdatedBy = null
                    });
                }
                else if (item.Code.Contains("Role") || item.Code.Contains("User"))
                {
                    foreach (var action in _actionsList.Where(c => c.Code != "NA"))
                    {
                        ruleActions.Add(new RuleAction
                        {
                            Id = Guid.NewGuid(),
                            ActionId = action.Id,
                            RuleId = item.Id,
                            CreatedAt = DateTime.UtcNow,
                            CreatedBy = "test@hexasystems.com",
                            UpdatedAt = null,
                            UpdatedBy = null
                        });
                    }
                }
            }

            return ruleActions;
        }

        private static Role _roleSeedData(ContextDB context)
        {
            var role = new Role
            {
                Id = Guid.NewGuid(),
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
                Name = "Admin",
                Code = "ADMIN",
                NormalizedName = "test@hexasystems.com".ToUpper(),
                IsActive = true,
                ConcurrencyStamp = Guid.NewGuid().ToString("D")

            };
            _ruleActionList = _ruleActionSeedData();
            var arar = _ruleActionList;
            role.RuleActions = new List<RuleAction>();
            foreach (var item in arar)
            {
                role.RuleActions.Add(item);
            };

            return role;
        }

        private static UserBO _userSeedData(IPasswordHasher<UserBO> passwordHasher, ContextDB context)
        {
            UserBO user = new UserBO
            {
                Id = Guid.NewGuid(),
                AccessFailedCount = 3,
                ConcurrencyStamp = Guid.NewGuid().ToString("D"),
                IsActive = true,
                EmailConfirmed = true,
                Email = "test@Hexasystems.com",
                NormalizedEmail = "test@Hexasystems.com".ToUpper(),
                NormalizedUserName = "test@Hexasystems.com".ToUpper(),
                //PhoneNumber = "+1(305)677.9720",
                PhoneNumberConfirmed = true,
                SecurityStamp = Guid.NewGuid().ToString("D"),
                UserName = "test@Hexasystems.com",
                Person = new Person
                {
                    Id = Guid.NewGuid(),
                    BiometricId = "123456789",
                    Name = "Hexa",
                    LastName = "Systems",
                    NickName = "Hexa80",
                    CreatedBy = "test@Hexasystems.com",
                    CreatedAt = DateTime.UtcNow,
                },
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow,
                RoleId = _role.Id
            };
            user.PasswordHash = passwordHasher.HashPassword(user, "Hexa2106*");

            return user;
        }

        private static Setting SettingSeedData()
        {
            Setting setting = new Setting
            {
                Id = Guid.NewGuid(),
                AddressEmailServer = "testhexasystems@gmail.com",
                PasswordEmailServer = "zxtjsmgkxtukvury",
                HostEmailServer = "smtp.gmail.com",
                PortEmailServer = 587,
                CreatedBy = "test@Hexasystems.com",
                CreatedAt = DateTime.UtcNow
            };

            return setting;
        }


        #endregion
    }
}