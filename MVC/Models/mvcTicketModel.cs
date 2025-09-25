using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC.Models
{
    public class mvcTicketModel
    {
        public int TicketID { get; set; }
        public int EventID { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string TicketType { get; set; }
        public Nullable<decimal> Price { get; set; }
        public Nullable<int> Quantity { get; set; }
        public Nullable<int> AvailableQuantity { get; set; }
    }
}