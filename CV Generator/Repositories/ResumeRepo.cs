using Azure.Storage.Blobs;
using CV_Generator.Models.Resume;
using CV_Generator.Models.Resume.Summary;
using CvGenerator.Data;
using CvGenerator.Models.Resume;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Azure;
using System.Data;
using System.Net;
using System.Text;
using Table = DocumentFormat.OpenXml.Wordprocessing.Table;

namespace CvGenerator.Repositories
{
    public class ResumeRepo : IResumeRepo
    {
        private readonly CvDbContext dbContext;
        private readonly IConfiguration configuration;
        public ResumeRepo(CvDbContext dbContext, IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;

        }

        /// <summary>
        /// Creates a new resume in the database.
        /// </summary>
        /// <param name="newResume">The resume model to be created.</param>
        /// <returns>A task representing the asynchronous operation. True if the resume was created successfully; otherwise, false.</returns>
        /// <exception cref="Exception">Thrown when an error occurs while creating the resume.</exception>
        public async Task<int> CreateResumeAsync(ResumeModel newResume)
        {
            var skills = newResume.Skills != null
            ? newResume.Skills.Select(skill => new SkillModel
            {
                SkillId = skill.SkillId,
                Skill = skill.Skill,
                Proficiency = skill.Proficiency,
                Categories = skill.Categories.ToList(),
            }).ToList() : null;

            var clients = newResume.Assignment?.Clients != null
            ? newResume.Assignment.Clients.Select(client => new ClientModel
            {
                ClientId = client.ClientId,
                Client = client.Client,
                Roles = client.Roles.ToList(),
                Technologies = client.Technologies.ToList(),
                TimeSpan = client.TimeSpan,
                Scope = client.Scope,
                AssignmentDescription = client.AssignmentDescription
            }).ToList() : null;

            var educations = newResume.SummarizedCompetence.Educations != null
            ? newResume.SummarizedCompetence.Educations.Select(education => new EducationModel
            {
                EducationId = education.EducationId,
                Date = education.Date,
                Place = education.Place,
                Description = education.Description
            }).ToList() : null;

            var languages = newResume.SummarizedCompetence.Languages != null
            ? newResume.SummarizedCompetence.Languages.Select(language => new LanguageModel
            {
                Id = language.Id,
                Language = language.Language,
                Level = language.Level
            }).ToList() : null;

            var courses = newResume.SummarizedCompetence.Courses != null
            ? newResume.SummarizedCompetence.Courses.Select(course => new CourseModel
            {
                CourseId = course.CourseId,
                Date = course.Date,
                CourseName = course.CourseName,
                CourseDescription = course.CourseDescription

            }).ToList() : null;

            var certificates = newResume.SummarizedCompetence.Certificates != null
            ? newResume.SummarizedCompetence.Certificates.Select(certificate => new CertificateModel
            {
                CertificateId = certificate.CertificateId,
                Year = certificate.Year,
                CertificateName = certificate.CertificateName,
                Description = certificate.Description
            }).ToList() : null;

            ResumeModel resumeToAdd = new()
            {

                ResumeId = newResume.ResumeId,
                Language = newResume.Language,
                ConsultantInfo = newResume.ConsultantInfo,
                SellerInfo = newResume.SellerInfo,
                Skills = skills,

                Assignment = new AssignmentModel
                {
                    Clients = clients
                },
                SummarizedCompetence = new SummarizedCompetenceModel
                {
                    Educations = educations,
                    Languages = languages,
                    Courses = courses,
                    Certificates = certificates
                }
            };

            dbContext.Resumes.Add(resumeToAdd);

            try
            {
                await dbContext.SaveChangesAsync();

            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Failed to create the resume. Error while creating the resume." + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to create the resume. An error accured." + ex.Message);
            }

            return resumeToAdd.ResumeId;
        }

        public async Task<ResumeModel> UpdateResumeForPostAsync(int id, ResumeModel updatedResume)
        {
            ResumeModel? resumeToUpdate = await dbContext.Resumes
                .Include(r => r.ConsultantInfo)
                .Include(r => r.SellerInfo)
                .Include(r => r.Skills)
                .Include(r => r.Assignment).ThenInclude(a => a.Clients)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Educations)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Languages)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Certificates)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Courses)
                .FirstOrDefaultAsync(r => r.ResumeId == id);

            if (resumeToUpdate != null)
            {
                resumeToUpdate.Language = updatedResume.Language;

                resumeToUpdate.ConsultantInfo.FirstName = updatedResume.ConsultantInfo.FirstName;
                resumeToUpdate.ConsultantInfo.LastName = updatedResume.ConsultantInfo.LastName;
                resumeToUpdate.ConsultantInfo.Role = updatedResume.ConsultantInfo.Role;
                resumeToUpdate.ConsultantInfo.YearsOfExperience = updatedResume.ConsultantInfo.YearsOfExperience;
                resumeToUpdate.ConsultantInfo.SkillLevel = updatedResume.ConsultantInfo.SkillLevel;
                resumeToUpdate.ConsultantInfo.SalesDescription = updatedResume.ConsultantInfo.SalesDescription;
                resumeToUpdate.ConsultantInfo.ImageUrl = updatedResume.ConsultantInfo.ImageUrl;

                if (resumeToUpdate.SellerInfo != null && updatedResume.SellerInfo != null)
                {
                    resumeToUpdate.SellerInfo.SellerName = updatedResume.SellerInfo.SellerName;
                    resumeToUpdate.SellerInfo.SellerLastname = updatedResume.SellerInfo.SellerLastname;
                    resumeToUpdate.SellerInfo.Email = updatedResume.SellerInfo.Email;
                    resumeToUpdate.SellerInfo.PhoneNumber = updatedResume.SellerInfo.PhoneNumber;

                }


                if (updatedResume.Skills != null)
                {
                    foreach (var updatedSkill in updatedResume.Skills)
                    {
                        var existingSkill = resumeToUpdate.Skills.FirstOrDefault(s => s.SkillId == updatedSkill.SkillId);
                        if (existingSkill != null)
                        {
                            existingSkill.Skill = updatedSkill.Skill;
                            existingSkill.Proficiency = updatedSkill.Proficiency;
                            existingSkill.Categories = updatedSkill.Categories.ToList();
                        }

                    }
                }

                // Update clients
                if (updatedResume.Assignment != null && updatedResume.Assignment.Clients != null)
                {

                    foreach (var updatedClient in updatedResume.Assignment.Clients)
                    {
                        var existingClient = resumeToUpdate.Assignment?.Clients?.FirstOrDefault(c => c.ClientId == updatedClient.ClientId);
                        if (existingClient != null)
                        {
                            existingClient.Client = updatedClient.Client;
                            existingClient.Roles = updatedClient.Roles;
                            existingClient.Technologies = updatedClient.Technologies;
                            existingClient.TimeSpan = updatedClient.TimeSpan;
                            existingClient.Scope = updatedClient.Scope;
                            existingClient.AssignmentDescription = updatedClient.AssignmentDescription;
                        }
                    }
                }

                // Update educations
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Educations != null)
                {
                    foreach (var updatedEducation in updatedResume.SummarizedCompetence.Educations)
                    {
                        var existingEducation = resumeToUpdate.SummarizedCompetence.Educations.FirstOrDefault(e => e.EducationId == updatedEducation.EducationId);
                        if (existingEducation != null)
                        {
                            existingEducation.Date = updatedEducation.Date;
                            existingEducation.Place = updatedEducation.Place;
                            existingEducation.Description = updatedEducation.Description;
                        }
                    }
                }

                // Update certificates
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Certificates != null)
                {
                    foreach (var updatedCertificate in updatedResume.SummarizedCompetence.Certificates)
                    {
                        var existingCertificate = resumeToUpdate.SummarizedCompetence.Certificates?.FirstOrDefault(c => c.CertificateId == updatedCertificate.CertificateId);
                        if (existingCertificate != null)
                        {
                            existingCertificate.Year = updatedCertificate.Year;
                            existingCertificate.CertificateName = updatedCertificate.CertificateName;
                            existingCertificate.Description = updatedCertificate.Description;
                        }
                    }
                }


                // Update languages
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Languages != null)
                {
                    foreach (var updatedLanguage in updatedResume.SummarizedCompetence.Languages)
                    {
                        var existingLanguage = resumeToUpdate.SummarizedCompetence.Languages.FirstOrDefault(l => l.Id == updatedLanguage.Id);
                        if (existingLanguage != null)
                        {
                            existingLanguage.Language = updatedLanguage.Language;
                            existingLanguage.Level = updatedLanguage.Level;
                        }
                    }
                }


                // Update courses
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Courses != null)
                {
                    foreach (var updatedCourse in updatedResume.SummarizedCompetence.Courses)
                    {
                        var existingCourse = resumeToUpdate.SummarizedCompetence.Courses?.FirstOrDefault(c => c.CourseId == updatedCourse.CourseId);
                        if (existingCourse != null)
                        {
                            existingCourse.Date = updatedCourse.Date;
                            existingCourse.CourseName = updatedCourse.CourseName;
                            existingCourse.CourseDescription = updatedCourse.CourseDescription;
                        }
                    }
                }

                await dbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception($"Sorry! The resume with id: {id} was not found");
            }

            return resumeToUpdate;
        }

        public async Task<ResumeModel> UpdateResumeAsync(int id, ResumeModel updatedResume)
        {
            ResumeModel? resumeToUpdate = await dbContext.Resumes
                .Include(r => r.ConsultantInfo)
                .Include(r => r.SellerInfo)
                .Include(r => r.Skills)
                .Include(r => r.Assignment).ThenInclude(a => a.Clients)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Educations)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Languages)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Certificates)
                .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Courses)
                .FirstOrDefaultAsync(r => r.ResumeId == id);

            if (resumeToUpdate != null)
            {
                resumeToUpdate.Language = updatedResume.Language;

                resumeToUpdate.ConsultantInfo.FirstName = updatedResume.ConsultantInfo.FirstName;
                resumeToUpdate.ConsultantInfo.LastName = updatedResume.ConsultantInfo.LastName;
                resumeToUpdate.ConsultantInfo.Role = updatedResume.ConsultantInfo.Role;
                resumeToUpdate.ConsultantInfo.YearsOfExperience = updatedResume.ConsultantInfo.YearsOfExperience;
                resumeToUpdate.ConsultantInfo.SkillLevel = updatedResume.ConsultantInfo.SkillLevel;
                resumeToUpdate.ConsultantInfo.SalesDescription = updatedResume.ConsultantInfo.SalesDescription;
                resumeToUpdate.ConsultantInfo.ImageUrl = updatedResume.ConsultantInfo.ImageUrl;

                if(resumeToUpdate.SellerInfo != null && updatedResume.SellerInfo != null)
                {
                    resumeToUpdate.SellerInfo.SellerName = updatedResume.SellerInfo.SellerName;
                    resumeToUpdate.SellerInfo.SellerLastname = updatedResume.SellerInfo.SellerLastname;
                    resumeToUpdate.SellerInfo.Email = updatedResume.SellerInfo.Email;
                    resumeToUpdate.SellerInfo.PhoneNumber = updatedResume.SellerInfo.PhoneNumber;

                }

                if (updatedResume.Skills != null)
                {
                    // Update existing skills
                    foreach (var updatedSkill in updatedResume.Skills.Where(s => s.SkillId != 0))
                    {
                        var existingSkill = resumeToUpdate.Skills.FirstOrDefault(s => s.SkillId == updatedSkill.SkillId);
                        if (existingSkill != null)
                        {
                            existingSkill.Skill = updatedSkill.Skill;
                            existingSkill.Proficiency = updatedSkill.Proficiency;
                            existingSkill.Categories = updatedSkill.Categories.ToList();
                        }
                    }

                    // Add new skills
                    foreach (var newSkill in updatedResume.Skills.Where(s => s.SkillId == 0))
                    {
                        var skillToAdd = new SkillModel
                        {
                            SkillId = newSkill.SkillId,
                            Skill = newSkill.Skill,
                            Proficiency = newSkill.Proficiency,
                            Categories = newSkill.Categories.ToList()
                        };
                        resumeToUpdate.Skills.Add(skillToAdd);
                    }
                }

                // Update clients
                if (updatedResume.Assignment != null && updatedResume.Assignment.Clients != null)
                {
                    // Update existing clients
                    foreach (var updatedClient in updatedResume.Assignment.Clients.Where(c => c.ClientId != 0))
                    {
                        var existingClient = resumeToUpdate.Assignment?.Clients?.FirstOrDefault(c => c.ClientId == updatedClient.ClientId);
                        if (existingClient != null)
                        {
                            existingClient.Client = updatedClient.Client;
                            existingClient.Roles = updatedClient.Roles;
                            existingClient.Technologies = updatedClient.Technologies;
                            existingClient.TimeSpan = updatedClient.TimeSpan;
                            existingClient.Scope = updatedClient.Scope;
                            existingClient.AssignmentDescription = updatedClient.AssignmentDescription;
                        }
                    }

                    // Add new clients
                    foreach (var newClient in updatedResume.Assignment.Clients.Where(c => c.ClientId == 0))
                    {
                        var clientToAdd = new ClientModel
                        {
                            ClientId = newClient.ClientId,
                            Client = newClient.Client,
                            Roles = newClient.Roles,
                            Technologies = newClient.Technologies,
                            TimeSpan = newClient.TimeSpan,
                            Scope = newClient.Scope,
                            AssignmentDescription = newClient.AssignmentDescription,
                        };
                        resumeToUpdate.Assignment?.Clients?.Add(clientToAdd);
                    }
                }

                // Update educations
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Educations != null)
                {
                    // Update existing educations
                    foreach (var updatedEducation in updatedResume.SummarizedCompetence.Educations.Where(e => e.EducationId != 0))
                    {
                        var existingEducation = resumeToUpdate.SummarizedCompetence.Educations.FirstOrDefault(e => e.EducationId == updatedEducation.EducationId);
                        if (existingEducation != null)
                        {
                            existingEducation.Date = updatedEducation.Date;
                            existingEducation.Place = updatedEducation.Place;
                            existingEducation.Description = updatedEducation.Description;
                        }
                    }

                    // Add new educations
                    foreach (var newEducation in updatedResume.SummarizedCompetence.Educations.Where(e => e.EducationId == 0))
                    {
                        var educationToAdd = new EducationModel
                        {
                            EducationId = newEducation.EducationId,
                            Date = newEducation.Date,
                            Place = newEducation.Place,
                            Description = newEducation.Description
                        };
                        resumeToUpdate.SummarizedCompetence.Educations.Add(educationToAdd);
                    }
                }

                // Update certificates
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Certificates != null)
                {
                    // Update existing certificates
                    foreach (var updatedCertificate in updatedResume.SummarizedCompetence.Certificates.Where(c => c.CertificateId != 0))
                    {
                        var existingCertificate = resumeToUpdate.SummarizedCompetence.Certificates?.FirstOrDefault(c => c.CertificateId == updatedCertificate.CertificateId);
                        if (existingCertificate != null)
                        {
                            existingCertificate.Year = updatedCertificate.Year;
                            existingCertificate.CertificateName = updatedCertificate.CertificateName;
                            existingCertificate.Description = updatedCertificate.Description;
                        }
                    }

                    // Add new certificates
                    foreach (var newCertificate in updatedResume.SummarizedCompetence.Certificates.Where(c => c.CertificateId == 0))
                    {
                        var certificateToAdd = new CertificateModel
                        {
                            CertificateId = newCertificate.CertificateId,
                            Year = newCertificate.Year,
                            CertificateName = newCertificate.CertificateName,
                            Description = newCertificate.Description
                        };
                        resumeToUpdate.SummarizedCompetence.Certificates?.Add(certificateToAdd);
                    }
                }


                // Update languages
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Languages != null)
                {
                    // Update existing languages
                    foreach (var updatedLanguage in updatedResume.SummarizedCompetence.Languages.Where(l => l.Id != 0))
                    {
                        var existingLanguage = resumeToUpdate.SummarizedCompetence.Languages.FirstOrDefault(l => l.Id == updatedLanguage.Id);
                        if (existingLanguage != null)
                        {
                            existingLanguage.Language = updatedLanguage.Language;
                            existingLanguage.Level = updatedLanguage.Level;
                        }
                    }

                    // Add new languages
                    foreach (var newLanguage in updatedResume.SummarizedCompetence.Languages.Where(l => l.Id == 0))
                    {
                        var languageToAdd = new LanguageModel
                        {
                            Id = newLanguage.Id,
                            Language = newLanguage.Language,
                            Level = newLanguage.Level
                        };
                        resumeToUpdate.SummarizedCompetence.Languages.Add(languageToAdd);
                    }
                }


                // Update courses
                if (updatedResume.SummarizedCompetence != null && updatedResume.SummarizedCompetence.Courses != null)
                {
                    // Update existing courses
                    foreach (var updatedCourse in updatedResume.SummarizedCompetence.Courses.Where(c => c.CourseId != 0))
                    {
                        var existingCourse = resumeToUpdate.SummarizedCompetence.Courses?.FirstOrDefault(c => c.CourseId == updatedCourse.CourseId);
                        if (existingCourse != null)
                        {
                            existingCourse.Date = updatedCourse.Date;
                            existingCourse.CourseName = updatedCourse.CourseName;
                            existingCourse.CourseDescription = updatedCourse.CourseDescription;
                        }
                    }

                    // Add new courses
                    foreach (var newCourse in updatedResume.SummarizedCompetence.Courses.Where(c => c.CourseId == 0))
                    {
                        var courseToAdd = new CourseModel
                        {
                            CourseId = newCourse.CourseId,
                            Date = newCourse.Date,
                            CourseName = newCourse.CourseName,
                            CourseDescription = newCourse.CourseDescription
                        };
                      
                        resumeToUpdate.SummarizedCompetence.Courses?.Add(courseToAdd);
                    }
                }


                await dbContext.SaveChangesAsync();
            }
            else
            {
                throw new Exception($"Sorry! The resume with id: {id} was not found");
            }

            return resumeToUpdate;
        }
        public async Task<ResumeModel> GetResumeAsync(int id)
        {
            try
            {
                ResumeModel? resumeToGet = await dbContext.Resumes
                    .Include(r => r.ConsultantInfo)
                    .Include(r => r.SellerInfo)
                    .Include(r => r.Skills)
                    .Include(r => r.Assignment).ThenInclude(a => a.Clients)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Educations)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Languages)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Courses)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Certificates)
                    .FirstOrDefaultAsync(r => r.ResumeId == id);

                if (resumeToGet == null)
                {
                    Console.WriteLine($"Resume with id {id} not found");
                }

                return resumeToGet;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Something went wrong when trying to get resume with id: {id}" + ex.Message);
                return null;
            }
        }

        public async Task<List<ResumeModel>> GetAllResumesAsync()
        {
            try
            {
                List<ResumeModel> allResumes = await dbContext.Resumes
                    .Include(r => r.ConsultantInfo)
                    .Include(r => r.SellerInfo)
                    .Include(r => r.Skills)
                    .Include(r => r.Assignment).ThenInclude(a => a.Clients)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Educations)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Languages)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Courses)
                    .Include(r => r.SummarizedCompetence).ThenInclude(sc => sc.Certificates)
                    .ToListAsync();

                if (allResumes.Count > 0)
                {
                    return allResumes;
                }
                else
                {
                    Console.WriteLine("There might not be any resumes to get!");
                    return null;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine("Could not get all resumes" + ex.Message);
                return null;
            }
        }

        public async Task<ResumeModel> DeleteResumeAsync(int id)
        {
            ResumeModel resumeToDelete = await dbContext.Resumes.SingleOrDefaultAsync(r => r.ResumeId == id);


            if (resumeToDelete == null)
            {
                Console.WriteLine($"Could not delete the resume with id {id}");
                return null;
            }
            dbContext.Resumes.Remove(resumeToDelete);
            await dbContext.SaveChangesAsync();
            return resumeToDelete;
        }

        public Task<List<ResumeModel>> GetResumeByConsulantNameAsync(string consulantName)
        {
            throw new NotImplementedException();
        }

        public string CreateResumeFileName(string directoryPath, ResumeModel resume)
        {
            if (resume?.ConsultantInfo == null)
            {
                throw new InvalidOperationException("ConsultantInfo must be provided.");
            }

            string baseFileName = $"Consid CV - {resume.ConsultantInfo.FirstName} {resume.ConsultantInfo.LastName} - {resume.Language}";
            string fileExtension = ".docx";
            int fileNumber = 1;

            string finalFileName = baseFileName + fileExtension;
            if (File.Exists(Path.Combine(directoryPath, finalFileName)))
            {
                while (File.Exists(Path.Combine(directoryPath, $"{baseFileName}{fileNumber}{fileExtension}")))
                {
                    fileNumber++;
                }

                finalFileName = $"{baseFileName}{fileNumber}{fileExtension}";
            }

            return Path.Combine(directoryPath, finalFileName);
        }

        public void CreatWordFromTemplateAsync(string templatePath, string outputPath, ResumeModel resume)
        {
            using (WordprocessingDocument templateDoc = WordprocessingDocument.Open(templatePath, false))
            {
                File.Copy(templatePath, outputPath, true);

                using (WordprocessingDocument modifiedDoc = WordprocessingDocument.Open(outputPath, true))
                {
                    string? docText = null;

                    using (StreamReader sr = new StreamReader(modifiedDoc.MainDocumentPart.GetStream()))
                    {
                        docText = sr.ReadToEnd();
                    }

                    ReplaceSkillsList(resume.Skills, ref docText);
                    ReplaceSummarizedCompetence(resume.SummarizedCompetence, ref docText);
                    ReplaceSellerInfo(resume.SellerInfo, ref docText);


                    using (StreamWriter sw = new(modifiedDoc.MainDocumentPart.GetStream(FileMode.Create)))
                    {
                        sw.Write(docText);
                    }

                    ReplaceAssignment(resume.Assignment.Clients, modifiedDoc);
                    ReplaceSkillsTable(resume.Skills, modifiedDoc);
                    ReplaceConsultantInfo(resume.ConsultantInfo, modifiedDoc);

                }
            }
        }


        private void ReplaceSkillsList(IEnumerable<SkillModel> skills, ref string docText)
        {
            StringBuilder skillBuilder = new();
            foreach (var skill in skills)
            {
                skillBuilder.AppendLine($"{skill.Skill}, ");
            }
            docText = docText.Replace("SkillListPlaceholder", skillBuilder.ToString());
        }

        private void ReplaceSkillsTable(IEnumerable<SkillModel> skills, WordprocessingDocument modifiedDoc)
        {
            Table table = CreateTableWithBorders();

            var headerCell1 = CreateTableCell("Kompetens", true);
            var headerCell2 = CreateTableCell("Färdighet (1-5)", true);
            var headerRow = CreateTableRow(headerCell1, headerCell2);
            table.Append(headerRow);

            for (int i = 0; i < skills.Count(); i++)
            {
                var skill = skills.ElementAt(i);

                var skillCell = CreateTableCell(skill.Skill);
                var proficiencyCell = CreateTableCell(skill.Proficiency.ToString());

                var row = CreateTableRow(skillCell, proficiencyCell);

                if (i % 2 != 1)
                {
                    row = ApplyBackgroundColor(row, "#B88999");
                }

                table.Append(row);
            }

            var footerCel1 = CreateTableCell(" ");
            var footerCel2 = CreateTableCell(" ");
            var footerRow = CreateTableRow(footerCel1, footerCel2);
            table.Append(footerRow);

            var placeholderParagraph = modifiedDoc.MainDocumentPart.Document.Body.Descendants<Paragraph>()
                .FirstOrDefault(p => p.InnerText.Contains("TablePlaceholder"));

            if (placeholderParagraph != null)
            {
                var parent = placeholderParagraph.Parent;
                parent.InsertAfter(table, placeholderParagraph);
                placeholderParagraph.Remove();
            }


        }
        public static string ConvertTableToString(Table table)
        {
            var output = new StringBuilder();

            foreach (var row in table.Elements<TableRow>())
            {
                foreach (var cell in row.Elements<TableCell>())
                {
                    var text = cell.InnerText;
                    output.Append("| " + text + " ");
                }
                output.Append("|\n");
            }

            return output.ToString();
        }
        private Table CreateTableWithBorders()
        {
            var tableWidth = new TableWidth { Width = "9600", Type = TableWidthUnitValues.Dxa };

            var tableProperties = new TableProperties(tableWidth);

            tableProperties.Append(new TableBorders(
                new TopBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 5 },
                new BottomBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 5 },
                new LeftBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 5 },
                new RightBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 5 },
                new InsideHorizontalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 5 },
                new InsideVerticalBorder { Val = new EnumValue<BorderValues>(BorderValues.Single), Size = 5 }
            ));

            Table table = new Table(tableProperties);

            return table;
        }
        private TableCell CreateTableCell(string text, bool isHeader = false)
        {
            // Set font syle for texts in each cell
            var runProperties = new RunProperties();
            runProperties.RunFonts = new RunFonts { Ascii = "Source Sans Pro" };
            runProperties.FontSize = new FontSize { Val = "28" };

            var run = new Run();
            run.Append(runProperties);
            run.Append(new Text(text));

            // Set margin to left for text in each cell 
            var paragraphProperties = new ParagraphProperties();
            paragraphProperties.Indentation = new Indentation() { Left = "50" };

            if (isHeader)
            {
                paragraphProperties.Justification = new Justification() { Val = JustificationValues.Center };
            }

            var paragraph = new Paragraph();
            paragraph.Append(paragraphProperties);
            paragraph.Append(run);

            var tableCellWidth = new TableCellWidth { Width = "4800", Type = TableWidthUnitValues.Dxa };

            var tableCellProperties = new TableCellProperties(tableCellWidth);

            var tableCellMargin = new TableCellMargin();

            tableCellMargin.TopMargin = new TopMargin() { Width = "10", Type = TableWidthUnitValues.Dxa };
            tableCellMargin.BottomMargin = new BottomMargin() { Width = "10", Type = TableWidthUnitValues.Dxa };
            tableCellMargin.LeftMargin = new LeftMargin() { Width = "10", Type = TableWidthUnitValues.Dxa };
            tableCellMargin.RightMargin = new RightMargin() { Width = "10", Type = TableWidthUnitValues.Dxa };

            tableCellProperties.Append(tableCellMargin);

            var tableCell = new TableCell();
            tableCell.Append(tableCellProperties);
            tableCell.Append(paragraph);

            return tableCell;
        }
        private TableRow ApplyBackgroundColor(TableRow row, string color)
        {
            foreach (var cell in row.Elements<TableCell>())
            {
                cell.TableCellProperties.Append(new Shading()
                {
                    Fill = color,
                    Val = ShadingPatternValues.Clear,
                    Color = "auto"
                });
            }
            return row;
        }
        private TableRow CreateTableRow(params TableCell[] cells)
        {
            var tableRow = new TableRow();

            foreach (var cell in cells)
            {
                var tableCellProperties = new TableCellProperties();
                var tableCellMargin = new TableCellMargin();

                tableCellMargin.TopMargin = new TopMargin() { Width = "0", Type = TableWidthUnitValues.Dxa };
                tableCellMargin.BottomMargin = new BottomMargin() { Width = "0", Type = TableWidthUnitValues.Dxa };
                tableCellMargin.LeftMargin = new LeftMargin() { Width = "0", Type = TableWidthUnitValues.Dxa };
                tableCellMargin.RightMargin = new RightMargin() { Width = "0", Type = TableWidthUnitValues.Dxa };

                tableCellProperties.Append(tableCellMargin);

                cell.Append(tableCellProperties);

                tableRow.Append(cell);
            }

            return tableRow;
        }

        private void ReplaceConsultantInfo(ConsultantInfoModel consultantInfo, WordprocessingDocument doc)
        {
            Body body = doc.MainDocumentPart.Document.Body;

            foreach (var text in body.Descendants<Text>())
            {
                if (text.Text.Contains("FirstName"))
                {
                    text.Text = text.Text.Replace("FirstName", consultantInfo.FirstName);
                }
                else if (text.Text.Contains("LastName"))
                {
                    text.Text = text.Text.Replace("LastName", consultantInfo.LastName);
                }
                else if (text.Text.Contains("ConsultantRole"))
                {
                    text.Text = text.Text.Replace("ConsultantRole", consultantInfo.Role);
                }
                else if (text.Text.Contains("YearsOfExperience"))
                {
                    text.Text = text.Text.Replace("YearsOfExperience", consultantInfo.YearsOfExperience.ToString());
                }
                else if (text.Text.Contains("SkillLevel"))
                {
                    text.Text = text.Text.Replace("SkillLevel", consultantInfo.SkillLevel);
                }
                else if (text.Text.Contains("SalesDescription"))
                {
                    text.Text = text.Text.Replace("SalesDescription", consultantInfo.SalesDescription);
                }
            }

            ReplaceImageInWordDoc(doc, consultantInfo.ImageUrl);
        }

        private void ReplaceImageInWordDoc(WordprocessingDocument doc, string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl))
            {
                return;
            }

            MainDocumentPart mainPart = doc.MainDocumentPart;

            string extension = Path.GetExtension(imageUrl).ToLower();

            string imageType;
            switch (extension)
            {
                case ".jpeg":
                case ".jpg":
                    imageType = "image/jpeg";
                    break;
                case ".png":
                    imageType = "image/png";
                    break;
                case ".gif":
                    imageType = "image/gif";
                    break;
                case ".bmp":
                    imageType = "image/bmp";
                    break;
                default:
                    throw new ArgumentException($"Unsupported image format: {extension}", nameof(imageUrl));
            }
            Uri uri;
            if (!Uri.TryCreate(imageUrl, UriKind.Absolute, out uri) || string.IsNullOrEmpty(extension))
            {
                throw new ArgumentException("Invalid image URL or URL does not contain an image extension", nameof(imageUrl));
            }


            ImagePart imagePart = mainPart.AddNewPart<ImagePart>(imageType);

            // Download the image and save it to the image part
            using (WebClient wc = new WebClient())
            {
                try
                {
                    using (Stream s = wc.OpenRead(imageUrl))
                    {
                        imagePart.FeedData(s);
                    }
                }
                catch (WebException ex)
                {
                    throw new ArgumentException($"Failed to download the image from URL: {imageUrl}. Error: {ex.Message}", ex);
                }
            }
            DocumentFormat.OpenXml.Drawing.Blip blip = mainPart.Document.Body.Descendants<DocumentFormat.OpenXml.Drawing.Blip>().First();
            blip.Embed = mainPart.GetIdOfPart(imagePart);

        }

        private void ReplaceSellerInfo(SellerInfoBubbleModel sellerInfo, ref string docText)
        {
            docText = docText.Replace("SellerName", sellerInfo.SellerName);
            docText = docText.Replace("SellerLastname", sellerInfo.SellerLastname);
            docText = docText.Replace("SellerEmail", sellerInfo.Email);
            docText = docText.Replace("SellerPhoneNumber", sellerInfo.PhoneNumber);
        }

        private void ReplaceAssignment(IEnumerable<ClientModel> clients, WordprocessingDocument doc)
        {
            var body = doc.MainDocumentPart.Document.Body;

            var placeholder = body.Elements<Paragraph>().First(p => p.InnerText.Contains("KUND"));

            foreach (var client in clients)
            {
                var clientParagraph = CreateStyledParagraphForAssignment(client.Client.ToUpper(), "Montserrat", 12, true);
                body.InsertBefore(clientParagraph, placeholder);

                var roleParagraph = CreateStyledParagraphForAssignment("Roll: ", "Source Sans Pro", 10, true, string.Join(", ", client.Roles), "Source Sans Pro", 10);
                body.InsertBefore(roleParagraph, placeholder);

                var techParagraph = CreateStyledParagraphForAssignment("Tekniker: ", "Source Sans Pro", 10, true, string.Join(", ", client.Technologies), "Source Sans Pro", 10);
                body.InsertBefore(techParagraph, placeholder);

                var timeParagraph = CreateStyledParagraphForAssignment("Tidsperiod: ", "Source Sans Pro", 10, true, client.TimeSpan, "Source Sans Pro", 10);
                body.InsertBefore(timeParagraph, placeholder);

                var scopeParagraph = CreateStyledParagraphForAssignment("Omfattning: ", "Source Sans Pro", 10, true, client.Scope, "Source Sans Pro", 10);
                body.InsertBefore(scopeParagraph, placeholder);

                var descParagraph = CreateStyledParagraphForAssignment("Uppdragsbeskrivning: ", "Source Sans Pro", 10, true, client.AssignmentDescription, "Source Sans Pro", 10);
                body.InsertBefore(descParagraph, placeholder);

                var emptyParagraph = new Paragraph();
                body.InsertBefore(emptyParagraph, placeholder);
            }

            body.RemoveChild(placeholder);
        }
        private Paragraph CreateStyledParagraphForAssignment(string labelText, string labelFont, double labelSize, bool labelIsBold, string valueText = "", string valueFont = "", double valueSize = 0, bool valueIsBold = false)
        {
            var paragraph = new Paragraph();

            var labelRun = new Run();
            var labelRunProperties = new RunProperties();
            labelRunProperties.RunFonts = new RunFonts { Ascii = labelFont };
            labelRunProperties.FontSize = new FontSize { Val = (labelSize * 2).ToString() };
            if (labelIsBold)
            {
                labelRunProperties.Bold = new Bold();
            }
            labelRun.Append(labelRunProperties);
            labelRun.Append(new Text { Text = labelText, Space = SpaceProcessingModeValues.Preserve });
            paragraph.Append(labelRun);


            if (!string.IsNullOrEmpty(valueText))
            {
                var valueRun = new Run();
                var valueRunProperties = new RunProperties();
                valueRunProperties.RunFonts = new RunFonts { Ascii = valueFont };
                valueRunProperties.FontSize = new FontSize { Val = (valueSize * 2).ToString() };
                if (valueIsBold)
                {
                    valueRunProperties.Bold = new Bold();
                }
                valueRun.Append(valueRunProperties);
                valueRun.Append(new Text { Text = valueText, Space = SpaceProcessingModeValues.Preserve });
                paragraph.Append(valueRun);
            }

            return paragraph;
        }

        private void ReplaceSummarizedCompetence(SummarizedCompetenceModel summary, ref string docText)
        {
            StringBuilder educationBuilder = new();

            foreach (var education in summary.Educations)
            {
                educationBuilder.AppendLine($"<w:p><w:rPr><w:rFonts w:ascii=\"Source Sans Pro\"/><w:sz w:val=\"20\"/></w:rPr><w:t>{education.Date} - {education.Place} - {education.Description}</w:t></w:p>");
            }
            docText = docText.Replace("Utbildningar", educationBuilder.ToString());

            StringBuilder languageBuilder = new();
            foreach (var language in summary.Languages)
            {
                languageBuilder.AppendLine($"<w:p><w:rPr><w:rFonts w:ascii=\"Source Sans Pro\"/><w:sz w:val=\"20\"/></w:rPr><w:t>{language.Language} - {language.Level}</w:t></w:p>");
            }
            docText = docText.Replace("AllLanguages", languageBuilder.ToString());

            StringBuilder certificateBuilder = new();
            foreach (var certificate in summary.Certificates)
            {
                certificateBuilder.AppendLine($"<w:p><w:rPr><w:rFonts w:ascii=\"Source Sans Pro\"/><w:sz w:val=\"20\"/></w:rPr><w:t>{certificate.Year} - {certificate.CertificateName} - {certificate.Description}</w:t></w:p>");
            }
            docText = docText.Replace("AllCertificates", certificateBuilder.ToString());

            StringBuilder courseBuilder = new();
            foreach (var course in summary.Courses)
            {
                courseBuilder.AppendLine($"<w:p><w:rPr><w:rFonts w:ascii=\"Source Sans Pro\"/><w:sz w:val=\"20\"/></w:rPr><w:t>{course.Date.Year} - {course.CourseName} - {course.CourseDescription}</w:t></w:p>");
            }
            docText = docText.Replace("AllCourses", courseBuilder.ToString());
        }

        public async Task<string> UploadImageToBlobStorage(Stream imageStream, string extension)
        {
            string blobConnection = configuration.GetConnectionString("BlobStorageConnection");

            BlobServiceClient blobService = new(blobConnection);

            BlobContainerClient containerClient = blobService.GetBlobContainerClient("cvimagecontainer1");

            string blobName = Guid.NewGuid().ToString() + extension;
            BlobClient blobClient = containerClient.GetBlobClient(blobName);

            await blobClient.UploadAsync(imageStream, true);

            return blobClient.Uri.AbsoluteUri;
        }

    }
}
