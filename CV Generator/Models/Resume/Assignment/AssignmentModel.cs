using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CvGenerator.Models.Resume
{
    public class AssignmentModel
    {
        [Key]
        public int AssignmentId { get; set; }

        [ForeignKey(nameof(ResumeId))]
        public int ResumeId { get; set; }
        public List<ClientModel>? Clients { get; set; } = new List<ClientModel>();
    }
}
