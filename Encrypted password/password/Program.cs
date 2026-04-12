using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Security.Cryptography;

namespace password
{
    class Program
    {
        static void Main(string[] args)
        {
            string s;           
            
            Console.WriteLine("Enter a password");
            s = Console.ReadLine();

            var encryptedPassword = Cryptography.ComputeHash(s);
            Console.WriteLine("Password: " + encryptedPassword);
            Console.ReadLine();
        }

        
        }
    }

