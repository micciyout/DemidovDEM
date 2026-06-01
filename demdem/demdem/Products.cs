namespace demdem
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Products
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Products()
        {
            OrderDetailss = new HashSet<OrderDetailss>();
        }

        public int id { get; set; }

        [StringLength(50)]
        public string article { get; set; }

        public int? idProductName { get; set; }

        [StringLength(50)]
        public string measurementUnit { get; set; }

        public double? price { get; set; }

        public int? idProvider { get; set; }

        public int? idProducer { get; set; }

        public int? idCategory { get; set; }

        public double? discount { get; set; }

        public int? quantity { get; set; }

        [StringLength(200)]
        public string description { get; set; }

        [StringLength(50)]
        public string photo { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetailss> OrderDetailss { get; set; }

        public virtual Producers Producers { get; set; }

        public virtual ProductCategories ProductCategories { get; set; }

        public virtual ProductNamess ProductNamess { get; set; }

        public virtual Providers Providers { get; set; }
    }
}
