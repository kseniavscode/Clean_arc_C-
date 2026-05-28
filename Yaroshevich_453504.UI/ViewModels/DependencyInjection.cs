using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Yaroshevich_453504.UI.ViewModels
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterViewModel(this IServiceCollection service)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var ass = assembly.GetTypes().Where(x => x.IsClass && !x.IsAbstract && (x.IsSubclassOf(typeof(ObservableObject)) || x.IsSubclassOf(typeof(ObservableValidator)))).ToList();

            foreach (var type in ass)
            {
                service.AddTransient(type);
            }
            //service.AddTransient<AuthorsViewModel>();
            //service.AddTransient<BookDetailsViewModel>();
            //service.AddTransient<AddAuthorViewModel>();
            //service.AddTransient<AddBookViewModel>();
            //service.AddTransient<ChangeBookViewModel>();
            //service.AddTransient<BookItemViewModel>();
            return service;
        }
    }
}
