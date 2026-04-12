using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using Dapper;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace DapperORMBlog
{
    public class Program : IContactRepository
    {

        static IDbConnection db = new SqlConnection(ConfigurationManager.ConnectionStrings["SqlServerConnString"].ConnectionString);
        static void Main(string[] args)
        {
            #region Get All Data()
            //Program p = new Program();
            //StringBuilder sb = new StringBuilder();
            //foreach (Contact contact in p.GetAll())
            //{
            //    sb.Append("Name : " + contact.FirstName + " " + contact.LastName);
            //    sb.AppendLine();
            //    sb.Append("Email : " + contact.Email);
            //    sb.AppendLine();

            //}
            //Console.WriteLine(sb.ToString());
            #endregion

            #region Get data based on id
            //StringBuilder sb = new StringBuilder();
            //Program p = new Program();
            //Console.Write("Enter Contact ID : ");
            //Contact contact = p.Find(Convert.ToInt32(Console.ReadLine()));
            //sb.Append("Name : " + contact.FirstName + " " + contact.LastName);
            //sb.AppendLine();
            //sb.Append("Email : " + contact.Email);
            //sb.AppendLine();
            //Console.WriteLine(sb.ToString());
            #endregion

            #region Update Firstname
            //Program p = new Program();
            //Console.WriteLine("Contact Updated with ID : {0} ", p.Update(new Contact { Id = 1, FirstName = "Updatefname", LastName = "updatelname" }).Id);
            #endregion

            #region Delete Record
            //Program p = new Program();
            //Console.Write("Enter ID to be deleted ");
            //int id = Convert.ToInt32(Console.ReadLine());
            //p.Remove(id);
            //Console.WriteLine("Record Deleted With ID {0}", id);
            #endregion

            #region Insert Single Object To Database
            //Contact c = new Contact();
            //Program p = new Program();
            //Console.WriteLine("Enter First Name : ");
            //c.FirstName = Console.ReadLine();
            //Console.WriteLine("Enter Last Name : ");
            //c.LastName = Console.ReadLine();
            //Console.WriteLine("Enter Email Address : ");
            //c.Email = Console.ReadLine();
            //Console.WriteLine("Enter Company Name: ");
            //c.Company = Console.ReadLine();
            //Console.WriteLine("Enter Title : ");
            //c.Title = Console.ReadLine();
            //Console.WriteLine("New Contact Created With ID {0} ", p.Add(c).Id);
            #endregion

            #region Get multiple Table data 
            //Program p = new Program();
            //Contact c = p.GetFullContact(2);
            //Console.WriteLine("Name  : {0} ", c.FirstName + c.LastName);
            //foreach (Address ad in c.Addresses)
            //    Console.WriteLine("Address : {0}", ad.StreetAddress + "  " + ad.City + "  " + ad.AddressType);
            //Console.WriteLine("Email Address {0}", c.Email);
            #endregion

            #region Get multiple Table data
            //Program p = new Program();
            //Contact c = p.GetFullContactBySp(2);
            //Console.WriteLine("Name  : {0} ", c.FirstName + c.LastName);
            //foreach (Address ad in c.Addresses)
            //    Console.WriteLine("Address : {0}", ad.StreetAddress + "  " + ad.City + "  " + ad.AddressType);
            //Console.WriteLine("Email Address {0}", c.Email);
            #endregion

            #region Insert Dynamic Object To Database
            //dynamic c = new Contact();
            //Program p = new Program();
            //Console.WriteLine("Enter First Name : ");
            //c.FirstName = Console.ReadLine();
            //Console.WriteLine("Enter Last Name : ");
            //c.LastName = Console.ReadLine();
            //Console.WriteLine("Enter Email Address : ");
            //c.Email = Console.ReadLine();
            //Console.WriteLine("Enter Company Name: ");
            //c.Company = Console.ReadLine();
            //Console.WriteLine("Enter Title : ");
            //c.Title = Console.ReadLine();
            //Console.WriteLine("New Contact Created With ID {0} ", p.dynamicspcall(c).Id);
            #endregion

            Console.ReadLine();
        }
        public Contact dynamicspcall(Contact con)
        {
            var parameter = new DynamicParameters();
            parameter.Add("@Id",con.Id,dbType: DbType.Int32,direction:ParameterDirection.InputOutput);
            parameter.Add("@FirstName", con.FirstName);
            parameter.Add("@LastName", con.LastName);
            parameter.Add("@Company", con.Company);
            parameter.Add("@Title", con.Title);
            parameter.Add("@Email", con.Email);

            db.Execute("SaveContact",parameter,commandType:CommandType.StoredProcedure);
            //To get new created ID back
            con.Id = parameter.Get<int>("@Id");
            return con;

        }
        public Contact GetFullContactBySp(int id)
        {
            using (var multipleresult = db.QueryMultiple("sp_GetContact_Address", new { id = id }, commandType: CommandType.StoredProcedure))
            {
                var contact = multipleresult.Read<Contact>().SingleOrDefault();
                var Addresses = multipleresult.Read<Address>().ToList();
                if (contact != null && Addresses != null)
                {
                    contact.Addresses.AddRange(Addresses);
                }
                return contact;
            }

        }
        public Contact GetFullContact(int id)
        {
            string query = "select * from contacts where id = @id ; select * from addresses where ContactId = @id;";
            using (var multipleresult = db.QueryMultiple(query, new { id = id }))
            {
                var contact = multipleresult.Read<Contact>().SingleOrDefault();
                var Addresses = multipleresult.Read<Address>().ToList();
                if (contact != null && Addresses != null)
                {
                    contact.Addresses.AddRange(Addresses);
                }
                return contact;
            }

        }
        public Contact Add(Contact contact)
        {
            string query = @"Insert into contacts values (@FirstName , @LastName, @Email , @Company , @Title);
            select Cast(Scope_Identity() as int)";
            int id = db.Query<int>(query, contact).Single();
            contact.Id = id;
            return contact;
        }
        public System.Collections.Generic.List<Contact> GetAll()
        {
            string query = "select * from contacts";
            return (List<Contact>)db.Query<Contact>(query);
        }
        public Contact Find(int id)
        {
            string query = "select * from contacts where id = @id";
            return (Contact)db.Query<Contact>(query, new { id = id }).SingleOrDefault();
        }
        public Contact Update(Contact contact)
        {
            string query = "update contacts set FirstName = '" + contact.FirstName + "' , LastName = '" + contact.LastName + "' where id = @id";
            int i = db.Execute(query, new { id = contact.Id });
            contact.Id = i;
            return contact;
        }
        public void Remove(int id)
        {
            string query = "delete from contacts where id = @id";
            int i = db.Execute(query, new { id = id });
        }

    }
}
