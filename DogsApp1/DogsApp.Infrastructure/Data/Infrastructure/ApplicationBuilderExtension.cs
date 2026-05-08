using DogsApp1.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DogsApp.Infrastructure.Data.Infrastructure
{
    public static class ApplicationBuilderExtension
    {
        public static async Task<IApplicationBuilder> PrepareDatabase(this IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices.CreateScope();

            var services = serviceScope.ServiceProvider;

            var data = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            SeedBreed(data);

            return app;
        }

        private static void SeedBreed(ApplicationDbContext data)
        {
            if (data.Breeds.Any())
            {
                return;
            }
            data.Breeds.AddRange(new[]
            {
                new Entities.Breed { Name = "Bulldog" },
                new Entities.Breed { Name = "Labrador" },
                new Entities.Breed { Name = "Poodle" },
                new Entities.Breed { Name = "Beagle" },
                new Entities.Breed { Name = "Rottweiler" },
                new Entities.Breed { Name = "German Shepherd" },
                new Entities.Breed { Name = "Golden Retriever" },
                new Entities.Breed { Name = "Dachshund" },
                new Entities.Breed { Name = "Siberian Husky" },
                new Entities.Breed { Name = "Boxer" }
            });
            data.SaveChanges();
        }
    }
}
