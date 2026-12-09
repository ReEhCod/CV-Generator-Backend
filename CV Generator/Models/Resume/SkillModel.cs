using CvGenerator.Models.Resume;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CV_Generator.Models.Resume
{
    public class SkillModel
    {
        [Key]
        public int SkillId { get; set; }

        [ForeignKey(nameof(ResumeId))]
        public int ResumeId { get; set; }
        public required string Skill { get; set; }
        public required int Proficiency { get; set; } // 1-5
        public List<string> Categories { get; set; } = new();
    }
}
