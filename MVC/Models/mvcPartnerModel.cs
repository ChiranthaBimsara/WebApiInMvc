using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace MVC.Models
{
    public class mvcPartnerModel
    {
        public int PartnerID { get; set; }

        [Required(ErrorMessage = "This field is required")]

        public string Name { get; set; }
        
        public string Email { get; set; }
        public string ContactNumber { get; set; }
    }
}