using FreelancePlatform.DAL;
using FreelancePlatform.DAL.Repositories;
using System.Windows;

namespace FreelancePlatform.PL
{
    public partial class App : Application
    {
        public static UnitOfWork UnitOfWork { get; private set; }

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            var context = new FreelancePlatformDbContext();
            var unitOfWork = new UnitOfWork(context);
            
        }

        protected override void OnExit(ExitEventArgs e)
        {
            UnitOfWork?.Dispose();
            base.OnExit(e);
        }
    }
}