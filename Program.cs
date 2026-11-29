// See https://aka.ms/new-console-template for more information
namespace UncleDean.Infrastructure;

using System;
using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.ContainerRegistry;
using Azure.ResourceManager.ContainerRegistry.Models;
using Azure.ResourceManager.Resources;
using Azure.Identity;
using UncleDean.Infrastructure.Models;
using Docker.DotNet;
using Docker.DotNet.Models;
using System.IO;

class Program
{
    static async Task Main(string[] args)
    { 
        Console.WriteLine("Hello, Uncle Dean Infrastructure!");


        string subscriptionId = "7ce36e93-1d4e-4045-a134-acdc3fbaaa01";

        string resourceGroupName = "Jordan_Resource_Group";

        string registryName = "jordannnelsonregistry";
        
        ArmClient client = new ArmClient(new DefaultAzureCredential(), subscriptionId);

        AzureLocation location = AzureLocation.EastUS;

        SubscriptionResource subscription = await client.GetDefaultSubscriptionAsync();

        var resourceGroup = (await subscription.GetResourceGroupAsync(resourceGroupName)).Value;

        // ContainerRegistryCreator creator = new ContainerRegistryCreator(location, registryName, resourceGroup);
        // await creator.CreateAsync();

        var credential = new AzureCliCredential();
        var rgId = ResourceGroupResource.CreateResourceIdentifier(
            subscriptionId,
            resourceGroupName
        );

        ContainerRegistryResource registry = (await client.GetResourceGroupResource(rgId).GetAsync()).Value
            .GetContainerRegistry(registryName);

        var loginServer = registry.Data.LoginServer;
        var creds = await registry.GetCredentialsAsync();
        var username = creds.Value.Username;
        var password = creds.Value.Passwords[0].Value;

        var command = new ShellCommand();
        var result = await command.RunShellScriptAsync("./deploy.bash", loginServer);

        var imageName = result.Output;

        var tag = imageName.Split(':')[1];

        var docker = new DockerClientConfiguration(new Uri("unix:///Users/jordannelson/.colima/default/docker.sock")).CreateClient();

        var auth = new AuthConfig { Username = username, Password = password, ServerAddress = imageName };
        await docker.Images.PushImageAsync(imageName, new ImagePushParameters { Tag = tag }, auth, new Progress<JSONMessage>(m => Console.WriteLine(m.Status)));
        Console.WriteLine("Pushed!!!");
    }
}




