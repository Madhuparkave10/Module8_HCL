using Module1;

namespace Module8
{
    public class UnitTest1
    {
        [Fact]
        public void CreditCardPayment_ShouldShowSuccessMessage()
        {
            var originalOutput = Console.Out;
            var output = new StringWriter();

            try
            {
                Console.SetOut(output);

                var payment = new CreditCardProcessor(2500);
                payment.ProcessPayment();

                Assert.Contains(
                    "Credit Card Authorization Successful!",
                    output.ToString()
                );
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }
        [Fact]
        public void PayPalPayment_ShouldShowSuccessMessage()
        {
            var originalOutput = Console.Out;
            var output = new StringWriter();

            try
            {
                Console.SetOut(output);

                var payment = new PayPalProcessor(1500);
                payment.ProcessPayment();

                Assert.Contains(
                    "PayPal Payment Successful!",
                    output.ToString()
                );
            }
            finally
            {
                Console.SetOut(originalOutput);
            }
        }
    }
}