using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace TorrentManager.Infra.QBitTorrent.Utils
{
    public static class DirectoryUtil
    {
        public static void CopyAll(DirectoryInfo source, DirectoryInfo target)
        {
            // Create the target directory if it doesn't exist. Directory.CreateDirectory does nothing if it already exists.
            Directory.CreateDirectory(target.FullName);

            // Copy each file into the new directory. Overwrite existing files.
            foreach (FileInfo file in source.GetFiles())
            {
                file.CopyTo(Path.Combine(target.FullName, file.Name), true);
            }

            // Copy each subdirectory using recursion.
            foreach (DirectoryInfo subDirectory in source.GetDirectories())
            {
                DirectoryInfo nextTargetSubDir = target.CreateSubdirectory(subDirectory.Name);
                CopyAll(subDirectory, nextTargetSubDir);
            }
        }
    }
}
