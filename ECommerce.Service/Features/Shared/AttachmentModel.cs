namespace ECommerce.Service.Features.Shared
{
    public class AttachmentModel
    {
        public Stream FileStream { get; set; }
        public string FileName { get; set; }


        public string Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string MimeType { get; set; }

        public string Url { get; set; }

    }
}

