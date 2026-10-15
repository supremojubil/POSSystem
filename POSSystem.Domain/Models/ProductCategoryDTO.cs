using BaseProject.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class ProductCategoryDTO : BaseEntity {
        [Required]
        public string ProductCategory { get; set; }
        public override OperationResult Validate() {
            if (!string.IsNullOrEmpty(Error)) {
                return OperationResult.UnsuccessfuleResult(Error);
            }
            return OperationResult.SuccessResult;
        }
    }
}
