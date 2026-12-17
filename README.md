# AzureStorageDemo

A hands-on **C# / .NET 10** console application demonstrating how to interact with **Azure Blob Storage** using the Azure SDK for .NET and identity-based authentication.

This project was developed as a practical Microsoft Azure learning exercise, focusing on secure cloud storage access, asynchronous file operations, and separation of responsibilities.

## Features

- **List blobs** in an Azure Storage container.
- **Upload local files** to Azure Blob Storage, optionally overwriting existing blobs.
- **Download blobs** to a specified local path.
- **Authenticate with Microsoft Entra ID** using the Azure Identity SDK, without embedding storage account access keys in application code.
- **Encapsulate storage operations** in a reusable `BlobStorageService` class.
- Use asynchronous Azure SDK methods for storage operations.

## Technology stack

- **C# / .NET 10**
- **Azure.Storage.Blobs**
- **Azure.Identity**
- **Microsoft Entra ID**
- **Azure role-based access control (RBAC)**
- **Visual Studio 2026 Community**

## Architecture

The application separates configuration and orchestration from Blob Storage operations:

```text
Program.cs
  |
  | Configures Azure credentials and BlobContainerClient
  v
BlobStorageService
  |-- ListBlobsAsync()
  |-- UploadFileAsync(filePath, overwrite)
  `-- DownloadFileAsync(blobName, destinationPath)
           |
           v
     Azure Blob Storage
```

- **`Program.cs`** configures authentication, creates Azure SDK clients, and invokes the storage service.
- **`BlobStorageService.cs`** owns the logic for listing, uploading, and downloading blobs.
- The service receives a `BlobContainerClient` through its constructor, making the storage dependency explicit.

## Project structure

```text
AzureStorageDemo/
|-- AzureStorageDemo.csproj
|-- Program.cs
`-- BlobStorageService.cs
```

Sample CSV files used during development are optional and are not required to build the project.

## Prerequisites

- **.NET 10 SDK**
- An **Azure subscription**
- An **Azure Storage account** with an existing blob container
- A Microsoft Entra identity with suitable Blob Storage data permissions, such as **Storage Blob Data Contributor** for the operations demonstrated
- Visual Studio with Azure development support, or another compatible .NET development environment

## Configuration

The learning project uses a storage account named `starturlearning01` and a container named `csv-files`. Replace these values with your own resources when running the project.

Example setup in `Program.cs`:

```csharp
using Azure.Identity;
using Azure.Storage.Blobs;

const string storageAccountName = "<storage-account-name>";
const string containerName = "<container-name>";
const string tenantId = "<microsoft-entra-tenant-id>";

var credential = new DefaultAzureCredential(
    new DefaultAzureCredentialOptions
    {
        TenantId = tenantId,
        ExcludeManagedIdentityCredential = true // Local learning setup only
    });

var serviceUri = new Uri(
    $"https://{storageAccountName}.blob.core.windows.net");

var blobServiceClient = new BlobServiceClient(serviceUri, credential);
var containerClient = blobServiceClient.GetBlobContainerClient(containerName);
```

The `ExcludeManagedIdentityCredential` setting was useful for this **local development exercise** because the computer was not running in an Azure environment with a managed identity endpoint. It should not be copied blindly into an Azure-hosted application.

For a deployed application, prefer an explicitly selected credential appropriate to the hosting environment, such as `ManagedIdentityCredential` for a supported Azure service with a configured managed identity.

> **Security:** Never commit access keys, client secrets, or other credentials. The tenant ID identifies a directory but is not a password. For larger projects, consider moving non-secret configuration into application settings or environment variables.

## Storage operations

### List blobs

```csharp
await storageService.ListBlobsAsync();
```

Example output:

```text
Blobs in container:
- positions.csv
- test-upload.csv
```

### Upload a file

```csharp
await storageService.UploadFileAsync(
    @"C:\Data\test-upload.csv",
    overwrite: false);
```

- The local file path identifies the source file.
- The filename is used as the blob name in the container.
- With `overwrite: false`, uploading an existing blob name raises an error.
- With `overwrite: true`, the existing blob content is replaced.

### Download a blob

```csharp
await storageService.DownloadFileAsync(
    "positions.csv",
    @"C:\Data\downloaded-positions.csv");
```

The blob name identifies the Azure object; the destination path identifies the local file to create.

## Authentication and authorization

This exercise illustrates the distinction between:

- **Authentication:** Microsoft Entra ID identifies the caller and issues an access token.
- **Authorization:** Azure RBAC determines which storage operations the identity is allowed to perform.

During local development, the application successfully authenticated using the developer account configured in Visual Studio. `DefaultAzureCredential` was also tested with an explicit tenant ID.

The learning process included troubleshooting:

- An incorrect default tenant selection.
- Unavailable managed identity endpoints on a local computer.
- An expired or missing Visual Studio account session (WAM `AccountNotFound`).

These issues were resolved by explicitly selecting the correct tenant, adjusting the local credential chain, and refreshing the Visual Studio sign-in when necessary.

## Run locally

1. Clone the repository.
2. Ensure the .NET 10 SDK is installed.
3. Configure your storage account name, container name, and tenant ID.
4. Sign in to Azure using a supported developer credential with the required RBAC permissions.
5. Build and run the application:

```bash
dotnet restore
dotnet build
dotnet run
```

The sample `Program.cs` may be configured to execute only the listing operation. Call the upload and download methods as needed to test those operations.

## Learning outcomes

This project demonstrates practical experience with:

- Azure Storage resource hierarchy: **Storage Account → Container → Blob**.
- Azure SDK clients: `BlobServiceClient`, `BlobContainerClient`, and `BlobClient`.
- Asynchronous listing, upload, and download operations.
- Microsoft Entra ID authentication and Azure RBAC.
- Dependency injection through a constructor.
- Keeping cloud infrastructure access separate from application orchestration.
- Diagnosing Azure authentication issues using SDK logging.

## Potential improvements

- Move configuration into `appsettings.json` or environment variables.
- Introduce `IBlobStorageService` where an abstraction is useful.
- Add unit tests for storage-service behavior.
- Handle missing blobs, name collisions, and network failures more explicitly.
- Add cancellation tokens and structured logging.
- Support blob metadata and content types.
- Add retry-aware and idempotent processing for larger workflows.
- Integrate with **Azure Functions** for event-driven processing of uploaded CSV files.

## Status

**Completed learning proof of concept:** listing, uploading, and downloading blobs were tested successfully against a real Azure Storage account. This repository is intended for learning and demonstration, not as a production-ready storage library.
