namespace demdem
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("OrderDetailss")]
    public partial class OrderDetailss
    {
        public int id { get; set; }

        public int? idOrder { get; set; }

        public int? idProduct { get; set; }

        public int? quantity { get; set; }

        public virtual Orderss Orderss { get; set; }

        public virtual Products Products { get; set; }
    }
}
