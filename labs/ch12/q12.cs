using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        IDiscountPolicy[] policies = { new IdentityPolicy(), new HalfPolicy() };
        // Your code starts here.
        // TODO: complete this step.
        // Your code ends here.
    }
}

interface IDiscountPolicy { decimal Apply(decimal amount); }
class IdentityPolicy : IDiscountPolicy { public decimal Apply(decimal amount) { return amount; } }
class HalfPolicy : IDiscountPolicy { public decimal Apply(decimal amount) { return amount / 2m; } }
