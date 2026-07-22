using service_web.Soap;
using soap_legacy;

namespace service_web.Services
{
    public class TypeSoapService
    {
        private readonly soap_legacy.TypeServiceClient _client;

        public TypeSoapService()
        {
            _client = new soap_legacy.TypeServiceClient();
        }

        public Task<List<typeDTO>> GetAllTypesAsync() =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var response = await _client.getAllTypesAsync();
                    return response.@return.Select(t => new typeDTO { id = t.id, nom = t.nom }).ToList();
                },
                "Types");

        public Task<typeDTO> GetTypeAsync(long id) =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var response = await _client.getTypeAsync(id);
                    return new typeDTO { id = response.@return.id, nom = response.@return.nom };
                },
                "Types");

        public Task<typeDTO> CreateTypeAsync(typeDTO dto) =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var soapType = new soap_legacy.typeDTO { nom = dto.nom };
                    var response = await _client.createTypeAsync(soapType);
                    return new typeDTO { id = response.@return.id, nom = response.@return.nom };
                },
                "Types");

        public Task<typeDTO> UpdateTypeAsync(typeDTO dto) =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var soapType = new soap_legacy.typeDTO { id = dto.id, nom = dto.nom };
                    var response = await _client.updateTypeAsync(soapType);
                    return new typeDTO { id = response.@return.id, nom = response.@return.nom };
                },
                "Types");

        public Task<bool> DeleteTypeAsync(long id) =>
            SoapCaller.CallAsync(
                async () => (await _client.deleteTypeAsync(id)).@return,
                "Types");
    }
}
