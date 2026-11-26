namespace Authentication.Infrastructure.Repositories
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Linq;
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using DataContext;
    using Microsoft.EntityFrameworkCore;

    /// <summary>
    /// Repopstory class to mobile users.
    /// </summary>
    public class UserAppRepository : Repository<UserApp>, IUserAppRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<UserApp> _entities;

        #endregion

        #region Constructor
        public UserAppRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<UserApp>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get a user including Person.
        /// </summary>
        /// <param name="id">User identifier.</param>
        /// <returns>A User.</returns>
        public override async Task<UserApp> Get(Guid id)
        {
            try
            {
                var entity = await _entities.Where(p => p.Id == id)
                                   .Include(c => c.Person)
                                   .FirstOrDefaultAsync();
                if (entity is null)
                    throw new ArgumentNullException(nameof(entity));
                return entity;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Verify if exist user's name.
        /// </summary>
        /// <param name="userName">User name to search.</param>
        /// <returns>True if user is already exists.</returns>
        public async Task<bool> GetByUserName(string userName)
        {
            try
            {
                var user = await _entities.Where(p => (p.UserName!.ToUpper().Equals(userName.ToUpper())))
                                 .FirstOrDefaultAsync();
                if (user is null)
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Verify if exist user's email.
        /// </summary>
        /// <param name="userEmail">User email to search</param>
        /// <returns>True if user is already exists.</returns>
        public async Task<bool> GetByEmail(string userEmail)
        {
            try
            {
                var userEntity = await _entities.Where(p => (p.Email!.ToUpper().Equals(userEmail.ToUpper())))
                                       .FirstOrDefaultAsync();
                if (userEntity is null)
                    return false;
                return true;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        public async Task<UserApp?> GetLoginByEmailAsync(string userEmail)
        {
            return await _entities.Where(p => p.NormalizedEmail!.Equals(userEmail.ToUpper()))
                                  .Include(c => c.Person)
                                  .FirstOrDefaultAsync();
        }

        /// <summary>
        /// Get users by pages.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="pageIndex">Page Index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Users list according to the page.</returns>
        public async Task<IEnumerable<UserApp>> GetPaginated(int pageSize, int pageIndex, string filter, string person, string company)
        {
            try
            {
                Guid personId;
                Guid.TryParse(person, out personId);

                return await _entities.AsQueryable<UserApp>()
                    .Where(c => ((c.Person!.Name.ToLower().Contains(filter.ToLower()) ||
                                   c.Person.LastName.ToLower().Contains(filter.ToLower()) ||
                                   c.Email!.ToLower().Contains(filter.ToLower())) && personId != Guid.Empty ? c.PersonId == personId : c.PersonId == c.PersonId))
                            .OrderBy(c => c.UserName)
                            .Skip(pageSize * pageIndex)
                            .Take(pageSize)
                            .Select(p => new UserApp
                            {
                                UserName = p.UserName,
                                Email = p.Email,
                                Phone1 = p.Phone1,
                                Phone2 = p.Phone2,
                                UserType = p.UserType,
                                PersonId = p.PersonId,
                                Person = new Person
                                {
                                    Id = p.Person!.Id,
                                    Name = p.Person.Name,
                                    LastName = p.Person.LastName,
                                    NickName = p.Person.NickName,
                                    BirthDate = p.Person.BirthDate,
                                    CreatedAt = p.Person.CreatedAt,
                                    CreatedBy = p.Person.CreatedBy,
                                    UpdatedAt = p.Person.UpdatedAt,
                                    UpdatedBy = p.Person.UpdatedBy

                                },
                                Id = p.Id,
                                CreatedAt = p.CreatedAt,
                                CreatedBy = p.CreatedBy,
                                Status = p.Status,


                            }).AsNoTracking().
                            ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Get users by filter and page.
        /// </summary>
        /// <param name="pageSize">Page size.</param>
        /// <param name="pageIndex">Page index.</param>
        /// <param name="filter">Filters to search(FirstName, LastName and UserName).</param>
        /// <returns>Users list according to the page and filter.</returns>
        public async Task<IEnumerable<UserApp>> GetAllFilter(int pageSize, int pageIndex, string filter)
        {
            try
            {
                return await _entities.Where(c => (c.Person!.Name.ToLower().Contains(filter.ToLower()) ||
                                                 c.Person.LastName.ToLower().Contains(filter.ToLower()) ||
                                                 c.UserName!.ToLower().Contains(filter.
                                                 ToLower())))
                                    .OrderBy(c => c.UserName)
                                    .Skip(pageSize * pageIndex)
                                    .Take(pageSize)
                                    .AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion
    }
}
