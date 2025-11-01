using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CustomerCRUDApp
{
    internal class Program
    {
        static string cs = ConfigurationManager.ConnectionStrings["DBCS"].ConnectionString;

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== CUSTOMER CRUD APPLICATION =====");
                Console.WriteLine("1. Insert Customer");
                Console.WriteLine("2. Display All Customers");
                Console.WriteLine("3. Update Customer");
                Console.WriteLine("4. Delete Customer");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");
                int choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        InsertCustomer();
                        break;
                    case 2:
                        GetAllCustomers();
                        break;
                    case 3:
                        UpdateCustomer();
                        break;
                    case 4:
                        DeleteCustomer();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }
            }
        }

        static void InsertCustomer()
        {
            Console.Write("Enter Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter Address: ");
            string address = Console.ReadLine();
            Console.Write("Enter City: ");
            string city = Console.ReadLine();
            Console.Write("Enter PinCode: ");
            int pincode = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter Balance: ");
            double balance = Convert.ToDouble(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "INSERT INTO CustomerDetail (Name, Address, City, PinCode, Balance) VALUES (@Name, @Address, @City, @PinCode, @Balance)";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@City", city);
                cmd.Parameters.AddWithValue("@PinCode", pincode);
                cmd.Parameters.AddWithValue("@Balance", balance);
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine(rows > 0 ? "Customer added successfully!" : "Insert failed!");
            }
        }

        static void GetAllCustomers()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "SELECT * FROM CustomerDetail";
                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader rdr = cmd.ExecuteReader();
                Console.WriteLine("\n--- All Customers ---");
                while (rdr.Read())
                {
                    Console.WriteLine($"ID: {rdr["Id"]}, Name: {rdr["Name"]}, Address: {rdr["Address"]}, City: {rdr["City"]}, PinCode: {rdr["PinCode"]}, Balance: {rdr["Balance"]}");
                }
            }
        }

        static void UpdateCustomer()
        {
            Console.Write("Enter Customer ID to Update: ");
            int id = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter New Name: ");
            string name = Console.ReadLine();
            Console.Write("Enter New Address: ");
            string address = Console.ReadLine();
            Console.Write("Enter New City: ");
            string city = Console.ReadLine();
            Console.Write("Enter New PinCode: ");
            int pincode = Convert.ToInt32(Console.ReadLine());
            Console.Write("Enter New Balance: ");
            double balance = Convert.ToDouble(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "UPDATE CustomerDetail SET Name=@Name, Address=@Address, City=@City, PinCode=@PinCode, Balance=@Balance WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Address", address);
                cmd.Parameters.AddWithValue("@City", city);
                cmd.Parameters.AddWithValue("@PinCode", pincode);
                cmd.Parameters.AddWithValue("@Balance", balance);
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine(rows > 0 ? "Customer updated successfully!" : "Update failed!");
            }
        }

        static void DeleteCustomer()
        {
            Console.Write("Enter Customer ID to Delete: ");
            int id = Convert.ToInt32(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(cs))
            {
                string query = "DELETE FROM CustomerDetail WHERE Id=@Id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Id", id);
                con.Open();
                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine(rows > 0 ? "Customer deleted successfully!" : "Delete failed!");
            }
        }
    }
}
