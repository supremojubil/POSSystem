using AutoMapper;
using BaseProject.BaseClass;
using BaseProject.Forms;
using BaseProject.Infrastructure;
using POSSystem.Domain;
using POSSystem.Domain.GetModels;
using POSSystem.Domain.Models;
using POSSystem.Domain.Repositories;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace POSSystem.Forms {
    public partial class ManageProduct : BaseMaintainFormAsync {
        private readonly IProductRepo _repo;
        private readonly IUnitOfMeasureRepo _uRepo;
        private readonly IProductCategoryRepo _pRepo;
        private readonly IMapper _mapper;
        ProductDTO myDTO = new ProductDTO();
        public long m_ProductCode;
        public ManageProduct(IProductRepo repo, IUnitOfMeasureRepo uRepo, IProductCategoryRepo pRepo, IMapper mapper) {
            _repo = repo;
            _uRepo = uRepo;
            _pRepo = pRepo;
            _mapper = mapper;
            InitializeComponent();
        }

        protected override async Task OnLoadAdd() {
            productDTOBindingSource.DataSource = myDTO;
            descriptionTextBox.Focus();
        }

        protected override async Task<bool> OnSaveAdd() {
            var result = await _repo.SaveData(myDTO, "Product");
            return result != null;
        }

        protected override async Task<bool> OnSaveUpdate() {
            var result = await _repo.UpdateData(myDTO, "Product");
            if (result == default(GetProductDTO)) {
                return false;
            }
            return true;
        }

        private async void ManageProduct_Load(object sender, EventArgs e) {
            var unitList = await _uRepo.GetAllAsync();
            var productCategoryList = await _pRepo.GetAllAsync();

            Utilities.SetComboSource(unitOfMeasurecmb, unitList, "UnitOfMeasure", "UnitOfMeasure");
            Utilities.SetComboSource(productCategorycmb, productCategoryList, "ProductCategory", "ProductCategory");
            switch (FormMode) {
                case Form_Mode.Add:
                    break;
                case Form_Mode.Update:
                    var tbl = await _repo.GetByIdAsync(m_ProductCode);
                    _mapper.Map(tbl, myDTO);
                    break;
                default:
                    new CCommonMessages().FormModeNotSupported(this);
                    break;
            }
            productDTOBindingSource.DataSource = myDTO;
        }
    }
}
