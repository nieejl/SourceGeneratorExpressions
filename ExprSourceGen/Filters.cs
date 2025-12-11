using System.Linq.Expressions;
using ExprSourceGen.Generator;

namespace ExprSourceGen
{
    public partial class Filters
    {
        [ExprSourceGen.Generator.GenerateCompiled]
        public static Expression<Func<MyClass, bool>> IsPositive => x => x.X > 0;
        [ExprSourceGen.Generator.GenerateCompiled]
        public static Expression<Func<MyClass, bool>> IsNegative => x => x.X < 0;
        [ExprSourceGen.Generator.GenerateCompiled]
        public static Expression<Func<MyClass, bool>> IsPositiveOrNegative => IsPositive.OrElse(IsNegative);
        [ExprSourceGen.Generator.GenerateCompiled]
        public static Expression<Func<MyClass, bool>> IsPositiveAndNegative => IsPositive.AndAlso(IsNegative);

        [ExprSourceGen.Generator.GenerateCompiled]
        public static Expression<Func<MyClass, bool>> IsNotPositiveAndNegative => IsPositive.Not().AndAlso(IsNegative);
    }
}
