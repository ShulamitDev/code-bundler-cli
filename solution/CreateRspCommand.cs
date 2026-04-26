using System;
using System.Text;
using System.Threading.Tasks;

using System.CommandLine;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace sol
{
    public static class CreateRspCommand
    {
        public static Command GetCommand()
        {
            // הגדרת פקודת ה-create-rsp
            var createRspC = new Command("create-rsp", "Create a response file for the bundle command");

            createRspC.SetHandler(() =>
            {
                // רשימה שתשמור את כל חלקי הפקודה שאנחנו בונים
                var commandParts = new List<string>();
                // חלק 1: מוסיפים את מילת המפתח הראשונה
                commandParts.Add("bundle");

                // חלק 1: מבקשים את רשימת השפות
                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine("Which programming languages would you like to include in the bundle?");
                Console.WriteLine("You can enter a list separated by commas or spaces.");
                Console.WriteLine("Examples: csharp, java, python, javascript, cpp");
                Console.WriteLine("Or type 'all' to include all files in the directory.");
                Console.Write("Enter your selection: ");
                // קליטת הקלט מהמשתמש
                string lang = Console.ReadLine();

                // בדיקה שהמשתמש באמת הכניס משהו (כי זה שדה חובה)
                while (string.IsNullOrWhiteSpace(lang))
                {
                    Console.WriteLine("Error: At least one language is required (or 'all'). Please try again:");
                    lang = Console.ReadLine();
                }

                // הוספת האופציה לרשימת הפקודה
                commandParts.Add("--language " + lang);

                // הדפסה לבדיקה (רק כדי שנראה שזה עובד בינתיים)
                Console.WriteLine("Added to list: " + commandParts[1]);


                // --- Part 2: Output file path ---
                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine("Where would you like to save the bundle file?");
                Console.WriteLine("Enter a file name or a full path (e.g., 'bundle.txt' or 'C:/project/out.txt'):");
                Console.Write("Enter output path: ");

                string output = Console.ReadLine();
                bool isValidPath = false;

                // לולאה שתרוץ כל עוד הנתיב לא תקין
                while (!isValidPath)
                {
                    // בדיקה 1: האם המשתמש הכניס משהו בכלל?
                    if (string.IsNullOrWhiteSpace(output))
                    {
                        Console.WriteLine("Error: Output path is required! Please enter a valid path:");
                        output = Console.ReadLine();
                        continue; // חוזר לתחילת הלולאה
                    }

                    try
                    {
                        // בדיקה 2: האם התיקייה קיימת?
                        // הפקודה Path.GetDirectoryName מחלצת את התיקייה מתוך הנתיב המלא
                        string dir = Path.GetDirectoryName(output);

                        // אם יש נתיב לתיקייה (כלומר זה לא סתם שם קובץ), והתיקייה לא קיימת:
                        if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                        {
                            Console.WriteLine("Error: The directory does not exist. Please enter a valid path:");
                            output = Console.ReadLine();
                            continue;
                        }

                        // אם עברנו את כל הבדיקות - הנתיב תקין!
                        isValidPath = true;
                    }
                    catch (Exception)
                    {
                        // בדיקה 3: תווים אסורים
                        // אם המשתמש הכניס תווים לא חוקיים, הפונקציה Path תזרוק שגיאה ונגיע לכאן
                        Console.WriteLine("Error: The path contains invalid characters. Please try again:");
                        output = Console.ReadLine();
                    }
                }

                // הוספה לרשימה (עם מרכאות ליתר ביטחון)
                commandParts.Add($"--output \"{output}\"");
                Console.WriteLine("Added to list: " + commandParts.Last());




                // --- Part 3: Note (Source code origin) ---
                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine("Do you want to include the source code origin as a comment in the bundle file?");
                Console.Write("Include note? (y/n): ");

                string noteInput = Console.ReadLine();

                // בדיקה אם המשתמש הקליד 'y' או 'Y'
                if (noteInput != null && noteInput.Trim().ToLower() == "y")
                {
                    commandParts.Add("--note");
                    Console.WriteLine("Option included: Source code origin will be added.");
                }
                else
                {
                    Console.WriteLine("Option skipped.");
                }




                // --- Part 4: Sort files (Optional) ---
                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine("How do you want to sort the files? (name/type)");
                Console.WriteLine("Default is by name (alphabetical).");
                Console.Write("Sort by: ");

                string sortInput = Console.ReadLine();

                // אנחנו מנקים רווחים והופכים לאותיות קטנות כדי למנוע טעויות
                if (sortInput != null && sortInput.Trim().ToLower() == "type")
                {
                    commandParts.Add("--sort type");
                    Console.WriteLine("Option included: Files will be sorted by file type.");
                }
                else if (sortInput != "name" && sortInput != "type") 
                {
                    Console.WriteLine("Invalid input. Using default sorting (by name).");
                }
                else
                {
                    // אם המשתמש כתב 'name' או השאיר ריק - לא צריך להוסיף כלום, זו ברירת המחדל
                    Console.WriteLine("Using default: Files will be sorted by name.");
                }




                // --- Part 5: Remove Empty Lines (Optional) ---
                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine("Do you want to remove empty lines from the source code? (y/n)");
                Console.Write("Remove empty lines? ");

                string removeEmptyLines = Console.ReadLine();

                // בדיקה אם המשתמש בחר 'y'
                if (removeEmptyLines != null && removeEmptyLines.Trim().ToLower() == "y")
                {
                    commandParts.Add("--remove-empty-lines");
                    Console.WriteLine("Option included: Empty lines will be removed.");
                }
                else
                {
                    Console.WriteLine("Option skipped.");
                }




                // --- Part 6: Author (Optional) ---
                Console.WriteLine("---------------------------------------------------------");
                Console.WriteLine("Enter the author's name (optional):");
                Console.Write("Author: ");

                string author = Console.ReadLine();

                // בדיקה שהמשתמש באמת כתב משהו ולא השאיר ריק
                if (!string.IsNullOrWhiteSpace(author))
                {
                    // הוספת מרכאות סביב השם למקרה שיש רווחים
                    commandParts.Add($"--author \"{author.Trim().Trim('"')}\"");
                    Console.WriteLine("Option included: Author name will be added.");
                }
                else
                {
                    Console.WriteLine("Option skipped.");
                }



                // --- סיום: יצירת הקובץ ---

                // 1. חיבור כל החלקים למחרוזת אחת ארוכה עם רווחים ביניהם
                string fullCommand = string.Join(" ", commandParts);

                try
                {
                    // 2. קביעת שם הקובץ שייווצר
                    string rspFileName = "response.rsp";

                    // 3. כתיבת הפקודה לתוך הקובץ
                    File.WriteAllText(rspFileName, fullCommand);

                    // 4. הודעת הצלחה למשתמש
                    Console.WriteLine($"Response file created successfully: {rspFileName}");

                    Console.WriteLine("\n-------------------------------------------");
                    Console.WriteLine($"Success! Response file created: {rspFileName}");
                    Console.WriteLine($"To run the bundle command, type: sol @{rspFileName}");
                    Console.WriteLine("-------------------------------------------");
                }
                catch (Exception ex)
                {
                    // טיפול בשגיאות (למשל אם אין הרשאת כתיבה לתיקייה)
                    Console.WriteLine($"Error creating response file: {ex.Message}");
                }

            });
            return createRspC;
        }
    }
}
