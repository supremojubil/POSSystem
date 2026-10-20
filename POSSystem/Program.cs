using BaseProject.BaseClass;
using Microsoft.Extensions.DependencyInjection;
using POSSystem.Domain;
using POSSystem.Domain.Models;
using POSSystem.Domain.Repositories;
using POSSystem.Domain.Services;
using POSSystem.Forms;

namespace POSSystem
{
    internal static class Program {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main() {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            // Initialize dependency injection.
            var services = new ServiceCollection();

            RegisterServices(services);
            using (var serviceProvider = services.BuildServiceProvider()) {
                // Initialize application connection settings.
                var publicConnection = serviceProvider.GetRequiredService<PublicConnection>();
                if (string.IsNullOrWhiteSpace(publicConnection.APIBaseUrl)) {
                    MessageBox.Show("The API URL has not been configured.", "Connection Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                // Display the login form before opening the main form.
                var formLayer = serviceProvider.GetRequiredService<FormLayer>();
                if (!formLayer.UserLogin()) {
                    return;
                }
                // Open the main application after successful login.
                var mainForm = serviceProvider.GetRequiredService<FrmMainNew>();
                Application.Run(mainForm);
            }
        }
        /// <summary>
        /// Registers application forms, repositories, and services.
        /// </summary>
        private static void RegisterServices(IServiceCollection services) {
            // HTTP client for communicating with POSSystem.API.
            services.AddHttpClient();

            // Application connection settings.
            services.AddSingleton<PublicConnection>();

            // Services.
            services.AddTransient<IConnectivityServices, ConnectivityService>();

            //Mapper
            // Mapper
            services.AddAutoMapper(
                cfg => { },
                typeof(MappingProfile)
            );
            // Repositories.
            services.AddTransient<IUserRepo, UserRepo>();
            services.AddTransient<IUnitOfMeasureRepo, UnitOfMeasureRepo>();
            services.AddTransient<IProductCategoryRepo, ProductCategoryRepo>();
            services.AddTransient<IWarehouseListRepo, WarehouseListRepo>();
            services.AddTransient<IProductRepo, ProductRepo>();

            // Forms.
            services.AddTransient<FrmUserLogin>();
            services.AddTransient<FrmMainNew>();
            services.AddTransient<ManageUser>();
            services.AddTransient<FrmUnitOfMeasureList>();
            services.AddTransient<ManageUnitOfMeasure>();
            services.AddTransient<FrmProductList>();
            services.AddTransient<ManageProduct>();
            services.AddTransient<FrmProductCategoryList>();
            services.AddTransient<ManageProductCategory>();
            services.AddTransient<FrmUserList>();
            services.AddTransient<ManageWarehouseList>();
            services.AddTransient<FrmWarehouseList>();

            // Application form coordinator.
            services.AddTransient<FormLayer>();
        }
    }
}