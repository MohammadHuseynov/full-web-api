using Model.Models.DomainModels.ProductAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Models.Frameworks;

namespace Model.Models.DomainModels.OrderAggregates
{
    public class OrderDetail : IDbSetEntity
    {
        public Guid? OrderHeaderId { get; set; }
        public Guid? ProductId { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
        public OrderHeader? OrderHeader { get; set; }
        public Product? Product { get; set; }
    }
}
