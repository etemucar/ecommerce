using ECommerce.Core.Base;

namespace ECommerce.Core.Model
{
    public class Media : ModelBase
    {

        public string MediaTypeCd { get; set; }
        public string Url { get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public string? OriginalFileName { get; set; }
        public string? FileExtention { get; set; }
        public string? Hash { get; set; }
        public ulong PHash { get; set; }
        public long? Size  { get; set; }
        public string LanguageCd { get; set; }

        public virtual ICollection<MediaAttachment> MediaAttachments { get; set; }
    }
    
}

               
