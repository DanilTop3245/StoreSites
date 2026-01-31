namespace MvcExampleP33.Models;

public class ImageFile
{
    public int Id { get; set; }

    public string FileName { get; set; }

    // КРИТИЧНО
    public int? ProductId { get; set; }
    public Product? Product { get; set; }

    public string Src =>
        "/uploads/images/" + FileName[0] + "/" + FileName[1] + "/" + FileName;
}
