using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.Framework.Contracts;
using ThoughtTree.Client.App.Framework.Parts;

namespace ThoughtTree.Client.SpecHost;

public static class StoreInEachRun
{
    public static IServiceCollection MakeTheStoreAnewInEachRun(this IServiceCollection services, Action<IFeatureStates> features)
    {
        var typesOfTheStore = new ServiceCollection().AddFeatureStates(features).Select(service => service.ServiceType).ToHashSet();
        for (var index = 0; index < services.Count; index++)
        {
            if (typesOfTheStore.Contains(services[index].ServiceType))
            {
                services[index] = InEachRun(services[index]);
            }
        }

        return services;
    }

    private static ServiceDescriptor InEachRun(ServiceDescriptor service) => service switch
    {
        { ImplementationInstance: not null } => service,
        { ServiceType.IsGenericTypeDefinition: true } => ServiceDescriptor.Transient(service.ServiceType, service.ImplementationType!),
        _ => ServiceDescriptor.Transient(service.ServiceType, provider => provider.GetRequiredService<SpecRun>().Part(service)),
    };
}
