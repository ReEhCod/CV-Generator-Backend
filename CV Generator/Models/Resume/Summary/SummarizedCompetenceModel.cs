using Microsoft.AspNetCore.Mvc.Razor;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CV_Generator.Models.Resume.Summary
{
    public class SummarizedCompetenceModel
    {
        [Key]
        public int SummaryId { get; set; }
        [ForeignKey(nameof(ResumeId))]
        public int ResumeId { get; set; }
        public List<EducationModel> Educations { get; set; } = new();
        public List<LanguageModel> Languages { get; set; } = new();
        public List<CertificateModel>? Certificates { get; set; } = new();
        public List<CourseModel>? Courses { get; set; }
    }
}
