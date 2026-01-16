using System;
using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata.Ecma335;
using System.Text.Json;
using System.Text.RegularExpressions;

public class User
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Password { get; set; }
}

class Program
{
    public static void Main(string[] args)
    {
        try
        {
            string? firstName, lastName, email, password, ConfirmPassword, confirmationButton;
            Console.WriteLine("In any time you can Press (e) to exit");

            do
            {
                Console.WriteLine("First name : ");
                firstName = Console.ReadLine();
                if(firstName == "e") return;
            } while (!CheckName(firstName));

            do
            {
                Console.WriteLine("Last name : ");
                lastName = Console.ReadLine();
                if (lastName == "e") return;
            } while (!CheckName(lastName));


            do
            {
                Console.WriteLine("Email : ");
                email = Console.ReadLine();
                if (email == "e") return;
            } while (!CheckEmail(email));


            do
            {
                Console.WriteLine("Password : ");
                password = Console.ReadLine();
                if (password == "e") return;
            } while (!CheckPassword(password));


            do
            {
                Console.WriteLine("Confirm password : ");
                ConfirmPassword = Console.ReadLine();
                if (ConfirmPassword == "e") return;
            } while (!IsValidPassword(password, ConfirmPassword));
            

            Console.WriteLine("Press (y) to confirm or any character to cancel:");
            confirmationButton = Console.ReadLine();
            if (!CheckConfirmationButton(confirmationButton)) return;

            PrintData(firstName, lastName, email, password);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    // ---------------- Methods ----------------

    static bool CheckName(string name)
    {
        //string nameRegex = @"^[A-Za-z]+$";

        if (string.IsNullOrWhiteSpace(name))
            return false;

        //if (!Regex.IsMatch(name, nameRegex))
        //    throw new Exception("Name is not valid");

        for (int i = 0; i < name.Length; i++)
        {
            if (!char.IsLetter(name[i]))
            {
                Console.WriteLine("Name is invalid. Only letters are allowed.");
                return false;
            }
        }

        return true;
    }

    static bool CheckEmail(string email)
    {
        //string emailRegex = @"^[A-Za-z0-9+_.-]+@[A-Za-z0-9.-]+$";

        if (string.IsNullOrWhiteSpace(email))
            return false;

        //if (!Regex.IsMatch(email, emailRegex))
        //    throw new Exception("Email is not valid");
        var emailAttr = new EmailAddressAttribute();
        if (!emailAttr.IsValid(email))
        {
            Console.WriteLine("Email format is invalid.");
            return false;
        }
        return true;
    }

    static bool CheckPassword(string password)
    {
        //string passwordRegex = @"^[A-Za-z0-9]{8,}$";

        if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
            return false;

        //if (!Regex.IsMatch(password, passwordRegex))
        //    throw new Exception("Password must be at least 8 letters or numbers");

        bool hasUpper = false;
        bool hasLower = false;
        bool hasDigit = false;

        foreach (char c in password)
        {
            if (char.IsUpper(c)) hasUpper = true;
            else if (char.IsLower(c)) hasLower = true;
            else if (char.IsDigit(c)) hasDigit = true;
        }

        if(hasUpper && hasLower && hasDigit){
            return true;
        }
        Console.WriteLine("Password must contain upper, lower letters and numbers.");
        return false;

    }

    static bool IsValidPassword(string password, string confirmPassword)
    {
        if (password != confirmPassword)
        {
            Console.WriteLine("Passwords do not match.");
            return false;
        }
        return true;
    }

    static bool CheckConfirmationButton(string confirmationButtonAnswer)
    {
        if(confirmationButtonAnswer != null && confirmationButtonAnswer.ToLower() == "y")
        {
            return true;
        } 
        return false;
    }

    static void SaveUserToFile(User user, string filePath)
    {
        List<User> users;

        //Console.WriteLine("Saving to: " + Path.GetFullPath(filePath));
        

        if (File.Exists(filePath))
        {
            try
            {
                string existingJson = File.ReadAllText(filePath);
                users = JsonSerializer.Deserialize<List<User>>(existingJson) ?? new List<User>();
            }
            catch
            {
                users = new List<User>();
            }
        }
        else
        {
            users = new List<User>();
        }

        users.Add(user);

        string jsonString = JsonSerializer.Serialize(
            users,
            new JsonSerializerOptions { WriteIndented = true }
        );

        File.WriteAllText(filePath, jsonString);
    }


    static void PrintData(string firstName, string lastName, string email, string password)
    {
        User user = new User
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            Password = password
        };

        string filePath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "..\\..\\..\\users.json"
        );

        SaveUserToFile(user, filePath);

        Console.WriteLine($"Name : {user.FirstName + " " + user.LastName} \nEmail : {user.Email}");

    }
}
