using service_web.Soap;
using ServiceReference2;

namespace service_web.Services
{
    public class ProductSoapService
    {
        private readonly ProductServiceClient _client;

        public ProductSoapService()
        {
            _client = new ProductServiceClient();
        }

        public Task<List<productDTO>> GetAllProductsAsync() =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var response = await _client.getAllProductsAsync();
                    return response.@return.Select(t => new productDTO {
                            id = t.id,
                            nom = t.nom,
                            prix = t.prix,
                            quantite = t.quantite,
                            idSpecified = t.idSpecified,
                            quantiteSpecified = t.quantiteSpecified
                    }).ToList();
                },
                "Products");

        public Task<productDTO> GetProductAsync(long id) =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var response = await _client.getProductAsync(id);
                    return new productDTO {
                        id = response.@return.id,
                        nom = response.@return.nom,
                        prix = response.@return.prix,
                        prixSpecified = response.@return.prixSpecified,
                        quantite = response.@return.quantite,
                        idSpecified = response.@return.idSpecified,
                        quantiteSpecified = response.@return.quantiteSpecified
                    };
                },
                "Products");

        public Task<productDTO> CreateProductAsync(productDTO dto) =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var soapProduct = new productDTO
                    {
                        nom = dto.nom,
                        prix = dto.prix,
                        prixSpecified = true,
                        quantite = dto.quantite,
                        quantiteSpecified = true
                    };
                    var response = await _client.createProductAsync(soapProduct);
                    return new productDTO
                    {
                        id = response.@return.id,
                        nom = response.@return.nom,
                        prix = response.@return.prix,
                        prixSpecified = response.@return.prixSpecified,
                        quantite = response.@return.quantite,
                        idSpecified = response.@return.idSpecified,
                        quantiteSpecified = response.@return.quantiteSpecified
                    };
                },
                "Products");

        public Task<productDTO> UpdateProductAsync(productDTO dto) =>
            SoapCaller.CallAsync(
                async () =>
                {
                    var soapProduct = new productDTO
                    {
                        id = dto.id,
                        idSpecified = true,
                        nom = dto.nom,
                        prix = dto.prix,
                        prixSpecified = dto.prixSpecified,
                        quantite = dto.quantite,
                        quantiteSpecified = dto.quantiteSpecified,
                    };
                    var response = await _client.updateProductAsync(soapProduct);
                    return new productDTO
                    {
                        id = response.@return.id,
                        nom = response.@return.nom,
                        prix = response.@return.prix,
                        prixSpecified = response.@return.prixSpecified,
                        quantite = response.@return.quantite,
                        idSpecified = response.@return.idSpecified,
                        quantiteSpecified = response.@return.quantiteSpecified
                    };
                },
                "Products");

        public Task<bool> DeleteProductAsync(long id) =>
            SoapCaller.CallAsync(
                async () => (await _client.deleteProductAsync(id)).@return,
                "Products");
    }
}
