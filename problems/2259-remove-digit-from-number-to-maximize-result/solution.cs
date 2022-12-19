 public class Solution
    {
        public string RemoveDigit(string number, char digit)
        {
            byte digitN = byte.Parse(digit.ToString());
            byte li = 0;
            for (byte i = 0; i < number.Length; i++)
            {
                if (number[i] == digit)
                {
                    li = i;
                    if (i==number.Length-1 || byte.Parse(number[i + 1].ToString()) > digitN)
                    {
                        break;
                    }
                }
            }
            return number.Remove(li, 1);
        }
    }
