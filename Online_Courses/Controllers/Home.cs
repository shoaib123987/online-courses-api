using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Online_Courses.Helper;
using Online_Courses.Models;
using Online_Courses.Models.Dtos;
using static System.Net.Mime.MediaTypeNames;
using Razorpay.Api;
using System.Text.Json;

//This is Master branch i will not work in this i will work on Developer_1



namespace Online_Courses.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Home : ControllerBase
    {
        private readonly OnlineCoursesContext db;

        private readonly RazorpayClient _razorpayClient;

        private readonly string key = "rzp_test_R981BYlbaAJaFm";
        private readonly string secret = "2jUqsMheZtZ42bZaR7dyLlBK";

        public Home(OnlineCoursesContext db)
        {
            this.db = db;
            _razorpayClient = new RazorpayClient(key, secret);
        }

        [HttpGet("crousel")]

        public async Task<ActionResult> getData()
        {
            var data = await db.Crousels.ToListAsync();
            return Ok(data);
        }

        [HttpPost("crousel")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> setData([FromForm] Crousel data,  IFormFile image)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

            string imageName = await ImageHelper.UploadImageAsync(image, folderPath);

            data.Image = imageName; // Set ho gaya model me image ka naam

            await db.Crousels.AddAsync(data);
            await db.SaveChangesAsync();
            return Ok();
        }


        [HttpGet("about")]

        public async Task<ActionResult> aboutGet()
        {
            var data=await db.Abouts.ToListAsync();
            return Ok(data);
        }

        [HttpPost("about")]
        [Consumes("multipart/form-data")]

        public async Task<ActionResult> aboutSet([FromForm] About data, IFormFile img)
        {
          

                string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

                string imageName = await ImageHelper.UploadImageAsync(img, folderPath);

                data.AboutImg = imageName;
          

            await db.Abouts.AddAsync(data);
            await db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("register")]
        [Consumes("multipart/form-data")]

        public async Task<ActionResult> Register([FromForm] Register data, IFormFile img)
        {

            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

            string imageName = await ImageHelper.UploadImageAsync(img, folderPath);

            data.Profileimg = imageName;

            await db.Registers.AddAsync(data);
            await db.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(Register data)
        {
            var user = await db.Registers
          .FirstOrDefaultAsync(u => u.Email == data.Email && u.Password == data.Password);
            HttpContext.Session.SetString("userEmail", user.Email);

            return Ok(new
            {
                message = "Login successful",
                user = new
                {
                    user.Id,
                    user.Name,
                    user.Email,
                    user.Profileimg
                }
            });
        }


        [HttpPost("logout")]
        public async Task<ActionResult> Logout()
        {
            if (HttpContext.Session.GetString("userEmail") != null)
            {
                HttpContext.Session.Clear(); // ✅ This clears all session data
               
            }

            return Ok();
        }


        [HttpPost("subjects")]
        [Consumes("multipart/form-data")]

        public async Task<ActionResult> Setsubject([FromForm] ExploreSubject data, IFormFile img)
        {
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

            string imageName = await ImageHelper.UploadImageAsync(img, folderPath);

            data.CImg = imageName;

            await db.ExploreSubjects.AddAsync(data);
            await db.SaveChangesAsync();
            return Ok();
        }

        [HttpGet("subject")]
        public async Task<ActionResult> Getsubject()
        {
            var data = await db.ExploreSubjects.ToListAsync();
            return Ok(data);
        }


        [HttpPost("acCourses")]
        [Consumes("multipart/form-data")]

        public async Task<ActionResult> acCourses([FromForm] Course data, IFormFile img)
        {

            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");

            string imageName = await ImageHelper.UploadImageAsync(img, folderPath);

            data.CourseImg = imageName;

            await db.Courses.AddAsync(data);
            await db.SaveChangesAsync();
            return Ok();

        }

        [HttpGet("acCourses")]
        public async Task<ActionResult> getacCourses()
        {
            var data = await db.Courses.ToListAsync();

            return Ok(data);
        }

        [HttpPost("coursevedio")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult> CourseVedio([FromForm] CourseVideoDto dto)
        {
            if (dto.Ved == null || dto.Ved.Length == 0)
                return BadRequest(new { message = "Video file is required" });

            // Folder path banate hain
            string folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "Uploads");
            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            // File ka unique naam
            string fileName = Guid.NewGuid().ToString() + Path.GetExtension(dto.Ved.FileName);
            string filePath = Path.Combine(folderPath, fileName);

            // File save karna
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await dto.Ved.CopyToAsync(stream);
            }

            // DB me save karna
            var video = new CourseVideo
            {
                Id = dto.Id,                // course ke sath link
                Heading = dto.Heading,      // form se aaya heading
                Title = dto.Title,          // form se aaya title
                VideoPath = fileName
            };

            await db.CourseVideos.AddAsync(video);
            await db.SaveChangesAsync();

            return Ok(new
            {
                message = "Course video uploaded successfully",
                videoId = video.Id,
                heading = video.Heading,
                title = video.Title,
                videoPath = video.VideoPath
            });
        }



        // GET api/Home/coursevedio/{courseId}
        [HttpGet("coursevedio/{courseId}")]
        public async Task<IActionResult> GetCourseVideoByCourseId(int courseId)
        {
            try
            {
                var videos = await db.CourseVideos
                                           .Where(v => v.Id == courseId)
                                           .ToListAsync();

                if (videos == null || !videos.Any())
                    return NotFound(new { message = "No videos found for this course" });

                return Ok(videos);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Something went wrong", error = ex.Message });
            }
        }

        //create order

        [HttpPost("create-order")]
        public IActionResult CreateOrder([FromBody] PurchaseDto purchaseDto)
        {
            try
            {
                if (purchaseDto.Amount <= 0)
                    return BadRequest(new { message = "Invalid amount" });

                // Check if user already purchased and paid
                var existingPurchase = db.Purchases
                    .FirstOrDefault(p => p.UserId == purchaseDto.UserId
                                      && p.CourseId == purchaseDto.CourseId
                                      && p.Status == "Paid");

                if (existingPurchase != null)
                {
                    return BadRequest(new { message = "You have already purchased this course." });
                }

                var options = new Dictionary<string, object>
        {
            { "amount", purchaseDto.Amount * 100 }, // in paise
            { "currency", "INR" },
            { "payment_capture", 1 }
        };

                // Create Razorpay order
                Order order = _razorpayClient.Order.Create(options);

                // DTO → Entity
                var purchase = new Purchase
                {
                    UserId = purchaseDto.UserId,
                    CourseId = purchaseDto.CourseId,
                    CnameId = purchaseDto.CnameId,
                    Amount = purchaseDto.Amount,
                    Status = "Pending",
                    TransactionId = order["id"].ToString(),
                    PurchaseDate = DateTime.Now
                };

                // Save purchase in DB
                db.Purchases.Add(purchase);
                db.SaveChanges();

                return Ok(new
                {
                    orderId = order["id"],
                    purchaseId = purchase.PurchaseId,
                    amount = purchase.Amount * 100
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }



        [HttpPut("update-status/{purchaseId}")]
    public IActionResult UpdateStatus(int purchaseId, [FromBody] JsonElement data)
    {
        var purchase = db.Purchases.FirstOrDefault(p => p.PurchaseId == purchaseId);
        if (purchase == null) return NotFound();

        if (data.TryGetProperty("status", out JsonElement statusElement))
        {
            purchase.Status = statusElement.GetString();
        }
        else
        {
            return BadRequest(new { message = "Status not provided" });
        }

        db.SaveChanges();
        return Ok(purchase);
    }




    //web hooks

    [HttpGet("dashboard/{userId}")]
        public async Task<IActionResult> GetUserDashboard(int userId)
        {
            // Step 1: Paid purchases of user + match CourseId (CnameId se)
            var purchases = await db.Purchases
                .Where(p => p.UserId == userId
                            && p.Status == "paid"
                            && p.CnameId == p.Course.Id) // Ensure course id matches
                .Include(p => p.Course) // Purchase ke Course
                .ThenInclude(c => c.CourseVideos) // Course ke videos
                .ToListAsync();

            if (!purchases.Any())
                return NotFound("No purchased courses found.");

            // Step 2: map Course data
            var courses = purchases
                .Select(p => p.Course)
                .Select(v => new
                {
                    v.Id,
                    v.EsId,
                    v.CourseImg,
                    v.Duration,
                    v.Price,
                    v.Subjects,
                    v.Popular
                })
                .ToList();

            return Ok(courses);
        }





    }
}
