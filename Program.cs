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

        if (args.Length == 0) {
            Console.WriteLine("Please provide a command: create-registry, build-push-image, deploy-container");
        }

        switch (args[0].ToLower())
        {
            case "create-registry":
                ContainerRegistryCreator creator = new ContainerRegistryCreator(location, registryName, resourceGroup);
                await creator.CreateAsync();
                break;

            case "build-push-image":
                ImagePusher pusher = new ImagePusher(subscriptionId, client, resourceGroupName, registryName);
                await pusher.BuildAndPushImage();
                break;
            case "deploy-container":
                // ContainerDeployment deployment = new ContainerDeployment();
                // await deployment.Async();
                break;
            default:
                Console.WriteLine($"Unknown command: {args[0]}");
                break;
        }
    }
}




