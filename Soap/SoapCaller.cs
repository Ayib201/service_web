using System.ServiceModel;

namespace service_web.Soap
{
    public static class SoapCaller
    {
        public static async Task<TResult> CallAsync<TResult>(Func<Task<TResult>> soapCall, string serviceName)
        {
            try
            {
                return await soapCall();
            }
            catch (CommunicationException ex)
            {
                throw new Exception($"Erreur de communication avec le service SOAP {serviceName}", ex);
            }
            catch (TimeoutException ex)
            {
                throw new Exception($"Timeout sur le service SOAP {serviceName}", ex);
            }
        }
    }
}
