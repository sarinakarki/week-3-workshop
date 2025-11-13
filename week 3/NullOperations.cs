using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week_3
{
    using System;

    public class NullOperations
    {
        public void PerformNullChecks()
        {
            // Declare and assign null to username
            string username = null;

            // Using Ternary Operator (? :)
            Console.WriteLine(username == null ? "Username is not available" : username);

            // Using Null-Coalescing Operator (??)
            Console.WriteLine(username ?? "Username is not available");

            // Using Null-Coalescing Assignment Operator (??=)
            username ??= "DefaultUser";
            Console.WriteLine("Updated Username: " + username);
        }
    }

}
