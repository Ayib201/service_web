using System.ServiceModel;

namespace service_web.Soap
{
    public static class SoapClientFactory
    {
        public static TContract Create<TContract>(string endpointUrl) where TContract : class
        {
            var binding = new BasicHttpBinding(BasicHttpSecurityMode.Transport);
            var endpoint = new EndpointAddress(endpointUrl);
            var factory = new ChannelFactory<TContract>(binding, endpoint);
            return factory.CreateChannel();
        }
    }
}
