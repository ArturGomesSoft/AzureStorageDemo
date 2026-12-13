using Azure.Identity;
using Azure.Storage.Blobs;
using AzureStorageDemo;


namespace AzureStorageDemo
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            const string storageAccountName = "starturlearning01";
            const string containerName = "csv-files";

            const string tenantId = "546b6ad4-a4aa-490f-a715-9a7096e600ce";

            // Authentication
            var credential = new DefaultAzureCredential(
                new DefaultAzureCredentialOptions
                {
                    TenantId = tenantId,
                    ExcludeManagedIdentityCredential = true
                });

            // Azure Storage client
            var serviceUri = new Uri($"https://{storageAccountName}.blob.core.windows.net");

            // Get a reference to the blob service client
            var blobServiceClient = new BlobServiceClient(serviceUri, credential);

            // Get a reference to the blob container client
            var containerClient = blobServiceClient.GetBlobContainerClient(containerName);

            // Application service with the container client
            var storageService = new BlobStorageService(containerClient);

            // List blobs
            await storageService.ListBlobsAsync();

            Console.WriteLine("Press Enter to exit...");
            Console.ReadLine();
        }
    }
}
