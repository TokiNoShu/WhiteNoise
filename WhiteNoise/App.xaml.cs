using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using System.Configuration;
using System.Data;
using System.Windows;
using WhiteNoise.Model;

namespace WhiteNoise
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            DatabaseFacade facade = new(new ModelContext());
            facade.EnsureCreated();
        }
        private void Application_Startup(object sender, StartupEventArgs e)
        {
            int savedUserId = WhiteNoise.Properties.Settings.Default.UserId;
            if (savedUserId > 0)
            {
                try
                {
                    using (var db = new ModelContext())
                    {
                        var user = db.Users.Find(savedUserId);
                        if (user != null)
                        {
                            Session.CurrentUser = user;
                        }
                        else
                        {
                            WhiteNoise.Properties.Settings.Default.UserId = 0;
                            WhiteNoise.Properties.Settings.Default.Save();
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Ошибка загрузки пользователя: {ex.Message}");
                }
            }
        }

    }
}
