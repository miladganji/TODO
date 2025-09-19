using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities;

namespace TOTO.Application.Command.TODO
{
    public class CreateToDoCommand:IRequest<bool>
    {
        [Required(ErrorMessage = "عنوان را وارد نمایید")]
        [MaxLength(100, ErrorMessage = "حداکثر طول عنوان 100 کاراکتر است")]
        [Display(Name = "Title")]


        public  string Title { get; set; }

        [Required(ErrorMessage = "توضیحات را وارد نمایید")]
        [MaxLength(200, ErrorMessage = "حداکثر طول توضیحات 200 کاراکتر است")]
        [Display(Name = "Description")]
        public  string Description { get; set; }
        public  ToDoStatus Status { get; set; }
    }
}
