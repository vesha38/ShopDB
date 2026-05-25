using MySqlConnector;

namespace ShopDB;

public class Menu
{

    InputHelper input = new InputHelper();
    MySqlConnection connection = new MySqlConnection(); //connection, который просто инициализируется и хранится

    private string[] options = ["Connect", "Disconnect", "Exit"];

    public void MainMenu()
    {

        //

        Console.WriteLine("===MAIN MENU===");
        for (int i = 0; i <= options.Length; i++)
        {

            Console.WriteLine($"{i + 1}. {options[i]}");

        }

        switch (input.GetInt())
        {

            case 1:
                {

                    // connect code
                    break;

                }
            case 2:
                {

                    //disconnect code
                    break;

                }
            default:
                {

                    Console.WriteLine("Error: no such option");
                    break;

                }

        }

    }

    public MySqlConnection Connect(MySqlConnection connection)
    { //а здесь передача этого connection в метод, чтобы провести подключение в методе

        string pswrd = input.GetString("Enter password");

        connection = new MySqlConnection(

            $"Server=localhost;User ID=root;Password={pswrd};Database=shopDB"

        );
        connection.Open();

        Console.WriteLine("Successfully connected");

        return connection;

    }

    public void Disconnect(MySqlConnection connection)
    {

        connection.Close();

        Console.WriteLine("Successfully disconnected");

    }

}

class Program
{
    static void Main(string[] args)
    {

        //

    }
}
