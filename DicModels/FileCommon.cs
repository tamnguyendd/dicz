using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;

namespace DicModels
{
    public class FileCommon
    {
        #region[Upload file]

        /// <summary>
        /// Save file to folder
        /// </summary>
        /// <param name="file">HttpPostedFileBase file data</param>
        /// <param name="destDirName">save to folder</param>
        /// <param name="fileName">file name</param>
        /// <returns>destination directory name</returns>
        public static void UploadFileToServer(HttpPostedFileBase file, string destDirName, string fileName)
        {
            if (file != null && file.ContentLength > 0)
            {
                //create folder if folder is not exist.
                FileDirectory.CreateDirectory(destDirName);

                byte[] imageSize = new byte[file.ContentLength];
                file.InputStream.Read(imageSize, 0, (int)file.ContentLength);

                file.SaveAs(Path.Combine(destDirName, fileName));
            }
        }

        #endregion
    }
}
