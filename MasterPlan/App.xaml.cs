using MasterPlan.Infrastructure.Services;
using MasterPlan.View.Pgs;
using MasterPlan.View.UserControls;
using MasterPlan.View.Wnds;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace MasterPlan
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var serviceCollection = new ServiceCollection();
            ConfigureServices(serviceCollection);
            _serviceProvider = serviceCollection.BuildServiceProvider();

            var workingWnd = _serviceProvider.GetRequiredService<WorkingWnd>();
            workingWnd.Show();
        }

        private void ConfigureServices(IServiceCollection services)
        {
            services.AddSingleton<Models.MasterPlanBaseEntities>();
            services.AddSingleton<FrameNavigationService>();

            // Регистрация страниц
            services.AddTransient<OrdersListPg>();
            services.AddTransient<MastersListPg>();

            // ViewModels
            services.AddSingleton<ViewModels.WorkingWndViewModel>(provider =>
                new ViewModels.WorkingWndViewModel(
                    provider.GetRequiredService<FrameNavigationService>(),
                    provider.GetRequiredService<OrdersListPg>(),
                    provider.GetRequiredService<MastersListPg>()));

            services.AddTransient<ViewModels.OrderCardViewModel>(provider =>
                new ViewModels.OrderCardViewModel(provider.GetRequiredService<FrameNavigationService>()));

            // Окно
            services.AddSingleton<WorkingWnd>(provider =>
            {
                var viewModel = provider.GetRequiredService<ViewModels.WorkingWndViewModel>();
                var navigationService = provider.GetRequiredService<FrameNavigationService>();
                var window = new WorkingWnd(viewModel);
                navigationService.Initialize(window.WorkingSpace); // Метод Initialize в FrameNavigationService
                return window;
            });
            
            services.AddTransient<LongOrderCard>(provider =>
            {
                var viewModel = provider.GetRequiredService<ViewModels.OrderCardViewModel>();
                return new LongOrderCard(viewModel);
            });
        }
    }
}