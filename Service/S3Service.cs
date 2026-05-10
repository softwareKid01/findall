using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Amazon;
using Amazon.S3;
using Amazon.S3.Transfer;

namespace findall.Service
{
    public class S3Service
    {
        private readonly IConfiguration _config;
        private readonly IAmazonS3 _s3Client;

        public S3Service(IConfiguration config)
        {
            _config = config;
            
            // Postavljamo regiju na eu-north-1 (Stockholm)
            var options = new AmazonS3Config
            {
                RegionEndpoint = RegionEndpoint.GetBySystemName(_config["AWS:Region"])
            };

            // Inicijalizujemo klijenta sa tvojim ključevima
            _s3Client = new AmazonS3Client(
                _config["AWS:AccessKey"], 
                _config["AWS:SecretKey"], 
                options
            );
        }

        public async Task<string> UploadFileAsync(IFormFile file)
        {
            var filename = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
            var bucketName = _config["AWS:BucketName"];

            using var stream = file.OpenReadStream();
            var uploadRequest = new TransferUtilityUploadRequest
            {
                InputStream = stream,
                Key = filename,
                BucketName = bucketName,
                CannedACL = S3CannedACL.PublicRead // Postavljamo fajl kao javno dostupan
            };

            var transferUtility = new TransferUtility(_s3Client);
            await transferUtility.UploadAsync(uploadRequest);

            // Vraćamo URL koji ćeš spasiti u bazu
            return $"https://{bucketName}.s3.{_config["AWS:Region"]}.amazonaws.com/{filename}";
        }
    }
}