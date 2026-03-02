using System.Data.SqlClient;
using System.Text;

namespace adonet_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string connectionString = @"Data Source=DESKTOP-KH6I2UN\SQLEXPRESS;Initial Catalog=SportShop;Integrated Security=True;Connect Timeout=5;Encrypt=False;TrustServerCertificate=True;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";
            SqlConnection con = new SqlConnection(connectionString);
            con.Open();
            Console.WriteLine("Connected success!!!!");

            //Console.WriteLine("\n--EMPLOYEES--\n");

            //string cmdCommand = @"SELECT * FROM Employees;";
            //SqlCommand command = new SqlCommand(cmdCommand, con);

            //SqlDataReader reader = command.ExecuteReader();
            //Console.OutputEncoding = Encoding.UTF8;

            //for (int i = 0; i < reader.FieldCount; i++)
            //{
            //    Console.Write($"{reader.GetName(i),-27}");
            //}
            //Console.WriteLine("\n------------------------------------------------------------------------------------------------------------------------");
            //while (reader.Read())
            //{
            //    for (int i = 0; i < reader.FieldCount; i++)
            //    {
            //        Console.Write($"{reader[i],-27}");
            //    }
            //    Console.WriteLine();
            //}





            //Console.WriteLine("\n--CLIENTS--\n");

            //string cmdCommand = @"SELECT * FROM Clients;";
            //SqlCommand command = new SqlCommand(cmdCommand, con);

            //SqlDataReader reader = command.ExecuteReader();
            //Console.OutputEncoding = Encoding.UTF8;

            //for (int i = 0; i < reader.FieldCount; i++)
            //{
            //    Console.Write($"{reader.GetName(i),-17}");
            //}
            //Console.WriteLine("\n------------------------------------------------------------------------------------------------------------------------");
            //while (reader.Read())
            //{
            //    for (int i = 0; i < reader.FieldCount; i++)
            //    {
            //        Console.Write($"{reader[i],-17}");
            //    }
            //    Console.WriteLine();
            //}




            //Відобразити інформацію про продажі, які виконав певний продавець по імені та прізвищу


            //string cmdCommand = @"select    e.FullName as Employee,
            //                          p.Name as Product,
            //                          s.Price,
            //                          s.Quantity
            //                    from Employees as e join Salles as s on e.Id = s.EmployeeId
            //                         join Products as p on p.Id = s.ProductId
            //                    where e.FullName = 'Ярощук Іван Петрович'";
            //SqlCommand command = new SqlCommand(cmdCommand, con);

            //SqlDataReader reader = command.ExecuteReader();
            //Console.OutputEncoding = Encoding.UTF8;

            //for (int i = 0; i < reader.FieldCount; i++)
            //{
            //    Console.Write($"{reader.GetName(i),-23}");
            //}
            //Console.WriteLine("\n--------------------------------------------------------------------------------------------");
            //while (reader.Read())
            //{
            //    for (int i = 0; i < reader.FieldCount; i++)
            //    {
            //        Console.Write($"{reader[i],-23}");
            //    }
            //    Console.WriteLine();

            //}


            //Відобразити інформацію про продажі на суму більше зазначеної


            //string cmdCommand = @"select e.FullName, SUM(s.Price * s.Quantity) as TotalSale
            //                        from Salles as s join Employees as e on e.Id=s.EmployeeId
            //                        group by e.FullName
            //                        having SUM(s.Price*s.Quantity)>1000;";
            //SqlCommand command = new SqlCommand(cmdCommand, con);

            //SqlDataReader reader = command.ExecuteReader();
            //Console.OutputEncoding = Encoding.UTF8;

            //for (int i = 0; i < reader.FieldCount; i++)
            //{
            //    Console.Write($"{reader.GetName(i),-30}");
            //}
            //Console.WriteLine("\n--------------------------------------------------------------------------------------------");
            //while (reader.Read())
            //{
            //    for (int i = 0; i < reader.FieldCount; i++)
            //    {
            //        Console.Write($"{reader[i],-30}");
            //    }
            //    Console.WriteLine();

            //}


            //Відобразити найдорожчу та найдешевшу покупку певного покупця по імені та прізвищу

            //Console.WriteLine("The most expensive sale :: ");
            //string cmdCommand = @"select top 1 c.FullName, 
            //                                    p.Name, 
            //                                    s.Price * s.Quantity as Sumary
            //                    from Clients as c join Salles as s on c.Id=s.ClientId
					       //                         join Products as p on p.id = s.ProductId
            //                    where c.FullName = 'Романчук Людмила Степанівна'
            //                    order by Sumary desc;";
            //SqlCommand command = new SqlCommand(cmdCommand, con);

            //SqlDataReader reader = command.ExecuteReader();
            //Console.OutputEncoding = Encoding.UTF8;

            //for (int i = 0; i < reader.FieldCount; i++)
            //{
            //    Console.Write($"{reader.GetName(i),-30}");
            //}
            //Console.WriteLine("\n--------------------------------------------------------------------------------------------");
            //while (reader.Read())
            //{
            //    for (int i = 0; i < reader.FieldCount; i++)
            //    {
            //        Console.Write($"{reader[i],-30}");
            //    }
            //    Console.WriteLine();

            //}


            //Console.WriteLine("The most cheap sale :: ");
            //string cmdCommand = @"select top 1 c.FullName, 
            //                                    p.Name, 
            //                                    s.Price * s.Quantity as Sumary
            //                    from Clients as c join Salles as s on c.Id=s.ClientId
					       //                         join Products as p on p.id = s.ProductId
            //                    where c.FullName = 'Романчук Людмила Степанівна'
            //                    order by Sumary asc;";
            //SqlCommand command = new SqlCommand(cmdCommand, con);

            //SqlDataReader reader = command.ExecuteReader();
            //Console.OutputEncoding = Encoding.UTF8;

            //for (int i = 0; i < reader.FieldCount; i++)
            //{
            //    Console.Write($"{reader.GetName(i),-30}");
            //}
            //Console.WriteLine("\n--------------------------------------------------------------------------------------------");
            //while (reader.Read())
            //{
            //    for (int i = 0; i < reader.FieldCount; i++)
            //    {
            //        Console.Write($"{reader[i],-30}");
            //    }
            //    Console.WriteLine();

            //}

            reader.Close();
        }
    }
}
