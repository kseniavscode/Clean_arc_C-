using System;
using System.Collections.Generic;
using System.Text;
using Yaroshevich.FileAccess.Abstractions;
using Yaroshevich.FileAccess.Services;

namespace Yaroshevich.FileAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddFileAccess(this IServiceCollection services)
        {
            services.AddSingleton<IFileService, FileService>();
            return services;
        }
    }
}
