using System.Diagnostics;
using Grpc.Core;
using Grpc.Core.Interceptors;

namespace BusinessSharkService.GrpcServices.Interceptors
{
    public class LoggingInterceptor(ILogger<LoggingInterceptor> logger) : Interceptor
    {
        public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
            TRequest request,
            ServerCallContext context,
            UnaryServerMethod<TRequest, TResponse> continuation)
        {
            var stopwatch = Stopwatch.StartNew();
            var method = context.Method;
            var peer = context.Peer;

            logger.LogDebug("gRPC call started: {Method} from {Peer}", method, peer);

            try
            {
                var response = await continuation(request, context);
                stopwatch.Stop();

                logger.LogDebug("gRPC call finished: {Method} in {Elapsed} ms",
                    method, stopwatch.ElapsedMilliseconds);

                return response;
            }
            catch (RpcException ex)
            {
                stopwatch.Stop();
                logger.LogWarning(ex, "gRPC error in {Method}: {StatusCode}", method, ex.StatusCode);
                throw;
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                logger.LogError(ex, "Unhandled error in gRPC method {Method}", method);
                throw;
            }
        }
    }
}
