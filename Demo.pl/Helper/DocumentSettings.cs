using Microsoft.AspNetCore.Http;
using System;
using System.IO;

namespace Demo.pl.Helper
{
    public class DocumentSettings
    {
        public static string UploadFile(IFormFile file, string FloderName)
        {
            // 1. GeT Location Folder Path

            //string FolderPath = "D:\\Back End ( . net) Route Academy\\07 MVC\\Session (6)\\Demo 6 ( MVC )\\Demo.pl\\wwwroot\\Files\\" + FloderName;

            //string FolderPath = Directory.GetCurrentDirectory() + "wwwroot\\Files\\" + FloderName;

            string FolderPath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", FloderName);


            //  2.  Get File Name Make It Unique

            string FileName = $"{Guid.NewGuid()}{file.FileName}";


           //  3. Get File Path --> FolderPath + FileName

            string FilePath = Path.Combine(FolderPath, FileName);

            // 4. Save File as Stream  :  Data Per Time

            using var fileStream = new FileStream(FilePath, FileMode.Create);

            file.CopyTo(fileStream);

            return FileName;
        }

        public static void DeleteFile(string FileName, string FolderName)
        {
            string filePath = Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot\Files", FolderName,FileName);

            if(File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }

    }   
}
