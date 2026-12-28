using System.Buffers.Binary;
using System.Text;

namespace AI.EHR.Documents.Application.Validators;

public sealed class DocumentFileValidator
{
    public const long MaxFileSize =
        20L * 1024 * 1024;

    private static readonly Dictionary<string, string>
        AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".png"] = "image/png",
            [".heic"] = "image/heic",
            [".pdf"] = "application/pdf"
        };

    public async Task<(string Extension, string ContentType)>
        ValidateAsync(
            Stream content,
            string fileName,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(fileName))
        {
            throw new InvalidDataException(
                "File name is required.");
        }

        if (!content.CanRead || !content.CanSeek)
        {
            throw new InvalidDataException(
                "A readable and seekable stream is required.");
        }

        // Validate file size
        if (content.Length == 0)
        {
            throw new InvalidDataException(
                "The uploaded file is empty.");
        }

        if (content.Length > MaxFileSize)
        {
            throw new InvalidDataException(
                "File size cannot exceed 20 MB.");
        }

        // Validate extension
        string extension = Path.GetExtension(fileName)
            .ToLowerInvariant();

        if (!AllowedTypes.TryGetValue(
                extension, out string? contentType))
        {
            throw new InvalidDataException(
                "Unsupported document format.");
        }

        // Read file header
        content.Position = 0;

        byte[] header = new byte[
            (int)Math.Min(4096L, content.Length)];

        try
        {
            await content.ReadExactlyAsync(
                header.AsMemory(),
                cancellationToken);

            if (!HasValidSignature(header, extension))
            {
                throw new InvalidDataException(
                    "File content does not match its extension.");
            }
        }
        finally
        {
            // Reset stream for subsequent file storage
            content.Position = 0;
        }

        return (extension, contentType);
    }

    private static bool HasValidSignature(
        byte[] header,
        string extension)
    {
        return extension switch
        {
            ".jpg" or ".jpeg" =>
                StartsWith(header,
                    [0xFF, 0xD8, 0xFF]),

            ".png" =>
                StartsWith(header,
                    [0x89, 0x50, 0x4E, 0x47,
                     0x0D, 0x0A, 0x1A, 0x0A]),

            ".pdf" =>
                StartsWith(header,
                    [0x25, 0x50, 0x44, 0x46, 0x2D]),

            ".heic" => IsHeic(header),

            _ => false
        };
    }

    private static bool StartsWith(
        byte[] header,
        byte[] signature)
    {
        return header.AsSpan().StartsWith(signature);
    }

    private static bool IsHeic(byte[] header)
    {
        if (header.Length < 16)
            return false;

        // Check the ftyp box
        if (Encoding.ASCII.GetString(header, 4, 4)
            != "ftyp")
        {
            return false;
        }

        uint boxSize =
            BinaryPrimitives.ReadUInt32BigEndian(
                header.AsSpan(0, 4));

        if (boxSize < 16 ||
            boxSize > header.Length ||
            (boxSize - 16) % 4 != 0)
        {
            return false;
        }

        // Check major brand
        string majorBrand =
            Encoding.ASCII.GetString(header, 8, 4);

        if (IsHeicBrand(majorBrand))
            return true;

        // Check compatible brands
        for (int i = 16; i + 4 <= (int)boxSize; i += 4)
        {
            string brand =
                Encoding.ASCII.GetString(header, i, 4);

            if (IsHeicBrand(brand))
                return true;
        }

        return false;
    }

    private static bool IsHeicBrand(string brand)
    {
        return brand is
            "heic" or "heix" or "heim" or "heis";
    }
}