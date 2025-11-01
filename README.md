# NyxNyxNyx.cs
Mobile-API for [nyxnyxnyx](https://www.nyxnyxnyx.com/) a companion app for DotA 2

## Example
```cs
using NyxNyxNyxApi;

namespace Application
{
    internal class Program
    {
        static async Task Main()
        {
            var api = new NyxNyxNyx();
            await api.Login();
            string accountInfo = await api.GetAccountInfo();
            Console.WriteLine(accountInfo);
        }
    }
}
```
