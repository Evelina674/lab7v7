using System;
using System.Collections.Generic;
using System.IO;

namespace lab7v7
{
    public class FileProcessor
    {
        private int failCount = 0;

        public List<string> LoadUsernames(string path)
        {
            if (failCount < 3)
            {
                failCount++;
                throw new IOException("Помилка читання файлу (імітація).");
            }

            return new List<string>
            {
                "andriy",
                "benjamin",
                "ivan",
                "maria"
            };
        }
    }
}
