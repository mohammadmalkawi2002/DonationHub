using DonationHub.Application.Common.Behaviours;
using DonationHub.Application.Common.Options;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace DonationHub.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {

            //Register DonationOptions configuration:
            services.AddOptions<DonationOptions>()
                .BindConfiguration(DonationOptions.SectionName)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            services.AddMediatR(cfg => 
            {

                cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());

                cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));



            });

            return services;
        }
    }
}
