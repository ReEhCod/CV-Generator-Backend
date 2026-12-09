using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CV_Generator.Models.Resume.Summary
{
    public class LanguageModel
    {
        [Key]
        public int Id { get; set; }
        public required string Language { get; set; }
        [ForeignKey(nameof(SummaryId))]
        public int SummaryId { get; set; }
        public required string Level { get; set; }
    }
}
