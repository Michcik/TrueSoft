using Microsoft.Extensions.DependencyInjection;


namespace TrueSoft
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            var serviceProvider = ServiceConfiguration.ConfigureServices();
            InitializeDatabase(serviceProvider);

            using var scope = serviceProvider.CreateScope();
            var view = scope.ServiceProvider.GetRequiredService<IProductListView>();
            var controller = scope.ServiceProvider.GetRequiredService<ProductController>();
            _ = controller.InitializeAsync();

            Application.Run((Form)view);
        }

        private static void InitializeDatabase(IServiceProvider serviceProvider)
        {
            try
            {
                var dbInit = serviceProvider.GetRequiredService<DatabaseInitializer>();
                dbInit.InitializeAsync().GetAwaiter().GetResult();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error:\n\n{ex.Message}\n\nMake sure to publish TrueSoft.Database project first!", 
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Environment.Exit(1);
            }
        }
    }
}
