using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DicModels.Models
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
}
