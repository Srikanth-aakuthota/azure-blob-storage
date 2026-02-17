# Quick Start Guide - Azure Blob Storage Lab

## Step 1: Get Your Azure Storage Account Connection String

### Using Azure Portal:
1. Go to [Azure Portal](https://portal.azure.com)
2. Navigate to your Storage Account
3. Click on **"Access keys"** in the left menu under **"Security + networking"**
4. Click **"Show"** next to Connection string
5. Copy the connection string

### Using Azure CLI:
```bash
# Login to Azure
az login

# List your storage accounts
az storage account list --output table

# Get connection string
az storage account show-connection-string \
  --name <your-storage-account-name> \
  --resource-group <your-resource-group-name> \
  --output tsv
```

### Using PowerShell:
```powershell
# Login to Azure
Connect-AzAccount

# Get connection string
$storageAccount = Get-AzStorageAccount -ResourceGroupName "<resource-group>" -Name "<storage-account>"
$ctx = $storageAccount.Context
$ctx.ConnectionString
```

## Step 2: Update Connection String

Open `Program.cs` and replace the placeholder:

```csharp
private const string connectionString = "<your-connection-string>";
```

With your actual connection string:

```csharp
private const string connectionString = "DefaultEndpointsProtocol=https;AccountName=youraccount;AccountKey=yourkey;EndpointSuffix=core.windows.net";
```

## Step 3: Build and Run

```bash
# Navigate to project directory
cd d:\AZ204\day2\azblob\BlobStorage

# Build the project
dotnet build

# Run the application
dotnet run
```

## Expected Output

```
Azure Blob Storage - .NET Client Library Lab
=============================================

1. Creating BlobServiceClient...
   BlobServiceClient created successfully.

2. Creating container...
  Container 'democontainerlumiq' created successfully.

3. Uploading blob...
   Uploading to Blob storage as blob:
  https://youraccount.blob.core.windows.net/democontainerlumiq/sample-xxx.txt
   Blob 'sample-xxx.txt' uploaded successfully.

...
```

## Alternative: Use Configuration File

If you want to use `appsettings.json` instead of hardcoding the connection string:

1. Update `appsettings.json`:
```json
{
  "AzureStorage": {
    "ConnectionString": "your-actual-connection-string-here",
    "ContainerName": "democontainerlumiq"
  }
}
```

2. Rename the files:
```bash
# Backup original
mv Program.cs Program.Simple.cs

# Use configuration version
mv ProgramWithConfig.cs Program.cs
```

3. Run the application:
```bash
dotnet run
```

## Common Issues

### Issue: "Unable to resolve 'Azure.Storage.Blobs'"
**Solution:** Restore NuGet packages
```bash
dotnet restore
```

### Issue: "Connection string is invalid"
**Solution:** Verify your connection string format. It should look like:
```
DefaultEndpointsProtocol=https;AccountName=<name>;AccountKey=<key>;EndpointSuffix=core.windows.net
```

### Issue: "Authorization failed"
**Solution:** 
- Check that your storage account key is correct
- Ensure the storage account is accessible
- Verify network/firewall settings

### Issue: "Container already exists"
**Solution:** This is normal. The code uses `CreateIfNotExistsAsync()` which handles existing containers gracefully.

## Verification

After running the application, verify in Azure Portal:

1. Go to your Storage Account
2. Click on **"Containers"**
3. You should see **"democontainerlumiq"** (if not deleted)
4. Click on the container to see uploaded blobs

## Clean Up

The application automatically cleans up resources at the end. If you want to manually clean up:

### Using Azure Portal:
1. Navigate to Storage Account
2. Click on **"Containers"**
3. Select the container
4. Click **"Delete"**

### Using Azure CLI:
```bash
az storage container delete \
  --name democontainerlumiq \
  --account-name <your-storage-account-name> \
  --auth-mode login
```

### Using PowerShell:
```powershell
Remove-AzStorageContainer -Name "democontainerlumiq" -Context $ctx
```

## Next Steps

Try these exercises:
1. Upload a different file type (image, PDF)
2. Create multiple containers
3. Implement blob copying between containers
4. Add blob access tiers (Hot, Cool, Archive)
5. Implement SAS tokens for secure access
6. Add support for blob versioning

## Resources

- [Azure Blob Storage Documentation](https://docs.microsoft.com/azure/storage/blobs/)
- [Azure.Storage.Blobs SDK Reference](https://docs.microsoft.com/dotnet/api/azure.storage.blobs)
- [AZ-204 Exam](https://docs.microsoft.com/learn/certifications/exams/az-204)
