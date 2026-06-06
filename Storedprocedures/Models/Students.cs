using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Storedprocedures.Models
{
    public class Students
    {
        public int Id { get; set; } 
        public string Name { get; set; }    
        public int Age { get; set; }
        public string Gender { get; set; }

        public string Standard { get; set; }    
        public string College { get; set; } 
    }
}