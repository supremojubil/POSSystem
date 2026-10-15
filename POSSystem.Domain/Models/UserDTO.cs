using BaseProject.BaseClass;
using BaseProject.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class UserDTO : BaseEntity {
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string RetypePassword { get; set; }
        [Required]
        public string UserLevel { get; set; }
        public string Status => BaseConstants.ACTIVE_STATUS;
        public DateTime DateCreated { get; set; } = DateTime.Now;
        public string CreatedBy { get; set; } = BaseConstants.USERNAME ?? "";
        public override OperationResult Validate() {
            if (!string.IsNullOrWhiteSpace(Error)) {
                return OperationResult.UnsuccessfuleResult(Error);
            }
            if (Password != RetypePassword) {
                return OperationResult.UnsuccessfuleResult("Password mismatch!");
            }
            return OperationResult.SuccessResult;
        }
    }
}
