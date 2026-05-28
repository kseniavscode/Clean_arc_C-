using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Yaroshevich_453504.UI.Pages
{
    public static class DependencyInjection
    {
        public static IServiceCollection RegisterPages(this IServiceCollection services)
        {
            var assembly = Assembly.GetExecutingAssembly();

            var ass = assembly.GetTypes().Where(x => x.IsClass && !x.IsAbstract && (x.IsSubclassOf(typeof(ContentPage)))).ToList();

            foreach (var type in ass)
            {
                services.AddTransient(type);
            }

            //services.AddTransient<Authors>();
            //services.AddTransient<BookDetails>();
            //services.AddTransient<AddAuthor>();
            //services.AddTransient<AddBook>();
            //services.AddTransient<ChangeBookPage>();
            return services;
        }
    }
}
