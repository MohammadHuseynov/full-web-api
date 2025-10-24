using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Models.Frameworks;

namespace Model.Models.DomainModels.PersonAggregates
{
    public class Person : IDbSetEntity
    {
        public Guid Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
    }
    public class User : IDbSetEntity
    {
        public Guid Id { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public List<Role> Roles { get; set; }
    }
    public class Role : IDbSetEntity
    {
        public Guid Id { get; set; } //State Property
        public string FName { get; set; } //State Property
        public string LName { get; set; } //State Property
        public List<User> Users { get; set; } //Navigation Property
    }
}
