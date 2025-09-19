using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TOTO.Application.Command.User
{
    public class UpdateUserCommand:IRequest<bool>
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "نام و نام خانوادگی را وارد نمایید")]
        [MaxLength(100, ErrorMessage = "حداکثر طول نام و نام خانوادگی 100 کاراکتر است")]
        [Display(Name = "Fullname")]
        public required string Fullname { get; set; }
        [Required(ErrorMessage = "کدملی را وارد نمایید")]
        [MaxLength(12, ErrorMessage = "کدملی 12 کاراکتر است")]
        [Display(Name = "NationalCode")]
        public required string NationalCode { get; set; }
       

        [Required(ErrorMessage = "رمز را وارد نمایید")]
        [MaxLength(30, ErrorMessage = "رمز 30 کاراکتر است")]
        [Display(Name = "Password")]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[#$^+=!*()@%&]).{8,}$", ErrorMessage = "لطفا رمز پیچیده وارد نمایید")]
        public required string Password { get; set; }
    }
}
