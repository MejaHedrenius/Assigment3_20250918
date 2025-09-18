using Infrastructure.Models;

namespace Infrastructure.Services;

public class ProductService(FileService? fileServices)
{
    private readonly FileService? _fileServices = fileServices;
    private List<Product> _products = [];

    public bool AddProductToList(ProductService product)
    {
        try
        {
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public IEnumerable<Product> GetProductFromList()
    {
        return _products;
    }
}
