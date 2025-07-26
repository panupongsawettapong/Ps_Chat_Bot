using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations.Schema;

namespace BackOffice.Models
{
   [Table("questions")]
    public class Question
    {
        public int Id { get; set; }
        public string Question_Type { get; set; }
        public string Question_Title { get; set; }
        public string Question_Detail { get; set; }
        public string? User_Name { get; set; }
        public string? User_Contact { get; set; }
        public string? Attachment_Url { get; set; }
        public string? Priority { get; set; }
        public string? Source_Channel { get; set; }
        public string? Ai_Category { get; set; }
        public DateTime Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public string Status { get; set; }
    }
}