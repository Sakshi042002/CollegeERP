using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace ERPLoginSystem.Models
{
    public class FeesModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string StudentName { get; set; }

        [Required]
        public string EnrollmentNumber { get; set; }

        [Required]
        public decimal AmountPaid { get; set; }

        [Required]
        public decimal TotalFees { get; set; }

        [Required]
        public DateTime PaymentDate { get; set; }
    }
}