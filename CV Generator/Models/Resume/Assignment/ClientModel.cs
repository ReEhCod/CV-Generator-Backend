using CV_Generator.Models.Resume;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CvGenerator.Models.Resume
{
    public class ClientModel
    {
        [Key]
        public int ClientId { get; set; }
        [ForeignKey(nameof(AssignmentId))]
        public int AssignmentId { get; set; }
        public required string Client { get; set; }
        public List<string> Roles { get; set; } = new List<string>();
        public List<string> Technologies { get; set; } = new List<string>();
        public string? TimeSpan { get; set; }
        public string? Scope { get; set; }
        public string? AssignmentDescription { get; set; }
    }
}
