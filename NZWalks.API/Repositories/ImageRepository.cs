using NZWalks.API.Data;
using NZWalks.API.Models.Domain;

namespace NZWalks.API.Repositories
{
    public class ImageRepository : IImageRepository
    {
        private readonly IWebHostEnvironment environment;
        private readonly IHttpContextAccessor accessor;
        private readonly NZWalksDbContext context;

        public ImageRepository(IWebHostEnvironment environment,IHttpContextAccessor accessor,NZWalksDbContext context)
        {
            this.environment = environment;
            this.accessor = accessor;
            this.context = context;
        }
        public async Task<Image> Upload(Image image)
        {
            var localFilePath = Path.Combine(environment.ContentRootPath, "Images",
                image.Name + image.Extension);

            using var stream = new FileStream(localFilePath, FileMode.Create);
            await image.File.CopyToAsync(stream);

            var urlFilePath = $"{accessor.HttpContext.Request.Scheme}:" +
                $"//{accessor.HttpContext.Request.Host}{accessor.HttpContext.Request.PathBase}" +
                $"/Images/{image.Name}{image.Extension}";

            image.Path = urlFilePath;

            await context.Images.AddAsync(image);
            await context.SaveChangesAsync();

            return image;
        }
    }
}
