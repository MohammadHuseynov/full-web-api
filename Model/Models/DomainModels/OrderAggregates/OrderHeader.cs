using Model.Models.DomainModels.PersonAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Models.Frameworks;

namespace Model.Models.DomainModels.OrderAggregates
{
    public class OrderHeader : IDbSetEntity
    {
        public Guid Id { get; set; }
        //public Guid SellerId { get; set; }
        //public Guid BuyerRef { get; set; }
        public Person Seller { get; set; }
        public Person Buyer { get; set; }
        //public List<OrderDetail>? OrderDetails { get; set; }
    }
}
