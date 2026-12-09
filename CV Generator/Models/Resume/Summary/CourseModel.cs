using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CV_Generator.Models.Resume.Summary
{
    public class CourseModel
    {
        [Key]
        public int CourseId { get; set; }
        [ForeignKey(nameof(SummaryId))]
        public int SummaryId { get; set; }
        public DateOnly Date {  get; set; }
        public required string CourseName { get; set; }
        public string? CourseDescription { get; set; }

    }
}
