using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;

public class AsyncClass
{
    public async Task AsyncMethod()
    {
        for (int i = 0; i < 10; i++)
        {
            System.Console.WriteLine(Convert.ToString(i));
            await Task.Delay(1000);
        }
    }
}