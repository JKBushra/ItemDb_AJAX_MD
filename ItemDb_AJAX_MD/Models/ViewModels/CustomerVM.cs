using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ItemDb_AJAX_MD.Models.ViewModels
{
    public class CustomerVM
    {
        public int CustomerId { get; set; }
        [Required, StringLength(50, ErrorMessage = "Customer name is required!!"), Display(Name = "Customer Name")]
        public string CustomerName { get; set; }
        [Required(ErrorMessage = "Birth date is required"), Display(Name = "Birth Date"), Column(TypeName = "date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime BirthDate { get; set; }
        public int Age { get; set; }
        public string Picture { get; set; }
        public HttpPostedFileBase PictureFile { get; set; }

        public bool MaritalStatus { get; set; }

        public List<int> ItemList { get; set; } = new List<int>();
    }
}