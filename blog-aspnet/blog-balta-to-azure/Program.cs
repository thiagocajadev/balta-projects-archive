using System.Text.RegularExpressions;
using Azure.Storage.Blobs;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var connectionString = app.Configuration.GetConnectionString("DefaultConnection");

var azureStorageConnectionString = app.Configuration.GetValue<string>("AzureStorageConnectionString");

var secrets = new Secrets();
app.Configuration.GetSection("Secrets").Bind(secrets);

app.MapGet("/", () => new
{
    ConnectionString = connectionString,
    Secrets = secrets
});

app.MapPost("/", (Upload model) =>
{
    var url = UploadBase64Image(model.Image, "user-images");
    return Results.Ok(new
    {
        ImageUrl = url
    });
});

app.UseStaticFiles();

app.Run();

string UploadBase64Image(string base64Image, string container)
{
    var fileName = Guid.NewGuid().ToString() + ".jpg";
    var data = new Regex(@"^data:image\/[a-z]+;base64,").Replace(base64Image, "");

    byte[] imageBytes = Convert.FromBase64String(data);
    var blobClient = new BlobClient(azureStorageConnectionString, container, fileName);

    // Envia a imagem
    using (var stream = new MemoryStream(imageBytes))
    {
        blobClient.Upload(stream);
    }

    // Retorno a Url da imagem
    return blobClient.Uri.AbsoluteUri;
}

public record Upload(string Image);

public class Secrets
{
    public string? JwtKey { get; set; } = "MinhaChaveJwtAqui";
    public string? ApiKey { get; set; } = String.Empty;
}
