using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.IO;
using WhatsappBusiness.CloudApi;
using WhatsappBusiness.CloudApi.Configurations;
using WhatsappBusiness.CloudApi.Interfaces;
using WhatsappBusiness.CloudApi.Media.Requests;
using WhatsappBusiness.CloudApi.Messages.Requests;
using WhatsappCloudApp.Server.Data;
using WhatsappCloudApp.Server.Service.Conversation_Service;
using WhatsappCloudApp.Server.Service.ExcelService;
using WhatsappCloudApp.Server.Service.Files_service;
using WhatsappCloudApp.Server.Service.Meta_Service;
using WhatsappCloudApp.Server.Service.QrMessage_Service;
using WhatsappCloudApp.Shared;

namespace WhatsappCloudApp.Server.Controllers
{
    [DisableRequestSizeLimit]

    
    public class UploadController : Controller
    {
        private readonly IHostEnvironment _environment;
        private readonly IConversationService _service;
        private readonly IMessageService _messageService;
        private readonly IFilesService _filesService;
        private readonly WhatsAppBusinessCloudApiConfig _businessCloudApiConfig;
        private readonly IMetaService _metaService;
        private IWhatsAppBusinessClient _businessClient;
        private readonly DataContext _dataContext;
        private readonly IExcelService _excelService;
        private readonly IQrMessageService _qrMessageService;

        public UploadController(IHostEnvironment environment,IFilesService filesService,
            WhatsAppBusinessCloudApiConfig businessCloudApiConfig,IMetaService metaService,

            IWhatsAppBusinessClient businessClient,DataContext dataContext,

            IExcelService excelService,IQrMessageService qrMessageService)
        {
            _environment = environment;
            
            _filesService = filesService;
            _businessCloudApiConfig = businessCloudApiConfig;
            _metaService = metaService;
            _businessClient = businessClient;
            _dataContext = dataContext;
            _excelService = excelService;
            _qrMessageService = qrMessageService;
        }

        

        [HttpPost("upload/{id}")]
        public async Task<IActionResult> Post( IFormFile file,string id)
        {
           await _metaService.configWhat(id);
            var rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files",id, "MediaUploads");

            // Log the current rootPath
            

            if (!Directory.Exists(rootPath))
            {
                Directory.CreateDirectory(rootPath);
            }

            var filePath = Path.Combine(rootPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var myfil = new MyEntityWithFile { filePath = filePath ,filename=file.FileName,ContentType=file.ContentType};

            await _dataContext.MyEntityWithFiles.AddAsync(myfil);

            await _dataContext.SaveChangesAsync();
            
            var uploadMediaRequest = new UploadMediaRequest
            {

                File = filePath,
                Type = file.ContentType
               
            };
            var uploadMediaResult = await _metaService._businessClient.UploadMediaAsync(uploadMediaRequest);

            MediaResponeForWtp mediaResponeForWtp= new MediaResponeForWtp { mediaid= uploadMediaResult.MediaId,mediatype=file.ContentType,filename=file.FileName,fileid=myfil.Id};
            GC.Collect();
            
            return Ok(mediaResponeForWtp);
        }


        [HttpPost("excelcontact/{id}")]
        public async Task<IActionResult> UploadContacts(IFormFile file,int id)
        {
            if (file == null || file == null || file.Length == 0)
                return BadRequest("Invalid file.");

            List<Contact> contacts = await ReadExcel(file.OpenReadStream());
			await _excelService.AddExcelContact(contacts,id);

            contacts=contacts.Select(x => new Contact
            {
                Id = x.Id,
                IdProject = x.IdProject,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Email = x.Email,
                Phones = x.Phones
                
            }).ToList();
            return Ok(contacts);
        }
		[HttpPost("excelfoundcontact")]
		public async Task<IActionResult> FoundContacts(IFormFile file)
		{
			if (file == null || file == null || file.Length == 0)
				return BadRequest("Invalid file.");

			List<Contact> contacts = await ReadExcel(file.OpenReadStream());
            foreach(Contact contact in contacts)
            {
                Console.WriteLine(contact.Phones[0].Numberphone);
            }
            contacts=await _excelService.FoundContacts(contacts);


			return Ok(contacts);
		}

		[HttpGet("download/{Id}")]
        public async Task<ActionResult<MediaResponeForWtp>> Download(int Id)
        {
            var fileData = await _filesService.GetFileData(Id);

            if (fileData == null)
            {
                return NotFound(); // or handle the scenario when the file is not found
            }

            try
            {
                
                    return PhysicalFile(fileData.filePath, fileData.ContentType, fileData.filename);
                
            }
            catch (Exception ex)
            {
                // Handle any exceptions that may occur during file stream operations
                // Log the exception or return an appropriate error response
                return StatusCode(500, $"Internal Server Error: {ex.Message}");
            }


        }
        [HttpPost("uploadaudio")]
        public async Task<IActionResult> UploadAudio(IFormFile file)
        {
            var rootPath = Path.Combine(_environment.ContentRootPath, "Application_Files", "teamconv", "MediaUploads");

            // Log the current rootPath


            if (!Directory.Exists(rootPath))
            {
                Directory.CreateDirectory(rootPath);
            }

            var filePath = Path.Combine(rootPath, file.FileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var myfil = new MyEntityWithFile { filePath = filePath, filename = file.FileName, ContentType = file.ContentType };

            await _dataContext.MyEntityWithFiles.AddAsync(myfil);

            await _dataContext.SaveChangesAsync();



            GC.Collect();

            return Ok(myfil.Id.ToString());
        }

        [HttpGet("generateExcel")]
        public IActionResult GenerateExcel()
        {
            // This method should return your contacts data
            var stream = GenerateExcelStream();

            // Set content type and attachment filename
            return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "contacts.xlsx");
        }
        

        private async Task<List<Contact>> ReadExcel(Stream fileStream)
        {
            List<Contact> contacts = new List<Contact>();
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(fileStream))
            {
                var worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++)
                {

                    if (string.IsNullOrEmpty(worksheet.Cells[row, 2].Value?.ToString()) &&
                        string.IsNullOrEmpty(worksheet.Cells[row, 3].Value?.ToString()) &&
                        string.IsNullOrEmpty(worksheet.Cells[row, 5].Value?.ToString()))
                    {
                        break;
                    }
                    //var phones=new List<Shared.Phone>();
                    //int i = 5;
                    //while(string.IsNullOrEmpty(worksheet.Cells[row, i].Value?.ToString()))
                    //{
                    //    phones.Add(new Shared.Phone { Numberphone = worksheet.Cells[row, i].Value?.ToString() });
                    //    i++;
                    //}


                    contacts.Add(new Contact
                    {
                        IdProject = worksheet.Cells[row, 1].Value?.ToString(),
                        FirstName = worksheet.Cells[row, 2].Value?.ToString(),
                        LastName = worksheet.Cells[row, 3].Value?.ToString(),
                        Email = worksheet.Cells[row, 4].Value?.ToString(),
                        Phones=new List<Shared.Phone> { new Shared.Phone { Numberphone = worksheet.Cells[row, 5].Value?.ToString() } }
                        // You may need to handle Phones here based on your structure

                    }) ;
                    
                }
            }
           
            return contacts;
        }

        private Stream GenerateExcelStream()
        {
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Contacts");

                // Write header row
                var properties = typeof(Contact).GetProperties();
                for (int i = 1; i < properties.Length; i++)
                {
                    worksheet.Cells[1, i ].Value = properties[i].Name;
                }

                // Auto fit columns
                worksheet.Cells.AutoFitColumns();

                var stream = new MemoryStream(package.GetAsByteArray());
                return stream;
            }
        }


        


       

    }


    
    
}

