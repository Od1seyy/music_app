using Amazon;
using Amazon.S3;
using Amazon.S3.Model;
using music_app.Settings;
namespace music_app.Services
{
    public class S3Service
    {

        private readonly AmazonS3Client _client;

        private readonly AWSSettings _setting;

        public S3Service(IConfiguration config)

        {

            _setting = config.GetSection("AWS").Get<AWSSettings>()!;

            _client = new AmazonS3Client(_setting.AccessKey, _setting.SecretKey, RegionEndpoint.GetBySystemName(_setting.Region));

        }

        public async Task<string> UploadFileAsync(IFormFile file)

        {

            var key = Guid.NewGuid() + "_" + file.FileName;

            using var stream = file.OpenReadStream();

            var request = new PutObjectRequest()

            {

                BucketName = _setting.BucketName,

                Key = key,

                InputStream = stream,

                ContentType = file.ContentType


            };

            await _client.PutObjectAsync(request);

            return key;

        }

        public string GetFileUrl(string key)

        {

            return $"https://{_setting.BucketName}.s3.amazonaws.com/{key}";

        }

        public async Task DeleteFileAsync(string key)

        {

            await _client.DeleteObjectAsync(_setting.BucketName, key);

        }

    }
}
