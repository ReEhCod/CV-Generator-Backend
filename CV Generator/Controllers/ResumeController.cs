using Microsoft.AspNetCore.Mvc;
using CvGenerator.Repositories;
using CvGenerator.Models.Resume;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Wordprocessing;
using System.Text;
using Newtonsoft.Json;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CvGenerator.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ResumeController : ControllerBase
    {
        private readonly IResumeRepo resumeRepo;
        private readonly IWebHostEnvironment webHost;

        public ResumeController(IResumeRepo resumeRepo, IWebHostEnvironment webHost)
        {
            this.resumeRepo = resumeRepo;
            this.webHost = webHost;
        }

        [HttpPost]
        public async Task<ActionResult<ResumeModel>> AddResumeAsync(IFormFile? imageFile, [FromForm] string newResumeJson)
        {
            var newResume = JsonConvert.DeserializeObject<ResumeModel>(newResumeJson);
            string imageUrl = null;

            if (newResume == null)
            {
                return BadRequest("Invalid resume data");
            }

            if (imageFile != null && imageFile.Length > 0)
            {
                var filePath = Path.GetTempFileName();
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                string extension = Path.GetExtension(imageFile.FileName);
                using (FileStream uploadFileStream = System.IO.File.OpenRead(filePath))
                {
                    imageUrl = await resumeRepo.UploadImageToBlobStorage(uploadFileStream, extension);
                }

                System.IO.File.Delete(filePath);
            }


            newResume.ResumeId = await resumeRepo.CreateResumeAsync(newResume);
            newResume.ConsultantInfo.ImageUrl = string.IsNullOrEmpty(imageUrl) ? null : imageUrl;

            var updatedResume = await resumeRepo.UpdateResumeForPostAsync(newResume.ResumeId, newResume);
            return Ok(updatedResume);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResumeModel>> UpdateResumeAsync(int id, IFormFile? imageFile, [FromForm] string updatedResumeJson)
        {
            // Deserialize the updatedResumeJson
            var resumeToUpdate = JsonConvert.DeserializeObject<ResumeModel>(updatedResumeJson);

            if (resumeToUpdate == null)
            {
                return BadRequest("Invalid resume data.");
            }

            string imageUrl = null;

            // Process the image file if it is provided
            if (imageFile != null && imageFile.Length > 0)
            {
                var filePath = Path.GetTempFileName();
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                var fileExtension = Path.GetExtension(imageFile.FileName);

                // Upload the image to blob storage and get the URL
                using (FileStream uploadFileStream = System.IO.File.OpenRead(filePath))
                {
                    imageUrl = await resumeRepo.UploadImageToBlobStorage(uploadFileStream, fileExtension);
                }

                // Delete the temporary file
                System.IO.File.Delete(filePath);

                // Update the ImageUrl in ConsultantInfo if a new image was uploaded
                resumeToUpdate.ConsultantInfo.ImageUrl = imageUrl;
            }

            // Update the resume in the repository
            var updatedResume = await resumeRepo.UpdateResumeAsync(id, resumeToUpdate);

            // Check if the update was successful
            if (updatedResume == null || id != updatedResume.ResumeId)
            {
                return BadRequest($"The id: {id} was not found or update failed.");
            }

            return Ok(updatedResume);
        }


 
        [HttpGet("{id}")]
        public async Task<ActionResult<ResumeModel>> GetResumeAsync(int id)
        {
            return Ok(await resumeRepo.GetResumeAsync(id));
        }


        [HttpGet("all")]
        public async Task<ActionResult<ResumeModel>> GetAllResumes()
        {
            return Ok(await resumeRepo.GetAllResumesAsync());
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<ResumeRepo>> DeleteResumeAsync(int id)
        {
            return Ok( await resumeRepo.DeleteResumeAsync(id));
        }


        [HttpGet("{id}/download")]
        public async Task<ActionResult> DownloadResumeById(int id)
        {
            ResumeModel resume = await resumeRepo.GetResumeAsync(id);


            string templateFolderName = "Resume Template";
            string templateFileName = "Swedish Template.docx";
            string templatePath = Path.Combine(webHost.ContentRootPath, templateFolderName, templateFileName);

            string saveToFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + "\\Downloads";
            string fileName = resumeRepo.CreateResumeFileName(saveToFolder, resume);
            string filePath = Path.Combine(saveToFolder, fileName);

            resumeRepo.CreatWordFromTemplateAsync(templatePath, filePath, resume);

            byte[] fileBytes = System.IO.File.ReadAllBytes(filePath);
            return File(fileBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "resume.docx");
        }

        //[HttpPost("upload")]
        //public async Task<ActionResult> UploadImage(IFormFile file)
        //{
        //    var filePath = Path.GetTempFileName();

        //    using (var stream = new FileStream(filePath, FileMode.Create))
        //    {
        //        await file.CopyToAsync(stream);
        //    }

        //    string imageUrl;
        //    using (FileStream uploadFileStream = System.IO.File.OpenRead(filePath))
        //    {
        //        imageUrl = await resumeRepo.UploadImageToBlobStorage(uploadFileStream);
        //    }

        //    System.IO.File.Delete(filePath);

        //    return Ok(new { imageUrl });
        //}

    }
}