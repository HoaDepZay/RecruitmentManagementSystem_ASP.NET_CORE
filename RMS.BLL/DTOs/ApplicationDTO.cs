using System;

namespace RMS.BLL.DTOs
{
    public class ApplicationDTO
    {
        public string ApplicationId { get; set; }
        public string JobId { get; set; }
        public string CvId { get; set; }
        public string CoverLetter { get; set; }
        public string Status { get; set; }
        public DateTime? AppliedAt { get; set; }
    }
}
