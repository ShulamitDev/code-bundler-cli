using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.CommandLine;
using System.IO;

namespace sol
{
    public static class BundleCommand
    {
        // רשימת סיומות נתמכות - כאן את יכולה להוסיף עוד שפות אם תרצי
        private static readonly Dictionary<string, string[]> LanguageExtensions = new Dictionary<string, string[]>
    {
        { "csharp", new[] { ".cs" } },
        { "java", new[] { ".java" } },
        { "python", new[] { ".py" } },
        { "javascript", new[] { ".js" } },
        { "cpp", new[] { ".cpp", ".h" } },
        { "html", new[] { ".html", ".htm" } },
        { "css", new[] { ".css" } }
    };

        // רשימת תיקיות שאנחנו תמיד רוצים להתעלם מהן 
        private static readonly string[] ExcludedDirectories = { "bin", "obj", ".git", ".vs" };
        public static Command GetCommand()
        {
            // 2. הגדרת פקודת ה-bundle
            var bundleC = new Command("bundle", "Bundle code files to a single file");
            // 3. הגדרת אופציית ה-output
            var bundleOption = new Option<FileInfo>("--output", "File path and name");
            // 4. הגדרת אופציית ה-language
            var languageOption = new Option<string>("--language", "List of programming languages or 'all'") { IsRequired = true };

            // אופציית note - בוליאנית (האם להוסיף הערה עם מקור הקוד)
            var noteOption = new Option<bool>("--note", "Include source file path as a comment");

            // אופציית sort - מחרוזת עם ערך ברירת מחדל
            var sortOption = new Option<string>("--sort", () => "name", "Sort files by 'name' (default) or 'type'");

            // אופציית remove-empty-lines - בוליאנית
            var removeEmptyLinesOption = new Option<bool>("--remove-empty-lines", "Remove empty lines from source code");

            // אופציית author - מחרוזת (שם היוצר)
            var authorOption = new Option<string>("--author", "Name of the file creator to display in the header");


            bundleC.SetHandler((output, languages, note, sort, removeLines, author) =>
            {
                try
                {
                    // 1. עיבוד השפות: מפרקים את המחרוזת לפי פסיקים או רווחים
                    var selectedLanguages = languages.Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                                                     .Select(l => l.ToLower())
                                                     .ToList();

                    // 2. קבלת התיקייה הנוכחית וחיפוש כל הקבצים בה
                    string currentDir = Directory.GetCurrentDirectory();
                    // הפקודה הזו מחזירה את כל הקבצים בתיקייה הנוכחית ובתיקיות המשנה שלה
                    string[] allFiles = Directory.GetFiles(currentDir, "*.*", SearchOption.AllDirectories);

                    // 3. סינון ראשוני: הסרת קבצים שנמצאים בתיקיות אסורות (כמו bin, obj)
                    var validFiles = allFiles.Where(file =>
                    {
                        // עוברים על כל שם ברשימת התיקיות האסורות
                        foreach (var excluded in ExcludedDirectories)
                        {
                            // בדיקה האם הנתיב של הקובץ מכיל את התיקייה האסורה
                            if (file.Contains(Path.DirectorySeparatorChar + excluded + Path.DirectorySeparatorChar))
                            {
                                return false; // הקובץ נפסל
                            }
                        }
                        return true; // הקובץ תקין בינתיים
                    });

                    // 4. סינון סופי- השארת רק קבצים שמתאימים לשפות שנבחרו
                    var filesToBundle = validFiles.Where(file =>
                    {
                        // א. אם המשתמש ביקש 'all' - אנחנו לוקחים הכל!
                        if (selectedLanguages.Contains("all"))
                        {
                            return true;
                        }

                        // ב. בודקים מה הסיומת של הקובץ הנוכחי
                        string extension = Path.GetExtension(file).ToLower();

                        // ג. בודקים האם הסיומת הזו שייכת לאחת השפות שהמשתמש בחר
                        foreach (var lang in selectedLanguages)
                        {
                            if (LanguageExtensions.ContainsKey(lang))
                            {
                                // אם השפה קיימת במילון והאם הסיומת של הקובץ נמצאת ברשימה שלה
                                if (LanguageExtensions[lang].Contains(extension))
                                {
                                    return true; // יש התאמה
                                }
                            }
                        }

                        return false; // לא נמצאה התאמה, הקובץ בחוץ
                    }).ToList();

                    // 5. מיון הקבצים (Sort)
                    if (sort == "type")
                    {
                        // אם נבחר לפי סוג: קודם ממיינים לפי הסיומת, ואז בתוך הסוג לפי השם
                        filesToBundle = filesToBundle.OrderBy(file => Path.GetExtension(file))
                                                     .ThenBy(file => file)
                                                     .ToList();
                    }
                    else
                    {
                        // ברירת מחדל: מיון רגיל לפי שם הקובץ
                        filesToBundle = filesToBundle.OrderBy(file => file).ToList();
                    }

                    // 6. יצירת קובץ הפלט וכתיבת התוכן
                    // השימוש ב-using מבטיח שהקובץ ייסגר בסוף בצורה מסודרת
                    using (var writer = new StreamWriter(output.FullName))
                    {
                        // א. כתיבת שם היוצר בראש הקובץ- אם המשתמש ביקש
                        if (!string.IsNullOrWhiteSpace(author))
                        {
                            writer.WriteLine($"// Author: {author}");
                        }

                        // ב. מעבר על כל הקבצים ברשימה שלנו
                        foreach (var file in filesToBundle)
                        {
                            // כתיבת הערה עם נתיב הקובץ אם המשתמש ביקש --note
                            if (note)
                            {
                                // הופכים את הנתיב ליחסי וקצר
                                string relativePath = Path.GetRelativePath(Directory.GetCurrentDirectory(), file);
                                writer.WriteLine($"\n// Source: {relativePath}");
                            }

                            // קריאת כל השורות מהקובץ הנוכחי
                            var sourceLines = File.ReadAllLines(file);

                            foreach (var line in sourceLines)
                            {
                                // בדיקה- אם למחוק שורות ריקות
                                if (removeLines && string.IsNullOrWhiteSpace(line))
                                {
                                    continue; // מדלגים על השורה הזו
                                }

                                writer.WriteLine(line);
                            }
                        }
                    }
                    // 7. הודעה על הצלחה
                    Console.WriteLine($"Success! Bundle created at: {output.FullName}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
               
            }, bundleOption, languageOption, noteOption, sortOption, removeEmptyLinesOption, authorOption);

            // חיבור כל האופציות לפקודה
            bundleC.AddOption(bundleOption);
            bundleC.AddOption(languageOption);
            bundleC.AddOption(noteOption);
            bundleC.AddOption(sortOption);
            bundleC.AddOption(removeEmptyLinesOption);
            bundleC.AddOption(authorOption);
            // הגדרת קיצורי דרך לאופציות
            bundleOption.AddAlias("-o");
            languageOption.AddAlias("-l");
            noteOption.AddAlias("-n");
            sortOption.AddAlias("-s");
            removeEmptyLinesOption.AddAlias("-r");
            authorOption.AddAlias("-a");

            return bundleC;
        }
    }
}
