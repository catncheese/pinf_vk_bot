using System;
using System.Collections.Generic;
using System.Text;

namespace VK_Bot_Example
{
    public class SumCommand : CommandBase
    {
        public override string Name
        {
            get
            {
                return "!сумма";
            }
        }

        public override string Description
        {
            get
            {
                return "Сумма двух чисел";
            }
        }

        public override string Execute(string[] args)
        {
            if (args.Length != 2)
                return FormatError("нужно два числа: !сумма 5 3");

            if (!int.TryParse(args[0], out int a) ||
                !int.TryParse(args[1], out int b))
                return FormatError("аргументы должны быть целыми числами");

            return $"{a} + {b} = {a + b}";
        }
    }
}
