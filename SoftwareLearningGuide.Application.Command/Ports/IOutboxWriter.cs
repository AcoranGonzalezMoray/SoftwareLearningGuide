namespace SoftwareLearningGuide.Application.Command.Ports;




public interface IOutboxWriter {
    Task WriteAsync<T>(T message, CancellationToken cancellationToken = default) where T : class;
}
