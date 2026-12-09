using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace CvGenerator.Models.Resume
{
    public class SellerInfoBubbleModel
    {
        [Key]
        public int SellerId { get; set; }

        [ForeignKey(nameof(ResumeId))]
        public int ResumeId { get; set; }
        public required string SellerName { get; set; }
        public required string SellerLastname { get; set; }
        public required string Email { get; set; }
        public required string PhoneNumber { get; set; }
    }
}
