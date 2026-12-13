using Azure.Storage.Blobs;
using System;
using System.Collections.Generic;
using System.Text;

namespace AzureStorageDemo
{
    public class BlobStorageService(BlobContainerClient containerClient)
    {
        private readonly BlobContainerClient _containerClient = containerClient;

        public async Task ListBlobsAsync()
        {
            Console.WriteLine("Blobs in container:");
            await foreach (var blob in _containerClient.GetBlobsAsync())
            {
                Console.WriteLine($"- {blob.Name}");
            }
        }

        public async Task UploadFileAsync(string filePath, bool overwrite = false)
        {
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File not found: {filePath}");
            }

            var fileName = Path.GetFileName(filePath);
            var blobClient = _containerClient.GetBlobClient(fileName);
            await blobClient.UploadAsync(filePath, overwrite: overwrite);
            Console.WriteLine($"Uploaded: {fileName}");
        }

        public async Task DownloadFileAsync(string blobName, string destinationPath)
        {
            var blobClient = _containerClient.GetBlobClient(blobName);
            await blobClient.DownloadToAsync(destinationPath);
            Console.WriteLine($"Downloaded: {blobName}");
        }
    }
}
