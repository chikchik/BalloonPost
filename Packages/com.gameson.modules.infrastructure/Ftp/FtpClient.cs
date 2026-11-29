using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Gameson.Ftp
{
    public class FtpClient
    {
        public class FtpFileInfo
        {
            public Boolean IsDirectory { get; set; }
            public Char[] Permissions { get; set; }
            public Int32 NrOfInodes { get; set; }
            public String User { get; set; }
            public String Group { get; set; }
            public Int64 FileSize { get; set; }
            public DateTime LastModifiedDate { get; set; }
            public String FileName { get; set; }
        }

        public Action<int, int> UploadFilesProgress;

        private static Regex ftpListingRegex = new Regex(
            @"^([d-])((?:[rwxt-]{3}){3})\s+(\d{1,})\s+(\w+)?\s+(\w+)?\s+(\d{1,})\s+(\w+)\s+(\d{1,2})\s+(\d{4})?(\d{1,2}:\d{2})?\s+(.+?)\s?$",
            RegexOptions.Compiled | RegexOptions.Multiline | RegexOptions.IgnoreCase |
            RegexOptions.IgnorePatternWhitespace);

        private static readonly string timeFormat = "MMM dd yyyy HH:mm";

        public readonly string User;
        public readonly string Password;
        public readonly string Host;

        public FtpClient(string user, string password, string host)
        {
            User = user;
            Password = password;
            Host = host;
        }

        public void MakeDirectoryRecursive(string directory)
        {
            string[] subDirs = directory.Split(new[] {'/', '\\'}, StringSplitOptions.RemoveEmptyEntries);
            string dir = string.Empty;
            foreach (var subDir in subDirs)
            {
                dir += subDir;
                try
                {
                    FtpWebRequest request = (FtpWebRequest) WebRequest.Create(new Uri(Host + dir));
                    request.Method = WebRequestMethods.Ftp.MakeDirectory;
                    request.Credentials = new NetworkCredential(User, Password);
                    request.UsePassive = true;
                    request.UseBinary = true;
                    request.KeepAlive = false;
                    using (FtpWebResponse response = (FtpWebResponse) request.GetResponse())
                    {
                        using (response.GetResponseStream())
                        {
                        }
                    }

                    Debug.Log("Created ftp directory " + dir);
                }
                catch (WebException ex)
                {
                    ex.Response.Close();
                }

                dir += "/";
            }
        }

        public List<FtpFileInfo> GetDirectoryFiles(string directory)
        {
            var request = (FtpWebRequest) WebRequest.Create(new Uri(Host + directory));
            request.Credentials = new NetworkCredential(User, Password);
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;

            using (FtpWebResponse response = (FtpWebResponse) request.GetResponse())
            {
                Stream responseStream = response.GetResponseStream();
                using (StreamReader reader = new StreamReader(responseStream))
                {
                    return GetFilesListFromFtpListingUnix(reader.ReadToEnd());
                }
            }
        }

        public void UploadDirectoryFiles(string localDir, string targetDir, string[] excludeExtensions = null)
        {
            MakeDirectoryRecursive(targetDir);
            var ftpFiles = GetDirectoryFiles(targetDir);
            var ftpFilesDic = ftpFiles.ToDictionary(f => Path.GetFileName(f.FileName), f => f);

            string[] files = Directory.GetFiles(localDir).Where(f => !HasFileAnyExtensions(f, excludeExtensions))
                .ToArray();

            // get only the filenames and concat to remote path
            for (int i = 0; i < files.Length; i++)
            {
                string file = files[i];
                var localFilePath = Path.GetFullPath(file);
                var targetFilePath = targetDir + "/" + Path.GetFileName(file);

                UploadFilesProgress?.Invoke(i, files.Length);

                var localFileInfo = new FileInfo(file);
                FtpFileInfo ftpFileInfo;
                if (!ftpFilesDic.TryGetValue(Path.GetFileName(localFilePath), out ftpFileInfo) ||
                    localFileInfo.LastWriteTime.ToUniversalTime() > ftpFileInfo.LastModifiedDate.ToUniversalTime() ||
                    localFileInfo.Length != ftpFileInfo.FileSize)
                {
                    UploadFile(localFilePath, targetFilePath);
                }
            }

            UploadFilesProgress = null;
        }

        public void UploadFile(string localFilePath, string targetFilePath)
        {
            using (WebClient client = new WebClient())
            {
                client.Credentials = new NetworkCredential(User, Password);
                client.Proxy = null;

                var fixedpath = targetFilePath.Replace(@"\", "/");
                client.UploadFile(new Uri(Host + fixedpath), WebRequestMethods.Ftp.UploadFile, localFilePath);
                Debug.Log($"Uploaded file '{localFilePath}' to ftp '{targetFilePath}'");
            }
        }

        private List<FtpFileInfo> GetFilesListFromFtpListingUnix(string filesListing)
        {
            List<FtpFileInfo> files = new List<FtpFileInfo>();
            MatchCollection matches = ftpListingRegex.Matches(filesListing);
            if (matches.Count == 0 && filesListing.Trim('\r', '\n', '\t', ' ').Length != 0)
                return null; // parse error. Could throw some kind of exception here too.

            foreach (Match match in matches)
            {
                FtpFileInfo fileInfo = new FtpFileInfo();
                char dirchar = match.Groups[1].Value.ToLowerInvariant()[0];
                fileInfo.IsDirectory = dirchar == 'd';
                fileInfo.Permissions = match.Groups[2].Value.ToCharArray();

                // No clue what "inodes" actually means...
                int inodes;
                fileInfo.NrOfInodes = int.TryParse(match.Groups[3].Value, out inodes) ? inodes : 1;
                fileInfo.User = match.Groups[4].Success ? match.Groups[4].Value : null;
                fileInfo.Group = match.Groups[5].Success ? match.Groups[5].Value : null;

                Int64 fileSize;
                Int64.TryParse(match.Groups[6].Value, out fileSize);
                fileInfo.FileSize = fileSize;

                string month = match.Groups[7].Value;
                string day = match.Groups[8].Value.PadLeft(2, '0');
                string year = match.Groups[9].Success
                    ? match.Groups[9].Value
                    : DateTime.Now.Year.ToString(CultureInfo.InvariantCulture);
                string time = match.Groups[10].Success ? match.Groups[10].Value.PadLeft(5, '0') : "00:00";
                string timeString = month + " " + day + " " + year + " " + time;

                DateTime lastModifiedDate;
                if (!DateTime.TryParseExact(timeString, timeFormat, CultureInfo.InvariantCulture, DateTimeStyles.None,
                    out lastModifiedDate))
                    lastModifiedDate = DateTime.MinValue;

                fileInfo.LastModifiedDate = lastModifiedDate;
                fileInfo.FileName = match.Groups[11].Value;
                files.Add(fileInfo);
            }

            return files;
        }

        private static bool HasFileAnyExtensions(string fileName, string[] extensions)
        {
            if (extensions == null)
                return false;

            foreach (string ext in extensions)
                if (fileName.EndsWith("." + ext, StringComparison.InvariantCultureIgnoreCase))
                    return true;

            return false;
        }

        /*public void UploadDirectory()
        {
            // rename the old folder version (if exist)
            RenameDir(BaseDirectory);
            // create a parent folder on server
            CreateDir(BaseDirectory);
            // upload the files in the most external directory of the path
            UploadAllFolderFiles(DirPathToUpload, BaseDirectory);
            // loop trough all files in subdirectories

            foreach (string dirPath in Directory.GetDirectories(DirPathToUpload, "*",
            SearchOption.AllDirectories))
            {
                // create the folder
                CreateDir(dirPath.Substring(dirPath.IndexOf(BaseDirectory), dirPath.Length - dirPath.IndexOf(BaseDirectory)));

                Console.WriteLine(dirPath.Substring(dirPath.IndexOf(BaseDirectory), dirPath.Length - dirPath.IndexOf(BaseDirectory)));
                UploadAllFolderFiles(dirPath, dirPath.Substring(dirPath.IndexOf(BaseDirectory), dirPath.Length - dirPath.IndexOf(BaseDirectory)));
            }
        }*/
    }
}