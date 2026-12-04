using LptopCrd.Data;
using LptopCrd.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace LptopCrd.Controllers
{
  public class AdminProductController : Controller
  {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _webHostEnvironment;
        public AdminProductController(ApplicationDbContext context, IWebHostEnvironment webHostEnvironment)
        {
            _context = context;
            _webHostEnvironment = webHostEnvironment;
        }


        public IActionResult Index()
        {
        

            return View();
        }

        //public IActionResult => View();
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async  Task<IActionResult> Create(Product product)
        {
            if (product.Name?.Trim().ToLower()=="test")
            {
                ModelState.AddModelError("Name", "product Name cannot be 'test'");
            }
            DateTime createdDate = DateTime.Now;
            product.CreatedAt = createdDate;
            if (product.ImageFile !=null && product.ImageFile.Length>0)
            {
                //Get the wwwroot path from the environment
                string wwwRootPath = _webHostEnvironment.WebRootPath;
                //clean and generate unique file name 
                string originallFilename = Path.GetFileNameWithoutExtension(product.ImageFile.FileName.Replace(" ", "_")); //Remove spaces

                string extension = Path.GetExtension(product.ImageFile.FileName);
               
                string uniqueFileName = $"{originallFilename} _ {Guid.NewGuid():N}{ extension }"
                ;
                //Ensures the images/folder exists
                string imageFolder = Path.Combine(wwwRootPath, "images");
                if (!Directory.Exists(imageFolder))
                {

                    Directory.CreateDirectory(imageFolder);
                }
                //path to save the image physically
                string filePath = Path.Combine(imageFolder, uniqueFileName);
                //save to file servrr
                //
                using (var stream = new FileStream(filePath,FileMode.Create))
                {
                    await product.ImageFile.CopyToAsync(stream);
                }

                //save relative path
                product.ImagePath = "/Images/" + uniqueFileName;


                //verify file was saved - useful for debugging
                string confirmPath = Path.Combine(wwwRootPath,product.ImagePath.TrimStart('/'));
                if (!System.IO.File.Exists(confirmPath))
                {
                    throw new FileNotFoundException("Image was not saved correctly", confirmPath);
                }
                                              
            }
            if (ModelState.IsValid)
            {
                _context.products.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction();
            }
            else
            {
                return View( product);

            }




                                                                                                        
        }
                                                                                                                                                                      
    }
}
                                                                                                                                                               