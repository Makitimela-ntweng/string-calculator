using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test2_StringCalculator
{
    public class StringCalculator
    {
        public int Add(string numbers) 
        {
            if (string.IsNullOrEmpty(numbers))
                return 0;

            string delimeter = ",";
            string numberSection = numbers;

            if (numbers.StartsWith("//"))
            {
                var numPParts = numbers.Split('\n');
                delimeter = numPParts[0].Substring(2);
                numberSection = numPParts[1];
            }

            var delimiters = new List<string> { delimeter, "\n", "," };

            var values = numberSection.Split(delimiters.ToArray(), StringSplitOptions.None);

            var resultNumbers = new List<int>();
            var negativeNumbers = new List<int>();

            foreach (var value in values) 
            {
                if (string.IsNullOrWhiteSpace(value))
                    continue;

                var num = int.Parse(value);

                if (num < 0)
                    negativeNumbers.Add(num);

                resultNumbers.Add(num);

            }

            if (negativeNumbers.Any())
                throw new Exception($"negatives not allowed: {string.Join(",", negativeNumbers)}");

            return resultNumbers.Sum();
        }
    }
}
