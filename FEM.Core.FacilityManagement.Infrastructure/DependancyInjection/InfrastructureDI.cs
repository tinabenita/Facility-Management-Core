using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FEM.Core.FacilityManagement.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace FEM.Core.FacilityManagement.Infrastructure.DependancyInjection;

public static class InfrastructureDI
{

    public static IServiceCollection AddInfrastructureService(this IServiceCollection services, IConfiguration config)
    {


        return services;
    }
}
