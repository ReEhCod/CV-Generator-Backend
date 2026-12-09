using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using CV_Generator.Models.Resume;
using CV_Generator.Models.Resume.Summary;

namespace CvGenerator.Models.Resume
{
    public class ResumeModel
    {
        [Key]
        public int ResumeId { get; set; }
        public required string Language { get; set; }
        public  required ConsultantInfoModel ConsultantInfo { get; set; }
        public  SellerInfoBubbleModel? SellerInfo { get; set; }
        public List<SkillModel> Skills { get; set; } = new();
        public  AssignmentModel? Assignment { get; set; }
        public required SummarizedCompetenceModel SummarizedCompetence { get; set; }

    }
}
