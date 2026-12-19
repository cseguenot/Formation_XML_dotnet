using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Serializer
{
   public class Order
   {
      [XmlAttribute]
      public int OrderId { get; set; }
      [XmlIgnore]
      public Guid AddressId { get; set; }
      [XmlIgnore]
      public string CustomerId { get; set; } = string.Empty;
      [XmlAttribute]
      public int ShipperId { get; set; }
      [XmlAttribute(DataType = "date")]
      public DateTime OrderDate { get; set; }

      // Les propriétés nullables ne peuvent pas être sérialisées en tant qu'attributs
      [XmlElement(DataType = "date")]
      public DateTime? RequiredDate { get; set; }
      [XmlElement(DataType = "date")]
      public DateTime? ShippedDate { get; set; }
      public decimal? Freight { get; set; }

      public List<OrderDetail> Details { get; set; } = [];
   }

   public class OrderDetail
   {
      [XmlIgnore]
      public int OrderId { get; set; }
      [XmlAttribute]
      public int ProductId { get; set; }
      [XmlText]
      public string ProductName { get; set; } = string.Empty;
      [XmlAttribute]
      public decimal UnitPrice { get; set; }
      [XmlAttribute]
      public short Quantity { get; set; }
      [XmlAttribute]
      public double Discount { get; set; }
   }

}
