using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TOTO.Domain.Entities.Base;

namespace TOTO.Domain.Entities
{
    public class User:BaseEntity
    {
        [Required(ErrorMessage = "نام و نام خانوادگی را وارد نمایید")]
        [MaxLength(100, ErrorMessage = "حداکثر طول نام و نام خانوادگی 100 کاراکتر است")]
        [Display(Name = "Fullname")]
        public required string Fullname { get; set; }
        [Required(ErrorMessage = "کدملی را وارد نمایید")]
        [MaxLength(12, ErrorMessage = "کدملی 12 کاراکتر است")]
        [Display(Name = "NationalCode")]
        public required string NationalCode { get; set; }
        [Required(ErrorMessage = "نام کاربری را وارد نمایید")]
        [MaxLength(20, ErrorMessage = "نام کاربری 20 کاراکتر است")]
        [Display(Name = "UserName")]
        public required string UserName { get; set; }

        [Required(ErrorMessage = "رمز را وارد نمایید")]
        [MaxLength(30, ErrorMessage = "رمز 30 کاراکتر است")]
        [Display(Name = "Password")]
        [RegularExpression("^(?=.*[a-z])(?=.*[A-Z])(?=.*\\d)(?=.*[#$^+=!*()@%&]).{8,}$",ErrorMessage ="لطفا رمز پیچیده وارد نمایید")]
        public required string Password { get; set; }
        public ICollection<ToDo>? ToDos { get; set; }
    }
}
