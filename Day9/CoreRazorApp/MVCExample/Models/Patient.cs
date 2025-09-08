using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MVCExample.Models;

namespace MVCExample.Data
{
    public class Patient
    {
        //state and behaviour
        //fields, properties - state
        //methods, constructors, destructors - behaviour

        //CRUD -Crreate, Read, Update, delete
        //Create


        public int Id { get; set; }
        public string Name { get; set; }
        public string Allergies { get; set; }


    }
}
