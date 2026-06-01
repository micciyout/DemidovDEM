namespace demdem
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Orderss")]
    public partial class Orderss
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public Orderss()
        {
            OrderDetailss = new HashSet<OrderDetailss>();
        }

        public int id { get; set; }

        public DateTime? orderDate { get; set; }

        public DateTime? deliveryDate { get; set; }

        public int? idPickUpPoint { get; set; }

        public int? idUser { get; set; }

        public int? receiveCode { get; set; }

        public int? idOrderStatus { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<OrderDetailss> OrderDetailss { get; set; }

        public virtual OrderStatuses OrderStatuses { get; set; }

        public virtual PickUpPoints PickUpPoints { get; set; }

        public virtual Users Users { get; set; }
    }
}
