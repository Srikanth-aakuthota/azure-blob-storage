using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System;
using System.IO;
using System.Threading.Tasks;

namespace BlobStorage
{
    class Program
    {
        // Connection string and container name are now read from appsettings.json
        private static string connectionString;
        private static string containerName;
        
        static async Task Main(string[] args)
        {
            Console.WriteLine("Azure Blob Storage - .NET Client Library Lab");
            Console.WriteLine("=============================================\n");

            // Load configuration
            var config = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .SetBasePath(System.IO.Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            connectionString = config["AzureStorage:ConnectionString"] ?? "";
            containerName = config["AzureStorage:ContainerName"] ?? "democontainerlumiq";

            if (string.IsNullOrWhiteSpace(connectionString) || connectionString.Contains("<your-connection-string>"))
            {
                Console.WriteLine("ERROR: Please set your Azure Storage connection string in appsettings.json before running the app.");
                return;
            }

            try
            {
                // Display menu
                await RunBlobStorageOperations();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        static async Task RunBlobStorageOperations()
        {
            // 1. Create BlobServiceClient
            Console.WriteLine("1. Creating BlobServiceClient...");
            BlobServiceClient blobServiceClient = new BlobServiceClient(connectionString);
            Console.WriteLine("   BlobServiceClient created successfully.\n");

            // 2. Create a container
            Console.WriteLine("2. Creating container...");
            BlobContainerClient containerClient = await CreateContainerAsync(blobServiceClient, containerName);
            Console.WriteLine($"   Container '{containerName}' created successfully.\n");

            // 3. Upload a blob
            Console.WriteLine("3. Uploading blob...");
            string localFilePath = await CreateSampleFileAsync();
            string blobName = $"sample-{Guid.NewGuid()}.txt";
            await UploadBlobAsync(containerClient, localFilePath, blobName);
            Console.WriteLine($"   Blob '{blobName}' uploaded successfully.\n");

            // 4. List blobs in the container
            Console.WriteLine("4. Listing blobs in container...");
            await ListBlobsAsync(containerClient);
            Console.WriteLine();

            // 5. Download blob
            Console.WriteLine("5. Downloading blob...");
            string downloadFilePath = localFilePath.Replace(".txt", "-downloaded.txt");
            await DownloadBlobAsync(containerClient, blobName, downloadFilePath);
            Console.WriteLine($"   Blob downloaded to: {downloadFilePath}\n");

            // 6. Get blob properties
            Console.WriteLine("6. Getting blob properties...");
            await GetBlobPropertiesAsync(containerClient, blobName);
            Console.WriteLine();

            // 7. Set blob metadata
            Console.WriteLine("7. Setting blob metadata...");
            await SetBlobMetadataAsync(containerClient, blobName);
            Console.WriteLine();

            // 8. Read blob metadata
            Console.WriteLine("8. Reading blob metadata...");
            await ReadBlobMetadataAsync(containerClient, blobName);
            Console.WriteLine();

            // 9. Delete blob (with user confirmation)
            Console.Write("9. Do you want to delete the blob? (y/N): ");
            string deleteBlobInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(deleteBlobInput) && deleteBlobInput.Trim().ToLower() == "y")
            {
                Console.WriteLine("Deleting blob...");
                await DeleteBlobAsync(containerClient, blobName);
                Console.WriteLine($"   Blob '{blobName}' deleted successfully.\n");
            }
            else
            {
                Console.WriteLine($"   Blob '{blobName}' was not deleted.\n");
            }

            // 10. Clean up - Delete container (with user confirmation)
            Console.Write("10. Do you want to delete the container? (y/N): ");
            string deleteContainerInput = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(deleteContainerInput) && deleteContainerInput.Trim().ToLower() == "y")
            {
                Console.WriteLine("Deleting container...");
                await DeleteContainerAsync(containerClient);
                Console.WriteLine($"    Container '{containerName}' deleted successfully.\n");
            }
            else
            {
                Console.WriteLine($"    Container '{containerName}' was not deleted.\n");
            }

            // Clean up local files
            CleanupLocalFiles(localFilePath, downloadFilePath);
        }

        // Create a container
        static async Task<BlobContainerClient> CreateContainerAsync(BlobServiceClient blobServiceClient, string containerName)
        {
            BlobContainerClient containerClient = blobServiceClient.GetBlobContainerClient(containerName);
            await containerClient.CreateIfNotExistsAsync(PublicAccessType.None);
            return containerClient;
        }

        // Upload a blob
        static async Task UploadBlobAsync(BlobContainerClient containerClient, string localFilePath, string blobName)
        {
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            
            Console.WriteLine($"   Uploading to Blob storage as blob:\n   {blobClient.Uri}\n");
            
            await using FileStream uploadFileStream = File.OpenRead(localFilePath);
            await blobClient.UploadAsync(uploadFileStream, true);
        }

        // List blobs in a container
        static async Task ListBlobsAsync(BlobContainerClient containerClient)
        {
            Console.WriteLine("   Listing blobs:");
            
            await foreach (BlobItem blobItem in containerClient.GetBlobsAsync())
            {
                Console.WriteLine($"   - {blobItem.Name}");
                Console.WriteLine($"     Size: {blobItem.Properties.ContentLength} bytes");
                Console.WriteLine($"     Type: {blobItem.Properties.ContentType}");
                Console.WriteLine($"     Last Modified: {blobItem.Properties.LastModified}");
            }
        }

        // Download a blob
        static async Task DownloadBlobAsync(BlobContainerClient containerClient, string blobName, string downloadFilePath)
        {
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            
            Console.WriteLine($"   Downloading blob to:\n   {downloadFilePath}\n");
            
            BlobDownloadInfo download = await blobClient.DownloadAsync();
            
            await using FileStream downloadFileStream = File.OpenWrite(downloadFilePath);
            await download.Content.CopyToAsync(downloadFileStream);
        }

        // Get blob properties
        static async Task GetBlobPropertiesAsync(BlobContainerClient containerClient, string blobName)
        {
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            BlobProperties properties = await blobClient.GetPropertiesAsync();
            
            Console.WriteLine("   Blob Properties:");
            Console.WriteLine($"   - Content Type: {properties.ContentType}");
            Console.WriteLine($"   - Content Length: {properties.ContentLength} bytes");
            Console.WriteLine($"   - Created On: {properties.CreatedOn}");
            Console.WriteLine($"   - Last Modified: {properties.LastModified}");
            Console.WriteLine($"   - ETag: {properties.ETag}");
        }

        // Set blob metadata
        static async Task SetBlobMetadataAsync(BlobContainerClient containerClient, string blobName)
        {
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            
            IDictionary<string, string> metadata = new Dictionary<string, string>
            {
                { "Author", "Azure Student" },
                { "Department", "IT" },
                { "Project", "AZ-204 Lab" }
            };
            
            await blobClient.SetMetadataAsync(metadata);
            Console.WriteLine("   Metadata set successfully.");
        }

        // Read blob metadata
        static async Task ReadBlobMetadataAsync(BlobContainerClient containerClient, string blobName)
        {
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            BlobProperties properties = await blobClient.GetPropertiesAsync();
            
            Console.WriteLine("   Blob Metadata:");
            foreach (var metadataItem in properties.Metadata)
            {
                Console.WriteLine($"   - {metadataItem.Key}: {metadataItem.Value}");
            }
        }

        // Delete a blob
        static async Task DeleteBlobAsync(BlobContainerClient containerClient, string blobName)
        {
            BlobClient blobClient = containerClient.GetBlobClient(blobName);
            await blobClient.DeleteIfExistsAsync();
        }

        // Delete container
        static async Task DeleteContainerAsync(BlobContainerClient containerClient)
        {
            await containerClient.DeleteIfExistsAsync();
        }

        // Create a sample file for upload
        static async Task<string> CreateSampleFileAsync()
        {
            string localPath = Path.Combine(Path.GetTempPath(), "BlobStorageData");
            Directory.CreateDirectory(localPath);
            
            string fileName = $"sample-{Guid.NewGuid()}.txt";
            string localFilePath = Path.Combine(localPath, fileName);
            
            await using StreamWriter writer = File.CreateText(localFilePath);
            await writer.WriteLineAsync("Azure Blob Storage Lab");
            await writer.WriteLineAsync("======================");
            await writer.WriteLineAsync($"Created: {DateTime.Now}");
            await writer.WriteLineAsync("This is a sample file for testing Azure Blob Storage operations.");
            await writer.WriteLineAsync("Lab: AZ-204 - Developing Solutions for Microsoft Azure");
            
            return localFilePath;
        }

        // Clean up local files
        static void CleanupLocalFiles(params string[] filePaths)
        {
            foreach (string filePath in filePaths)
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
        }
    }
}
