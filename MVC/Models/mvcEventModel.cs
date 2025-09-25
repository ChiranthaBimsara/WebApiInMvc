using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC.Models
{
    public class mvcEventModel
    {
        public int EventID { get; set; }

        [Required(ErrorMessage = "This field is required")]
        public string EventName { get; set; }
        public System.DateTime EventDate { get; set; }
        public string Location { get; set; }
        public decimal TicketPrice { get; set; }
        public int TotalTickets { get; set; }
        public int AvailableTickets { get; set; }
        public int PartnerID { get; set; }
    }
}