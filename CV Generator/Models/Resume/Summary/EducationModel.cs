using Microsoft.VisualBasic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CV_Generator.Models.Resume.Summary
{
    public class EducationModel
    {
        [Key]
        public int EducationId { get; set; }
        [ForeignKey(nameof(SummaryId))]
        public int SummaryId { get; set; }
        public required string Date { get; set; }
        public required string Place { get; set; }
        public required string Description { get; set; }
    }
}
