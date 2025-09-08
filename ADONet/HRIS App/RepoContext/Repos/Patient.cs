using Models;
using NPOI.SS.Formula.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repos.Repos
{
    public class Patient
    {
        public void Communicate<T>(T input)
        {
            if(input.GetType() == typeof(string))
            {
                //send email
            }
            else if(input.GetType() == typeof(Int64))
            {
                //send sms
            }
            else
            {
                throw new FormatException();
            }
        }
    }

    public class  PatientForm
    {
         Patient p = new Patient();
        
         public void MI()
         {
            p.Communicate<string>("test@gmail.com");
         }
    }
}
