namespace EdzesNaplo
{
    public partial class AppShell : Shell
    {
        public AppShell(MainPage mainpage)
        {
            InitializeComponent();
            var mainTab = new ShellContent
            {
                Title = "Main",
                Content = mainpage
            };
            Items.Add(mainTab);

            Routing.RegisterRoute("AddPage", typeof(AddPage));
            Routing.RegisterRoute(nameof(StatPage), typeof(StatPage));
        }
    }
}
