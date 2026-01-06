namespace Postolache_ElenaLab7
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(nameof(ShopPage), typeof(ShopPage));
        }
    }
}
