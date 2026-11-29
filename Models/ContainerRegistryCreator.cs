using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.ContainerRegistry;
using Azure.ResourceManager.ContainerRegistry.Models;
using Azure.ResourceManager.Resources;

namespace UncleDean.Infrastructure.Models;

public class ContainerRegistryCreator
{
    private readonly AzureLocation _location;
    private readonly string _registryName;
    private readonly ResourceGroupResource _resourceGroup;

    public ContainerRegistryCreator(AzureLocation location, string registryName, ResourceGroupResource resourceGroup)
    {
        _location = location;
        _registryName = registryName;
        _resourceGroup = resourceGroup;
    }

    public async Task CreateAsync()
    {
        var registryCollection = _resourceGroup.GetContainerRegistries();

        foreach (ContainerRegistryResource resource in registryCollection)
        {
            Console.WriteLine(resource.Data.Id);
            Console.WriteLine();
        }
        
        var data = new ContainerRegistryData(_location, new ContainerRegistrySku(ContainerRegistrySkuName.Basic))
        {
            IsAdminUserEnabled = true
        };

        ArmOperation<ContainerRegistryResource> longRunningOp = await registryCollection.CreateOrUpdateAsync(
            Azure.WaitUntil.Completed,
            _registryName,
            data
        );
    }
}
