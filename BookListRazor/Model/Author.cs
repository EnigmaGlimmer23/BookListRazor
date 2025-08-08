using Microsoft.AspNetCore.SignalR;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace BookListRazor.Model
{
    public class Author
    {
        [Key]
        public int id { get; set; }
        [Required]
        public string Name { get; set; }
        public string DOB { get; set; }
        public string Country { get; set; }

        public static implicit operator Author(List<Author> v)
        {
            throw new NotImplementedException();
        }
    }
}
