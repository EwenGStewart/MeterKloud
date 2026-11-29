using System.Text;

namespace TestMeterLib
{
    public class RedirectOutput(ITestOutputHelper output) : TextWriter
    {
        private readonly ITestOutputHelper _output = output;

        public override Encoding Encoding { get; } = Encoding.UTF8;

        public override void WriteLine(string? value)
        {
            try
            {
                _output.WriteLine(value ?? string.Empty);
            }
            catch (InvalidOperationException exception) when (exception.Message == "There is no currently active test.")
            {
                // Another parallel test can leave its Console.Out writer installed after it finishes.
            }
        }
    }

}
