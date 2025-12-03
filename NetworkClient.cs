using System;
using System.Collections.Generic;
using System.Net.Http;

namespace lab7v7
{
    public class NetworkClient
    {
        private int failCount = 0;

        public List<string> GetUsersFromApi(string url)
        {
            if (failCount < 2)
            {
                failCount++;
                throw new HttpRequestException("Помилка мережевого запиту (імітація).");
            }

            return new List<string>
            {
                "oleg",
                "drahven",
                "sergey",
                "victoria"
            };
        }
    }
}
