using UncleDean.Infrastructure.Models;

using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.ContainerRegistry;
using Azure.ResourceManager.ContainerRegistry.Models;
using Azure.ResourceManager.Resources;
using Azure.Identity;
using Docker.DotNet;
using Docker.DotNet.Models;
using System.IO;


public class ImagePusher {
    private readonly string _subscriptionId;
    private readonly ArmClient _client;
    private readonly string _resourceGroupName;
    private readonly string _registryName;
    
    public ImagePusher(string subscriptionId, ArmClient client, string resourceGroupName, string registryName) {
        _subscriptionId = subscriptionId;
        _client = client;
        _resourceGroupName = resourceGroupName;
        _registryName = registryName;
    }
    
    public async Task BuildAndPushImage()
    {
        var rgId = ResourceGroupResource.CreateResourceIdentifier(
            _subscriptionId,
            _resourceGroupName
        );

        ContainerRegistryResource registry = (await _client.GetResourceGroupResource(rgId).GetAsync()).Value
            .GetContainerRegistry(_registryName);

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