using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace VTS_Task.Models
{
    public class SaleInvoiceItem
    {
        public int Id { get; set; }
        public int SaleInvoiceId { get; set; }
        public virtual SaleInvoice SaleInvoice { get; set; }

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Discount { get; set; }
    }
}