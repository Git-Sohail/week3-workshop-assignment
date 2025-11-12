using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Q2
{
    internal class NullOperation
    {
        public void PerformNullChecks()
        {

            string username = null;

            string result = (username == null) ? "Username is not available" : username;
            Console.WriteLine(result);

            Console.WriteLine(username ?? "Username is not available");

            username ??= "DefaultUser";

            Console.WriteLine($"Updated username: {username}");
        }
    }
}
