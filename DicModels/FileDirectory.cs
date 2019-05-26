using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DicModels
{
    public class FileDirectory
    {
        /// <summary>
        /// CreateDirectory
        /// </summary>
        /// <param name="path">Folder Patch</param>
        public static void CreateDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        /// <summary>
        /// Move file from source folder to dest folder
        /// </summary>
        /// <param name="sourceDirName"></param>
        /// <param name="fileName"></param>
        /// <param name="destDirName"></param>
        public static void MoveFile(string sourceDirName, string fileName, string destDirName)
        {
            FileDirectory.CreateDirectory(destDirName);

            File.Copy(Path.Combine(sourceDirName, fileName), Path.Combine(destDirName, fileName), false);

            File.Delete(Path.Combine(sourceDirName, fileName));
        }

    }

    /// <summary>
    /// Server Patch directory
    /// </summary>
    public class PathDirectory
    {
        /// <summary>Root app file folder</summary>
        private const string rootDirectory = @"~/App_Files";

        /// <summary>Temp import</summary>
        public const string TEMP_IMPORT = rootDirectory + @"/TempImport/";
        /// <summary>Temp export</summary>
        public const string TEMP_EXPORT = rootDirectory + @"/TempExport/";

        /// <summary>Import folder</summary>
        public const string IMPORT = rootDirectory + @"/Import/";
        /// <summary>Export folder</summary>
        public const string EXPORT = rootDirectory + @"/Export/";

        public static string GetServerPath(string folder)
        {
            return HttpContext.Current.Server.MapPath(folder);
        }
    }
}
