using Xunit;
using Xunit.Abstractions;
using Xunit.Sdk;

namespace AutomationFramework.Utils
{
    [XunitTestCaseDiscoverer("AutomationFramework.Utils.RetryFactDiscoverer", "AutomationFramework")]
    public class RetryFactAttribute : FactAttribute
    {
        public int MaxRetries { get; }

        public RetryFactAttribute(int maxRetries = 3)
        {
            MaxRetries = maxRetries;
        }
    }

    public class RetryFactDiscoverer : IXunitTestCaseDiscoverer
    {
        private readonly IMessageSink diagnosticMessageSink;

        public RetryFactDiscoverer(IMessageSink diagnosticMessageSink)
        {
            this.diagnosticMessageSink = diagnosticMessageSink;
        }

        [Obsolete]
        public IEnumerable<IXunitTestCase> Discover(ITestFrameworkDiscoveryOptions discoveryOptions, ITestMethod testMethod,
                                                    IAttributeInfo factAttribute)
        {
            var maxRetries = factAttribute.GetNamedArgument<int>("MaxRetries");
            yield return new RetryTestCase(diagnosticMessageSink, (Xunit.TestMethodDisplay)discoveryOptions.MethodDisplayOrDefault(), testMethod, maxRetries);
        }
    }

    public class RetryTestCase : XunitTestCase
    {
        private int maxRetries;

        [Obsolete("Called by the de-serializer", true)]
        public RetryTestCase() { }

        [Obsolete]
        public RetryTestCase(IMessageSink diagnosticMessageSink, Xunit.TestMethodDisplay defaultMethodDisplay, ITestMethod testMethod, int maxRetries)
            : base(diagnosticMessageSink, (Xunit.Sdk.TestMethodDisplay)defaultMethodDisplay, testMethod)
        {
            this.maxRetries = maxRetries;
        }

        public override async Task<RunSummary> RunAsync(IMessageSink diagnosticMessageSink,
                                                        IMessageBus messageBus,
                                                        object[] constructorArguments,
                                                        ExceptionAggregator aggregator,
                                                        CancellationTokenSource cancellationTokenSource)
        {
            var runSummary = new RunSummary();
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                var summary = await base.RunAsync(diagnosticMessageSink, messageBus, constructorArguments, aggregator, cancellationTokenSource);
                runSummary.Aggregate(summary);

                if (summary.Failed == 0)
                    break;

                if (attempt < maxRetries)
                {
                    diagnosticMessageSink.OnMessage(new Xunit.DiagnosticMessage($"Test failed on attempt {attempt}. Retrying..."));
                    await Task.Delay(1000);
                }
            }
            return runSummary;
        }

        public override void Serialize(IXunitSerializationInfo data)
        {
            base.Serialize(data);
            data.AddValue("MaxRetries", maxRetries);
        }

        public override void Deserialize(IXunitSerializationInfo data)
        {
            base.Deserialize(data);
            maxRetries = data.GetValue<int>("MaxRetries");
        }
    }
}
