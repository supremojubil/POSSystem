using BaseProject.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class UserDTOPassword : BaseEntity {
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        //
        [Required]
        public string OldPassword { get; set; }
        [Required]
        public string ConfirmPassword { get; set; }

        public override OperationResult Validate() {
            if (Error != null)
                return OperationResult.UnsuccessfuleResult(Error);
            if (Password != ConfirmPassword)
                return OperationResult.UnsuccessfuleResult("Password mismatch!");
            return OperationResult.SuccessResult;
        }
        public bool CheckOldPassword(string oldPassword) {
            return oldPassword == OldPassword;
        }
    }
}
