public class Solution {
    public IList<string> FizzBuzz(int n)
        {
            List <string> result = new List<string>(n);
            for (int i = 1,fizz=0,buzz=0; i <= n; i++)
            {
                fizz++;
                buzz++;
                var answer = "";
                if (fizz == 3)
                {
                    answer += "Fizz";
                    fizz = 0;
                }
                if (buzz == 5)
                {
                    answer += "Buzz";
                    buzz = 0;
                }
                if (answer == "")
                {
                    answer += i.ToString();
                }
                result.Add(answer);
            }
        return result;
        }
}
