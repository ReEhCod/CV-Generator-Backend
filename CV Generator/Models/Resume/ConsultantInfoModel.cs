using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CvGenerator.Models.Resume
{
    public class ConsultantInfoModel
    {
        [Key]
        public int ConsultantId { get; set; }

        [ForeignKey(nameof(ResumeId))]
        public int ResumeId { get; set; }
        public required string FirstName { get; set; }
        public required string LastName { get; set; }
        public required string Role { get; set; }
        public int YearsOfExperience { get; set; }
        public string? SkillLevel { get; set; } 
        public string? SalesDescription { get; set; }
        public string? ImageUrl { get; set; }
    }
}
