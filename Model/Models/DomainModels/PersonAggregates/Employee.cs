using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Models.Frameworks;

namespace Model.Models.DomainModels.PersonAggregates
{
    public class Employee : IDbSetEntity
    {
        public Guid Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BirthDate { get; set; }
        public string Address { get; set; }
        public int EmployeeId { get; set; }
        public string Title { get; set; }
        public int Salary { get; set; }
    }
}
