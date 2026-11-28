namespace ECommerce.Core.Base {
    public class ModelBase
    {
        public virtual int Id { get; set; }
        public virtual int StatusId { get; set; } = 1;
        public virtual int IsDeleted { get; set; } = 0;
        public virtual DateTime? CreateDate { get; set; }
        public virtual int? CreatedBy { get; set; }
        public virtual DateTime? UpdateDate { get; set; }
        public virtual int? UpdatedBy { get; set; }
    }

    public static class ModelBaseExtensions
    {
        public static void SetAudit(this ModelBase entity, IHttpContextAccessor httpContextAccessor)
        {
            if (entity == null) return;

            var userIdClaim = httpContextAccessor?.HttpContext?.User?.FindFirst("userId")?.Value ??
                            httpContextAccessor?.HttpContext?.User?.FindFirst("sub")?.Value; // JWT'de sub da olabilir

            int? userId = !string.IsNullOrEmpty(userIdClaim) ? Convert.ToInt32(userIdClaim) : null;
            var now = DateTime.UtcNow;

            if (entity.Id == 0) // yeni kayıt
            {
                entity.CreateDate = now;
                entity.CreatedBy = userId;
            }

            entity.UpdateDate = now;
            entity.UpdatedBy = userId;
        }
    }    
}

