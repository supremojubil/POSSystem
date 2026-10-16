using BaseProject.BaseClass;
using BaseProject.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class ProductDTO : BaseEntity {
        public int ProductCode { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string? UnitOfMeasure { get; set; }
        [Required]
        public string? ProductCategory { get; set; }
        [Required]
        public decimal? RetailPrice { get; set; }
        public decimal? AveCost { get; set; }
        public string Status => BaseConstants.ACTIVE_STATUS;
        public DateTime DateCreated => DateTime.Now;
        public string CreatedBy => BaseConstants.USERNAME;
        public DateTime? DateUpdated { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? DateCancelled { get; set; }
        public string? CancelledBy { get; set; }
        public string? CancelRemarks { get; set; }
        public override OperationResult Validate() {
            if (!string.IsNullOrEmpty(Error)) {
                return OperationResult.UnsuccessfuleResult(Error);
            }
            if (RetailPrice == 0) {
                return OperationResult.UnsuccessfuleResult("Retail Price must be greater than 0.");
            }
            return OperationResult.SuccessResult;
        }
    }
}
