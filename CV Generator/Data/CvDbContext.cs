using CV_Generator.Models.Resume;
using CV_Generator.Models.Resume.Summary;
using CvGenerator.Models;
using CvGenerator.Models.Resume;
using Microsoft.EntityFrameworkCore;
// Change the <InvariantGlobalization>false</InvariantGlobalization>
// again to true when using cloud or a remote database. 
namespace CvGenerator.Data
{
    // TODO: create another Dbcontext for autorization via API
    public class CvDbContext : DbContext
    {
        public CvDbContext(DbContextOptions<CvDbContext> options) : base(options) { }


        public DbSet<ConsultantInfoModel> ConsultantInfos { get; set; }
        public DbSet<SellerInfoBubbleModel> SellerInfos { get; set; }
        public DbSet<AssignmentModel> Assignments { get; set; }
        public DbSet<ClientModel> Clients { get; set; }
        public DbSet<SkillModel> Skills { get; set; }
        public DbSet<SummarizedCompetenceModel> SummerizedCompetences { get; set; }
        public DbSet<CourseModel> Courses { get; set; }
        public DbSet<EducationModel> Educations { get; set; }
        public DbSet<LanguageModel> Languages { get; set; }
        public DbSet<CertificateModel> Certificates { get; set; }
        public DbSet<ResumeModel> Resumes { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {


            /// <summary>
            /// Configures the relationships between entities in the DbContext.
            /// </summary>
            /// <param name="modelBuilder">The model builder used to construct the DbContext model.</param>
            modelBuilder.Entity<ResumeModel>()
                .HasOne(r => r.Assignment)
                .WithOne()
                .HasForeignKey<AssignmentModel>(a => a.ResumeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AssignmentModel>()
                .HasMany(a => a.Clients)
                .WithOne()
                .HasForeignKey(c => c.AssignmentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ResumeModel>()
                .HasOne(r => r.ConsultantInfo)
                .WithOne()
                .HasForeignKey<ConsultantInfoModel>(c => c.ResumeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ResumeModel>()
                .HasOne(r => r.SellerInfo)
                .WithOne()
                .HasForeignKey<SellerInfoBubbleModel>(s => s.ResumeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ResumeModel>()
                .HasMany(r => r.Skills)
                .WithOne()
                .HasForeignKey(s => s.ResumeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ResumeModel>()
                .HasOne(r => r.SummarizedCompetence)
                .WithOne()
                .HasForeignKey<SummarizedCompetenceModel>(t => t.ResumeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SummarizedCompetenceModel>()
                .HasMany(s => s.Courses)
                .WithOne()
                .HasForeignKey(c => c.SummaryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SummarizedCompetenceModel>()
                .HasMany(s => s.Educations)
                .WithOne()
                .HasForeignKey(e => e.SummaryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SummarizedCompetenceModel>()
                .HasMany(s => s.Languages)
                .WithOne()
                .HasForeignKey(l => l.SummaryId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SummarizedCompetenceModel>()
                .HasMany(s => s.Certificates) 
                .WithOne()
                .HasForeignKey(c => c.SummaryId)
                .OnDelete(DeleteBehavior.Cascade);

        }


    }
}
