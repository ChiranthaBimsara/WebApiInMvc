using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC.Models
{
    public class mvcSellTicketModel
    {
        public int SellID { get; set; }
        public int TicketID { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public int EventID { get; set; }
        public int QuantitySold { get; set; }
        public System.DateTime SellDate { get; set; }
        public decimal TotalAmount { get; set; }
        [Required(ErrorMessage = "This field is required")]
        public string CustomerName { get; set; }
        public string CustomerEmail { get; set; }
        public string PaymentMethod { get; set; }


    }
}