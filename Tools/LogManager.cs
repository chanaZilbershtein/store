
namespace Tools;

public static class LogManager
{
    private static string basicPath = "Log";

    //מחזירה ניתוב של תיקית החודש הנוכיח ואם אין יוצרת כזו
    private static string getFolderPath()
    {
        string folderPath = $@"{basicPath}\{DateTime.Now.Month}_{DateTime.Now.Year}";
        if (!Directory.Exists(folderPath))
            Directory.CreateDirectory(folderPath);
        return folderPath;
    }
  
    //פונקציה המחזירה ניתוב של הקובץ היומי ואם לא קייים יוצרת אותו
    private static string getFilePath()
    {
        string filePath = $@"{getFolderPath()}\{DateTime.Now.Day}";
        if (!File.Exists(filePath))
            File.Create(filePath).Close();
        return filePath;
    }
   
    //פונקציה הכותבת לקובץ של התאריך הנוכחי את המסר שנשלח
    public static void writeToLog(string project, string func, string message)
    {
        using (StreamWriter sw = new StreamWriter(LogManager.getFilePath(), true))
        {
            sw.WriteLine($"{DateTime.Now}\t{project}.{func}:\t{message}");
        }
    }
   
    //פונקציה המוחקת את כל התיקיות (והקבצים) מחודשיים אחורה
    public static void deleteFolderLog()
    {
        //מביא שתי חודשים אחורה
        DateTime frontMonth = DateTime.Now.AddMonths(-2);

        //החזרת התיקיות של כל חודשים
        string[] subFolders = Directory.GetDirectories(basicPath);

        foreach (var f in subFolders)
        {
            //מחזיר את התאריך של התיקיה המבוקשת
            DateTime nameFolder = Directory.GetCreationTime(f);

            if (nameFolder > frontMonth)
            {
                //למחוק
                Directory.Delete(f, true);
            }
        }
    }

}
