namespace Online_Courses.Models.Dtos
{
    public class PurchaseDto
    {


        public int PurchaseId { get; set; }

        public int UserId { get; set; }

        public int CourseId { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; }

        public string? TransactionId { get; set; }


        public int? CnameId { get; set; }
        public DateTime? PurchaseDate { get; set; }


    }
}
