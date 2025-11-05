namespace Sparkle.Domain.Common
{
    public abstract class Auditable
    {
        public string? CreatedBy { get; set; }
        public DateTime? CreationTime { get; set; }
        public string? LastModifiedBy { get; set; }
        public DateTime? LastModifiedDate { get; set; }

    }
}
