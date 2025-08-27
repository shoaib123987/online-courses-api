namespace Online_Courses.Models.Dtos
{
    public class CourseVideoDto
    {

        public int Id { get; set; }   // course id
        public string Heading { get; set; }
        public string Title { get; set; }

        // file upload ke liye
        public IFormFile Ved { get; set; }
    }
}
