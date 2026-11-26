namespace Authentication.Infrastructure.Repositories
{
    using Authentication.Domain.Entities;
    using Authentication.Domain.IRepositories;
    using Authentication.Infrastructure.Persistence;
    using DataContext;
    using Microsoft.EntityFrameworkCore;
    using System.ComponentModel.DataAnnotations;

    public class PersonRepository : Repository<Person>, IPersonRepository
    {
        #region Variables

        private readonly ContextDB _context;
        private readonly DbSet<Person> _entities;

        #endregion

        #region Constructor
        public PersonRepository(ContextDB context) : base(context)
        {
            _context = context;
            _entities = _context.Set<Person>();
        }

        #endregion

        #region Methods

        /// <summary>
        /// Get users by pages.
        /// </summary>
        /// <param name="pageSize">Page Size.</param>
        /// <param name="pageIndex">Page Index.</param>
        /// <param name="filter">the filter to search.</param>
        /// <returns>Users list according to the page.</returns>
        public async Task<IEnumerable<Person>> GetPaginated(int pageSize, int pageIndex, string filter)
        {
            try
            {

                return await _entities.AsQueryable<Person>()
                      .Where(c => (c.Name.ToLower().Contains(filter.ToLower()) ||
                                   c.LastName.ToLower().Contains(filter.ToLower()) ||
                                   c.NickName!.ToLower().Contains(filter.ToLower()))
                                  )
                      .OrderBy(c => c.Name)
                      .Skip(pageSize * pageIndex)
                      .Take(pageSize)
                      .Select(p=> new Person {
                          Id = p.Id,
                          Name = p.Name,
                          LastName = p.LastName,
                          NickName = p.NickName,
                          BirthDate = p.BirthDate,
                          CreatedAt = p.CreatedAt,
                          CreatedBy = p.CreatedBy,
                          UpdatedAt = p.UpdatedAt,
                          UpdatedBy = p.UpdatedBy,
                          BiometricId = p.BiometricId,
                          UserApps = p.UserApps!.Select (ua => new UserApp
                          {
                              UserName = ua.UserName,
                              Email = ua.Email,
                              Phone1 = ua.Phone1,
                              Phone2 = ua.Phone2,
                              PersonId = ua.PersonId,
                              Person = new Person
                              {
                                  Id = ua.Person!.Id,
                                  Name = ua.Person.Name,
                                  LastName = ua.Person.LastName,
                                  NickName = ua.Person.NickName,
                                  BirthDate = ua.Person.BirthDate,
                                  CreatedAt = ua.Person.CreatedAt,
                                  CreatedBy = ua.Person.CreatedBy,
                                  UpdatedAt = ua.Person.UpdatedAt,
                                  UpdatedBy = ua.Person.UpdatedBy

                              },
                              Id = ua.Id,
                              CreatedAt = ua.CreatedAt,
                              CreatedBy = ua.CreatedBy,
                              Status = ua.Status
                          })
                      })
                      .AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        /// <summary>
        /// Get a Person according your identification.
        /// </summary>
        /// <param name="identification">Person BiometricId.</param>
        /// <returns>A Person.</returns>
        public async Task<Person?> GetByBiometricId(string biometricId)
        {
            try
            {
                var entity = await _entities.Where(p => p.BiometricId == biometricId).FirstOrDefaultAsync();
                return entity;
            }
            catch (Exception ex)
            {
                throw new ValidationException(ex.Message);
            }
        }

        #endregion
    }
}
