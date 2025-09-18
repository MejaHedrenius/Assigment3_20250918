namespace Infrastructure.Services;

public class FileService
{
    public bool SaveToFile(string path, string content)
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

    public string GetFromFile(string path)
    {
        return "";
    }
}
