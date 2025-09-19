using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities.Base;

namespace TOTO.Domain.Entities
{
    public class ToDo:BaseEntity
    {
        [Required(ErrorMessage ="عنوان را وارد نمایید")]
        [MaxLength(100,ErrorMessage = "حداکثر طول عنوان 100 کاراکتر است")]
        [Display(Name ="Title")]


        public required string  Title { get; set; }

        [Required(ErrorMessage = "توضیحات را وارد نمایید")]
        [MaxLength(200, ErrorMessage = "حداکثر طول توضیحات 200 کاراکتر است")]
        [Display(Name = "Description")]
        public required string  Description { get; set; }
        public required ToDoStatus Status { get; set; }
        
    }

    public enum ToDoStatus
    { 
    Active,Done,Close
    }
}
