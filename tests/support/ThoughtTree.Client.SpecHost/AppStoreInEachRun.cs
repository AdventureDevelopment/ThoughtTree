using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App;

namespace ThoughtTree.Client.SpecHost;

internal static class AppStoreInEachRun
{
    public static void MakeTheAppStoreAnewInEachRun(this IServiceCollection services)
    {
        var typesOfTheAppStore = new ServiceCollection().AddAppStore(Features.All).Select(service => service.ServiceType).ToHashSet();
        for (var index = 0; index < services.Count; index++)
        {
            if (typesOfTheAppStore.Contains(services[index].ServiceType))
            {
                services[index] = InEachRun(services[index]);
            }
        }
    }

    private static ServiceDescriptor InEachRun(ServiceDescriptor service) => service switch
    {
        { ImplementationInstance: not null } => service,
        { ServiceType.IsGenericTypeDefinition: true } => ServiceDescriptor.Transient(service.ServiceType, service.ImplementationType!),
        _ => ServiceDescriptor.Transient(service.ServiceType, provider => provider.GetRequiredService<SpecRun>().Part(service)),
    };
}
