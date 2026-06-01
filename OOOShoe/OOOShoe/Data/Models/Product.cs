namespace OOOShoe.Data
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Product
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Product()
        {
            OrderDetails = new HashSet<OrderDetail>();
        }

        public int ProductId { get; set; }

        [StringLength(100)]
        public string Article { get; set; }

        [StringLength(255)]
        public string Title { get; set; }

        [StringLength(10)]
        public string Unist { get; set; }

        public double? Price { get; set; }

        public int? SupplierId { get; set; }

        public int? ManufacturerId { get; set; }

        public int? CategoryId { get; set; }

        public int? Discount { get; set; }

        public int? Quantity { get; set; }

        [StringLength(255)]
        public string Description { get; set; }

        [StringLength(255)]
        public string Photo { get; set; }

        [DatabaseGenerated(DatabaseGeneratedOption.Computed)]
        public double? DiscountPrice { get; set; }

        public virtual Category Category { get; set; }

        public virtual Manufacturer Manufacturer { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetail> OrderDetails { get; set; }

        public virtual Supplier Supplier { get; set; }
    }
}
