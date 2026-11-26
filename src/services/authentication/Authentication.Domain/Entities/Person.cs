namespace Authentication.Domain.Entities
{
    using Core.Domain.Entities;

    /// <summary>
    /// Person entity.
    /// </summary>
    public class Person : BaseEntity
    {
        #region Constructor

        public Person()
        {
        }

        #endregion

        #region Variables

        /// <summary>
        /// Person BiometricID.
        /// </summary>
        public string? BiometricId { get; set; }

        /// <summary>
        /// Person Name.
        /// </summary>
        public string Name { get; set; } = default!;


        /// <summary>
        ///  Person LastName.
        /// </summary>
        public string LastName { get; set; } = default!;

        /// <summary>
        ///  Person NickName.
        /// </summary>
        public string? NickName { get; set; }

        /// <summary>
        ///  Person BirthDate.
        /// </summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>
        ///  Qualification
        /// </summary>
        public int? Qualification { get; set; }

        #endregion

        #region Relationships

        public virtual IEnumerable<UserApp>? UserApps { get; set; }

        public virtual IEnumerable<UserBO>? UserBO { get; set; }

        #endregion
    }
}
