using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Blobs.Specialized;
using Azure.Storage.Sas;
using System;
using System.IO;
using System.Threading.Tasks;

namespace BlobStorage
{
    /// <summary>
    /// Advanced examples for Azure Blob Storage operations
    /// These are additional operations beyond the basic lab
    /// </summary>
    public class AdvancedExamples
    {
        private readonly BlobServiceClient _blobServiceClient;
        private readonly string _containerName;

        public AdvancedExamples(string connectionString, string containerName = "advanced-demo")
        {
            _blobServiceClient = new BlobServiceClient(connectionString);
            _containerName = containerName;
        }

        /// <summary>
        /// Example 1: Upload blob with options (metadata, tags, access tier)
        /// </summary>
        public async Task UploadBlobWithOptionsAsync()
        {
            Console.WriteLine("\n=== Upload Blob with Options ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync();

            string blobName = "advanced-blob.txt";
            string localFile = Path.Combine(Path.GetTempPath(), "advanced-sample.txt");
            await File.WriteAllTextAsync(localFile, "Advanced blob storage example content");

            BlobClient blobClient = containerClient.GetBlobClient(blobName);

            // Set metadata
            var metadata = new Dictionary<string, string>
            {
                { "author", "Lab Student" },
                { "category", "demo" }
            };

            // Set tags (for blob index search)
            var tags = new Dictionary<string, string>
            {
                { "project", "az204" },
                { "environment", "dev" }
            };

            // Upload with options
            var uploadOptions = new BlobUploadOptions
            {
                Metadata = metadata,
                Tags = tags,
                AccessTier = AccessTier.Cool, // Set access tier
                HttpHeaders = new BlobHttpHeaders
                {
                    ContentType = "text/plain",
                    ContentLanguage = "en-us"
                }
            };

            await using var stream = File.OpenRead(localFile);
            await blobClient.UploadAsync(stream, uploadOptions);

            Console.WriteLine($"Uploaded blob with metadata, tags, and Cool access tier");
            File.Delete(localFile);
        }

        /// <summary>
        /// Example 2: Generate SAS token for blob access
        /// </summary>
        public async Task GenerateBlobSasTokenAsync()
        {
            Console.WriteLine("\n=== Generate SAS Token ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            BlobClient blobClient = containerClient.GetBlobClient("advanced-blob.txt");

            // Check if blob exists
            if (!await blobClient.ExistsAsync())
            {
                Console.WriteLine("Blob doesn't exist. Creating it first...");
                await UploadBlobWithOptionsAsync();
            }

            // Generate SAS token (valid for 1 hour, read-only)
            var sasBuilder = new BlobSasBuilder
            {
                BlobContainerName = _containerName,
                BlobName = blobClient.Name,
                Resource = "b", // b = blob
                StartsOn = DateTimeOffset.UtcNow,
                ExpiresOn = DateTimeOffset.UtcNow.AddHours(1)
            };

            sasBuilder.SetPermissions(BlobSasPermissions.Read);

            Uri sasUri = blobClient.GenerateSasUri(sasBuilder);
            
            Console.WriteLine($"SAS Token generated:");
            Console.WriteLine($"Full URI: {sasUri}");
            Console.WriteLine($"SAS Token: {sasUri.Query}");
            Console.WriteLine($"Valid until: {sasBuilder.ExpiresOn:yyyy-MM-dd HH:mm:ss} UTC");
        }

        /// <summary>
        /// Example 3: Copy blob within same storage account
        /// </summary>
        public async Task CopyBlobAsync()
        {
            Console.WriteLine("\n=== Copy Blob ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync();

            string sourceBlobName = "advanced-blob.txt";
            string destBlobName = $"copy-of-{sourceBlobName}";

            BlobClient sourceBlobClient = containerClient.GetBlobClient(sourceBlobName);
            BlobClient destBlobClient = containerClient.GetBlobClient(destBlobName);

            // Ensure source exists
            if (!await sourceBlobClient.ExistsAsync())
            {
                Console.WriteLine("Source blob doesn't exist. Creating it first...");
                await UploadBlobWithOptionsAsync();
            }

            // Start copy operation
            var copyOperation = await destBlobClient.StartCopyFromUriAsync(sourceBlobClient.Uri);
            
            // Wait for copy to complete
            await copyOperation.WaitForCompletionAsync();

            // Get properties to check copy status
            var properties = await destBlobClient.GetPropertiesAsync();
            Console.WriteLine($"Blob copied from '{sourceBlobName}' to '{destBlobName}'");
            Console.WriteLine($"Copy Status: {properties.Value.CopyStatus}");
        }

        /// <summary>
        /// Example 4: Set blob access tier (Hot, Cool, Archive)
        /// </summary>
        public async Task SetBlobAccessTierAsync()
        {
            Console.WriteLine("\n=== Set Blob Access Tier ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            BlobClient blobClient = containerClient.GetBlobClient("advanced-blob.txt");

            if (!await blobClient.ExistsAsync())
            {
                Console.WriteLine("Blob doesn't exist. Creating it first...");
                await UploadBlobWithOptionsAsync();
            }

            // Get current tier
            var properties = await blobClient.GetPropertiesAsync();
            Console.WriteLine($"Current access tier: {properties.Value.AccessTier}");

            // Change to Hot tier
            await blobClient.SetAccessTierAsync(AccessTier.Hot);
            Console.WriteLine($"Access tier changed to: Hot");

            // Note: Archive tier requires rehydration before access
            // await blobClient.SetAccessTierAsync(AccessTier.Archive);
        }

        /// <summary>
        /// Example 5: Work with blob snapshots
        /// </summary>
        public async Task CreateBlobSnapshotAsync()
        {
            Console.WriteLine("\n=== Create Blob Snapshot ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            BlobClient blobClient = containerClient.GetBlobClient("advanced-blob.txt");

            if (!await blobClient.ExistsAsync())
            {
                Console.WriteLine("Blob doesn't exist. Creating it first...");
                await UploadBlobWithOptionsAsync();
            }

            // Create snapshot
            var snapshotResponse = await blobClient.CreateSnapshotAsync();
            string snapshotId = snapshotResponse.Value.Snapshot;
            
            Console.WriteLine($"Snapshot created with ID: {snapshotId}");
            Console.WriteLine($"Snapshot time: {snapshotResponse.Value.LastModified:yyyy-MM-dd HH:mm:ss}");

            // Access the snapshot
            BlobClient snapshotClient = blobClient.WithSnapshot(snapshotId);
            var snapshotProperties = await snapshotClient.GetPropertiesAsync();
            
            Console.WriteLine($"Snapshot size: {snapshotProperties.Value.ContentLength} bytes");
            Console.WriteLine($"Is snapshot: {snapshotProperties.Value.IsLatestVersion == false}");
        }

        /// <summary>
        /// Example 6: List blobs with prefix and metadata
        /// </summary>
        public async Task ListBlobsWithDetailsAsync()
        {
            Console.WriteLine("\n=== List Blobs with Details ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);

            if (!await containerClient.ExistsAsync())
            {
                Console.WriteLine("Container doesn't exist. Creating blobs first...");
                await UploadBlobWithOptionsAsync();
            }

            Console.WriteLine($"Blobs in container '{_containerName}':");
            
            await foreach (BlobItem blob in containerClient.GetBlobsAsync(
                traits: BlobTraits.Metadata | BlobTraits.Tags,
                states: BlobStates.All,
                prefix: null,
                cancellationToken: default))
            {
                Console.WriteLine($"\nBlob: {blob.Name}");
                Console.WriteLine($"  Size: {blob.Properties.ContentLength:N0} bytes");
                Console.WriteLine($"  Access Tier: {blob.Properties.AccessTier}");
                Console.WriteLine($"  Created: {blob.Properties.CreatedOn:yyyy-MM-dd HH:mm:ss}");
                
                if (blob.Metadata?.Count > 0)
                {
                    Console.WriteLine("  Metadata:");
                    foreach (var meta in blob.Metadata)
                    {
                        Console.WriteLine($"    {meta.Key}: {meta.Value}");
                    }
                }

                if (blob.Tags?.Count > 0)
                {
                    Console.WriteLine("  Tags:");
                    foreach (var tag in blob.Tags)
                    {
                        Console.WriteLine($"    {tag.Key}: {tag.Value}");
                    }
                }
            }
        }

        /// <summary>
        /// Example 7: Upload large file with progress tracking
        /// </summary>
        public async Task UploadLargeFileWithProgressAsync()
        {
            Console.WriteLine("\n=== Upload Large File with Progress ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            await containerClient.CreateIfNotExistsAsync();

            // Create a test file (10MB)
            string localFile = Path.Combine(Path.GetTempPath(), "large-file.dat");
            Console.WriteLine("Creating 10MB test file...");
            
            await using (var fs = File.Create(localFile))
            {
                byte[] data = new byte[1024 * 1024]; // 1MB chunks
                Random random = new Random();
                for (int i = 0; i < 10; i++)
                {
                    random.NextBytes(data);
                    await fs.WriteAsync(data, 0, data.Length);
                }
            }

            BlobClient blobClient = containerClient.GetBlobClient("large-file.dat");

            // Upload with progress
            var uploadOptions = new BlobUploadOptions
            {
                TransferOptions = new Azure.Storage.StorageTransferOptions
                {
                    MaximumConcurrency = 4,
                    InitialTransferSize = 1024 * 1024, // 1MB
                    MaximumTransferSize = 4 * 1024 * 1024 // 4MB
                },
                ProgressHandler = new Progress<long>(bytesTransferred =>
                {
                    Console.WriteLine($"  Uploaded: {bytesTransferred:N0} bytes");
                })
            };

            await using var stream = File.OpenRead(localFile);
            await blobClient.UploadAsync(stream, uploadOptions);

            Console.WriteLine("Upload completed!");
            
            // Cleanup
            File.Delete(localFile);
        }

        /// <summary>
        /// Example 8: Lease blob (prevent modifications)
        /// </summary>
        public async Task LeaseBlobAsync()
        {
            Console.WriteLine("\n=== Lease Blob ===");
            
            var containerClient = _blobServiceClient.GetBlobContainerClient(_containerName);
            BlobClient blobClient = containerClient.GetBlobClient("advanced-blob.txt");

            if (!await blobClient.ExistsAsync())
            {
                Console.WriteLine("Blob doesn't exist. Creating it first...");
                await UploadBlobWithOptionsAsync();
            }

            // Get lease client
            BlobLeaseClient leaseClient = blobClient.GetBlobLeaseClient();

            // Acquire lease for 30 seconds
            var leaseResponse = await leaseClient.AcquireAsync(TimeSpan.FromSeconds(30));
            string leaseId = leaseResponse.Value.LeaseId;
            
            Console.WriteLine($"Lease acquired: {leaseId}");
            Console.WriteLine("Blob is now locked for 30 seconds");

            // To modify blob, you'd need to provide the lease ID
            // var requestConditions = new BlobRequestConditions { LeaseId = leaseId };

            // Release lease early
            await Task.Delay(5000); // Wait 5 seconds
            await leaseClient.ReleaseAsync();
            Console.WriteLine("Lease released");
        }

        /// <summary>
        /// Example 9: Search blobs by tags
        /// </summary>
        public async Task SearchBlobsByTagsAsync()
        {
            Console.WriteLine("\n=== Search Blobs by Tags ===");
            
            // Ensure we have tagged blobs
            await UploadBlobWithOptionsAsync();

            // Search for blobs with specific tag
            string query = "\"project\"='az204'";
            Console.WriteLine($"Searching for blobs with query: {query}");

            await foreach (TaggedBlobItem taggedBlob in _blobServiceClient.FindBlobsByTagsAsync(query))
            {
                Console.WriteLine($"\nFound blob: {taggedBlob.BlobName}");
                Console.WriteLine($"  Container: {taggedBlob.BlobContainerName}");
            }
        }

        /// <summary>
        /// Run all advanced examples
        /// </summary>
        public async Task RunAllExamplesAsync()
        {
            try
            {
                await UploadBlobWithOptionsAsync();
                await GenerateBlobSasTokenAsync();
                await CopyBlobAsync();
                await SetBlobAccessTierAsync();
                await CreateBlobSnapshotAsync();
                await ListBlobsWithDetailsAsync();
                await UploadLargeFileWithProgressAsync();
                await LeaseBlobAsync();
                await SearchBlobsByTagsAsync();

                Console.WriteLine("\n=== All Advanced Examples Completed ===");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError: {ex.Message}");
                Console.WriteLine($"Details: {ex.StackTrace}");
            }
        }
    }

    /// <summary>
    /// Example program to run advanced examples
    /// Uncomment the Main method to run these examples
    /// </summary>
    /*
    class AdvancedProgram
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Azure Blob Storage - Advanced Examples");
            Console.WriteLine("======================================\n");

            string connectionString = "<your-connection-string>";
            
            if (connectionString.Contains("<your-connection"))
            {
                Console.WriteLine("Please update the connection string first!");
                return;
            }

            var examples = new AdvancedExamples(connectionString);
            await examples.RunAllExamplesAsync();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
    */
}