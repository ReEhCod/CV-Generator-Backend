using CvGenerator.Models.Resume;
using DocumentFormat.OpenXml.Wordprocessing;

namespace CvGenerator.Repositories
{
    public interface IResumeRepo
    {
        Task<List<ResumeModel>> GetAllResumesAsync();
        Task<ResumeModel> GetResumeAsync(int id);
        Task<int> CreateResumeAsync(ResumeModel newResume);
        Task<ResumeModel> DeleteResumeAsync(int id);
        Task<ResumeModel> UpdateResumeForPostAsync(int id, ResumeModel updatedResume);
        Task<ResumeModel> UpdateResumeAsync(int id, ResumeModel updatedResume);
        Task<List<ResumeModel>> GetResumeByConsulantNameAsync(string consulantName);
        string CreateResumeFileName(string directoryPath, ResumeModel resume);
        void CreatWordFromTemplateAsync(string templatePath, string outputPath, ResumeModel resume);
        Task<string> UploadImageToBlobStorage(Stream imageStream, string extension);
    }
}
