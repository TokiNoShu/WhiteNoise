using System.IO;
using System.Linq;
using System;

namespace WhiteNoise.Core
{
    public static class ProjectHelper
    {
        public static string GetProjectDirectory()
        {
            var directory = new DirectoryInfo(AppDomain.CurrentDomain.BaseDirectory);
            while (directory != null && !directory.GetFiles("*.csproj").Any())
            {
                directory = directory.Parent;
            }
            if (directory == null)
                throw new Exception("Не удалось найти корень проекта (файл .csproj).");
            return directory.FullName;
        }
        public static string GetFullImagePath(string relativePath) => Path.Combine(GetProjectDirectory(), relativePath);
    }
}