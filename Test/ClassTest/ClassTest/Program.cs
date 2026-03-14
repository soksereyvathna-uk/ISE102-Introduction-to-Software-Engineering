/*
 * ISE102 - Assessment 2 - Task 1 & Task 2
 * Group 7
 * Student Name: Jiuding Zhao, Mannat, Soksereyvathna Uk
 * Student ID: A00059934,           ,              ,
 *
 * Description:
 * This program allows users to sign up and log in to a simple banking app.
 * It validates user inputs and uses password encryption for better security.
 * During signup, the password is shown, and users must confirm it.
 * During login, the password is hidden using Console.ReadKey().
 * After login, a main menu appears showing banking options.
 *
 * Reference:
 * Microsoft. (n.d.). Console.ReadKey Method. Microsoft Learn. 
 * https://learn.microsoft.com/en-us/dotnet/api/system.console.readkey
 */

using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace BankingApp

// === Supporting Function - Password Hashing ===
{
    // This class stores the user's personal data
    public class User
    {
        public string Username { get; set; }
        public string Email { get; set; }
        public int Age { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }

        // Constructor for creating a new user
        public User(string username, string email, int age, string phone, string passwordHash)
        {
            Username = username;
            Email = email;
            Age = age;
            Phone = phone;
            PasswordHash = passwordHash;
        }
    }

    // This class handles all signup, login and post-login menu actions
    public class Bank
    {
        private List<User> users = new List<User>();

        public Bank()
        {
            // Pre-added test user for login (used to test login works)
            users.Add(new User("Joe.Doe", "joe@example.com", 30, "0400000000", HashPassword("Password123")));
        }

        // This method encrypts the user's password using SHA256
        private static string HashPassword(string password)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(password));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                {
                    builder.Append(b.ToString("x2")); // Convert each byte to string
                }
                return builder.ToString();
            }
        }

        // This method is used during login to hide password characters
        private string ReadPassword()
        {
            StringBuilder password = new StringBuilder();
            ConsoleKeyInfo key;

            while (true)
            {
                key = Console.ReadKey(true); // Don't show key on screen

                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine(); // Go to next line
                    break;
                }
                else if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password.Remove(password.Length - 1, 1);
                    Console.Write("\b \b"); // Remove last character from screen
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*"); // Show * as feedback
                }
            }

            return password.ToString();
        }

        /*
         * ======================
         * Task 2 - Signup Module
         * ======================
         */
        public void Signup()
        {
            Console.WriteLine("\n--- Signup ---");

            // Ask for username
            string username;
            while (true)
            {
                Console.Write("Enter username: ");
                username = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(username)) break;
                Console.WriteLine("Username cannot be empty.");
            }

            // Ask for email and make sure it contains @
            string email;
            while (true)
            {
                Console.Write("Enter email: ");
                email = Console.ReadLine();

                // This was added later after testing showed people forgot to type @
                if (!string.IsNullOrWhiteSpace(email) && email.Contains("@")) break;

                Console.WriteLine("Invalid email. It must include '@'.");
            }

            // Ask for age and check it's a number
            int age;
            while (true)
            {
                Console.Write("Enter age: ");
                string ageInput = Console.ReadLine();
                if (int.TryParse(ageInput, out age)) break;
                Console.WriteLine("Age must be a number.");
            }

            // Ask for phone number (must be 10 digits)
            string phone;
            while (true)
            {
                Console.Write("Enter 10-digit phone number: ");
                phone = Console.ReadLine();
                if (Regex.IsMatch(phone, @"^\d{10}$")) break;
                Console.WriteLine("Phone number must be exactly 10 digits.");
            }

            // Ask for password and confirmation (password is visible)
            string password, confirmPassword;
            while (true)
            {
                Console.Write("Enter password: ");
                password = Console.ReadLine();

                Console.Write("Confirm password: ");
                confirmPassword = Console.ReadLine();

                if (!string.IsNullOrWhiteSpace(password) && password == confirmPassword) break;

                Console.WriteLine("Passwords do not match. Please try again.");
            }

            // Save new user with encrypted password
            string hashedPassword = HashPassword(password);
            users.Add(new User(username, email, age, phone, hashedPassword));

            Console.WriteLine("Signup successful. You can now log in.");
        }

        /*
         * ====================
         * Task 1 - Login Module
         * ====================
         */
        public void Login()
        {
            Console.WriteLine("\n--- Login ---");
            int attempts = 3;

            while (attempts > 0)
            {
                Console.Write("Username: ");
                string username = Console.ReadLine();

                Console.Write("Password: ");
                string password = ReadPassword(); // password is hidden

                string hashedInput = HashPassword(password);

                foreach (User user in users)
                {
                    if (user.Username == username && user.PasswordHash == hashedInput)
                    {
                        Console.WriteLine("Login successful. Welcome, " + user.Username + "!");
                        ShowMainMenu(user.Username); // show menu after login
                        return;
                    }
                }

                attempts--;
                Console.WriteLine("Incorrect login. Attempts left: " + attempts);
            }

            Console.WriteLine("Login failed. Too many wrong attempts.");
        }

        /*
         * ================================
         * Extra Feature - Post Login Menu
         * ================================
         * This feature was added to improve the user experience.
         * After login, users can see common banking options.
         * The actual features will be built in Assessment 3.
         */
        private void ShowMainMenu(string username)
        {
            while (true)
            {
                Console.WriteLine("\nWelcome " + username);
                Console.WriteLine("1: View Balance");
                Console.WriteLine("2: Deposit");
                Console.WriteLine("3: Withdraw");
                Console.WriteLine("4: Transfer");
                Console.WriteLine("5: Quit");
                Console.Write("Choose an option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "4":
                        // These are placeholders and not finished yet
                        Console.WriteLine("This feature is under development. Please refer to Assessment 3.");
                        break;
                    case "5":
                        Console.WriteLine("Returning to main menu...");
                        return;
                    default:
                        Console.WriteLine("Invalid option. Please enter a number from 1 to 5.");
                        break;
                }
            }
        }
    }

    // This is the starting point of the program
    class Program
    {
        static void Main(string[] args)
        {
            Bank bank = new Bank(); // Create a Bank object to manage users

            while (true)
            {
                Console.WriteLine("\n--- Main Menu ---");
                Console.WriteLine("1. Signup");
                Console.WriteLine("2. Login");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        bank.Signup();
                        break;
                    case "2":
                        bank.Login();
                        break;
                    case "3":
                        Console.WriteLine("Exiting the program. Goodbye!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please type 1, 2, or 3.");
                        break;
                }
            }
        }
    }
}
