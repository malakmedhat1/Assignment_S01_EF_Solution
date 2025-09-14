using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_S01_EF.Models
{
    #region By Convention
    //internal class Course
    //{
    //    public int Id { get; set; }
    //    public string? Name { get; set; }
    //    public int Duration { get; set; }
    //    public string? Description { get; set; }
    //    public int Top_ID { get; set; }
    //} 
    #endregion

    #region Data Annotation
    [Table("Courses")]
    internal class Course
    {
        [Key]
        public int Id { get; set; }
        
        [Required]
        [Column(TypeName = "varchar")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "Student Name Must Be At Most 50 Char and At Least 3 Char")]
        public string? Name { get; set; }
        public int Duration { get; set; }
        public string? Description { get; set; }
        public int Top_ID { get; set; }
    }
    #endregion
}
