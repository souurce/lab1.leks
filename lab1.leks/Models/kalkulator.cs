using System;
using System.ComponentModel.DataAnnotations;

namespace lab1.leks.Models
{
    public class kalkulator
    {
        [Required]
        [Range(-32768, 32767)]
        public short Operand1 { get; set; }

        [Required]
        [Range(-32768, 32767)]
        public short Operand2 { get; set; }

        public string Operation { get; set; }
        public float Result { get; set; }
    }
}