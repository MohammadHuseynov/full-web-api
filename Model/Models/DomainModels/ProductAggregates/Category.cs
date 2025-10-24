using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Models.Frameworks;

namespace Model.Models.DomainModels.ProductAggregates
{
    public class Category : IDbSetEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public List<Product>? Products { get; set; }
    }
}
