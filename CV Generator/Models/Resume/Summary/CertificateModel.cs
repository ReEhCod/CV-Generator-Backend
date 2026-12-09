using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CV_Generator.Models.Resume.Summary
{
    public class CertificateModel
    {
        [Key]
        public int CertificateId { get; set; }

        [ForeignKey(nameof(SummaryId))]
        public int SummaryId { get; set; }
        public int Year { get; set; }
        public required string CertificateName { get; set; }
        public string? Description { get; set; }
    }
}
