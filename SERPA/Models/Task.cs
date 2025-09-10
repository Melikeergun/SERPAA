using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace SERPA.Models
{
    public class Task
    {
        public int TaskId { get; set; }

        [Required, StringLength(50)]
        public string Category { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        [Required, StringLength(500)]
        public string Description { get; set; }

        
        public bool IsCompleted { get; set; }
    }
}
