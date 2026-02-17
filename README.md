# Azure Blob Storage Lab - AZ-204

This lab demonstrates working with Azure Blob Storage using the .NET client library.

## Prerequisites

- .NET SDK (installed)
- Azure Storage Account
- Azure Storage Account Connection String

## Getting Your Connection String

### Option 1: Azure Portal
1. Go to [Azure Portal](https://portal.azure.com)
2. Navigate to your Storage Account
3. Select **Access keys** under **Security + networking**
4. Copy **Connection string** from key1 or key2

### Option 2: Azure CLI
```bash
az storage account show-connection-string --name <storage-account-name> --resource-group <resource-group-name>
```

## Setup Instructions

1. **Update the connection string** in `Program.cs`:
   ```csharp
   private const string connectionString = "<your-connection-string>";
   ```

2. **Build the project**:
   ```bash
   dotnet build
   ```

3. **Run the application**:
   ```bash
   dotnet run
   ```

## What This Lab Covers

The application demonstrates the following operations:

### 1. **Create BlobServiceClient**
   - Establishes connection to Azure Storage Account
   - Entry point for all blob operations

### 2. **Create Container**
   - Creates a new blob container
   - Sets access level to private

### 3. **Upload Blob**
   - Creates a sample text file
   - Uploads the file as a blob to the container
   - Generates unique blob name using GUID

### 4. **List Blobs**
   - Enumerates all blobs in the container
   - Displays blob properties (name, size, content type, last modified)

### 5. **Download Blob**
   - Downloads blob content to local file
   - Demonstrates streaming download

### 6. **Get Blob Properties**
   - Retrieves blob metadata and properties
   - Shows content type, size, timestamps, ETag

### 7. **Set Blob Metadata**
   - Adds custom metadata key-value pairs
   - Demonstrates metadata management

### 8. **Read Blob Metadata**
   - Retrieves and displays custom metadata
   - Shows how to access metadata from blob properties

### 9. **Delete Blob**
   - Removes a specific blob from container
   - Uses DeleteIfExistsAsync for safe deletion

### 10. **Delete Container**
   - Removes the entire container
   - Cleanup operation

## Key Concepts

### BlobServiceClient
- Client for interacting with the Azure Blob Storage service
- Created using connection string or credentials
- Used to get container clients

### BlobContainerClient
- Represents a specific container in the storage account
- Used to create, delete, and manage containers
- Provides access to blob clients

### BlobClient
- Represents a specific blob within a container
- Used for upload, download, delete operations
- Manages blob properties and metadata

## Sample Output

```
Azure Blob Storage - .NET Client Library Lab
=============================================

1. Creating BlobServiceClient...
   BlobServiceClient created successfully.

2. Creating container...
   Container 'democontainerlumiq' created successfully.

3. Uploading blob...
   Uploading to Blob storage as blob:
   https://<account>.blob.core.windows.net/democontainerlumiq/sample-xxx.txt
   Blob 'sample-xxx.txt' uploaded successfully.

4. Listing blobs in container...
   Listing blobs:
   - sample-xxx.txt
     Size: 256 bytes
     Type: text/plain
     Last Modified: 2/17/2026 10:30:00 AM

[... additional operations ...]

Press any key to exit...
```

## Important Notes

- **Never commit connection strings to source control**
- Use Azure Key Vault or Managed Identity in production
- The `.gitignore` file excludes `appsettings.json` to prevent accidental commits
- All operations use async/await for better performance
- The application includes proper error handling and cleanup

## Additional Resources

- [Azure Blob Storage Documentation](https://docs.microsoft.com/azure/storage/blobs/)
- [Azure.Storage.Blobs Package](https://www.nuget.org/packages/Azure.Storage.Blobs)
- [AZ-204 Certification](https://docs.microsoft.com/learn/certifications/exams/az-204)

## Lab Exercises

Try these additional exercises:

1. **Modify the code to use environment variables** for the connection string
2. **Add support for uploading multiple files** at once
3. **Implement blob copying** between containers
4. **Add support for blob snapshots**
5. **Implement SAS token generation** for secure access
6. **Add blob tier management** (Hot, Cool, Archive)
7. **Implement lease management** for blob locking

## Troubleshooting

### Connection Issues
- Verify connection string is correct
- Check firewall settings on storage account
- Ensure network connectivity to Azure

### Authorization Errors
- Verify connection string includes account key
- Check storage account access policies
- Ensure container access level is appropriate

### Build Errors
- Ensure .NET SDK is installed: `dotnet --version`
- Restore packages: `dotnet restore`
- Check NuGet package versions are compatible
