using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

using TARge25Shop.ApplicationServices.Services;
using TARge25Shop.Core.ServiceInterface;
using TARge25Shop.Data;

namespace LibraryTestTAR25
{
    public abstract class TestBase : IDisposable
    {
        protected IServiceProvider ServiceProvider { get; set; }

        protected TestBase()
        {
            var services = new ServiceCollection();

            SetupServices(services);

            ServiceProvider = services.BuildServiceProvider();
        }

        // Lisan vajalikud teenused.
        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IBookServices, BookServices>();
            services.AddScoped<ILoanServices, LoanServices>();
            services.AddScoped<IReaderServices, ReaderServices>();

            // Loon testimiseks andmebaasi.
            services.AddDbContext<TARge25ShopContext>(options =>
            {
                options.UseInMemoryDatabase(Guid.NewGuid().ToString());
            });
        }

        public void Dispose()
        {
            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        // Võtan vajaliku teenuse.
        protected T Svc<T>() where T : notnull
        {
            return ServiceProvider.GetRequiredService<T>();
        }
    }
}
