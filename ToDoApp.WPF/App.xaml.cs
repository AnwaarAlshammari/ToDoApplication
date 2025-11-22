using System.Configuration;
using System.Data;
using System.Windows;
using ToDoApp.Data;

namespace ToDoApp.WPF
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ToDoListDbContext.Initialize("Server=localhost;Database=ToDoList;Trusted_Connection=True;TrustServerCertificate=True");

        }

    }
}
