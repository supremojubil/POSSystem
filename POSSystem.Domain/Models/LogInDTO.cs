using BaseProject.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace POSSystem.Domain.Models {
    public class LogInDTO : BaseEntity, INotifyPropertyChanged {

        private string _userName;
        private string _password;
        [Required]
        public string Username {
            get { return _userName; }
            set {
                if (value != _userName) {
                    _userName = value;
                    OnPropertyChange(nameof(Username));
                }
            }
        }
        public string Password {
            get { return _password; }
            set {
                if (value != _password) {
                    _password = value;
                    OnPropertyChange(nameof(Password));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected virtual void OnPropertyChange(string property) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));
        }

        public override OperationResult Validate() {
            if (Error != null) {
                return OperationResult.UnsuccessfuleResult("Please enter username and password");
            }
            return OperationResult.SuccessResult;
        }
    }
}
