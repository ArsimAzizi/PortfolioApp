using System.Buffers.Binary;

namespace Portfolio.Core.Rules;

public sealed record ImageInfo(string Extension, string ContentType, int Width, int Height)
{
    public const int MaxSide = 10_000;

    public static ImageInfo? Read(ReadOnlySpan<byte> file)
    {
        var info = ReadPng(file) ?? ReadJpeg(file) ?? ReadWebP(file);
        return info is { Width: > 0 and <= MaxSide, Height: > 0 and <= MaxSide } ? info : null;
    }

    private static ImageInfo? ReadPng(ReadOnlySpan<byte> file)
    {
        ReadOnlySpan<byte> signature = [0x89, (byte)'P', (byte)'N', (byte)'G', 0x0D, 0x0A, 0x1A, 0x0A];
        if (file.Length < 24 || !file.StartsWith(signature) || !file.Slice(12, 4).SequenceEqual("IHDR"u8))
        {
            return null;
        }

        return new ImageInfo(
            ".png", "image/png",
            BinaryPrimitives.ReadInt32BigEndian(file.Slice(16, 4)),
            BinaryPrimitives.ReadInt32BigEndian(file.Slice(20, 4)));
    }

    private static ImageInfo? ReadJpeg(ReadOnlySpan<byte> file)
    {
        if (file.Length < 4 || file[0] != 0xFF || file[1] != 0xD8)
        {
            return null;
        }

        var at = 2;
        while (at + 9 < file.Length)
        {
            if (file[at] != 0xFF)
            {
                return null;
            }

            var marker = file[at + 1];
            if (marker == 0xFF)
            {
                at++;
                continue;
            }

            if (marker is >= 0xC0 and <= 0xCF and not (0xC4 or 0xC8 or 0xCC))
            {
                return new ImageInfo(
                    ".jpg", "image/jpeg",
                    BinaryPrimitives.ReadUInt16BigEndian(file.Slice(at + 7, 2)),
                    BinaryPrimitives.ReadUInt16BigEndian(file.Slice(at + 5, 2)));
            }

            var length = BinaryPrimitives.ReadUInt16BigEndian(file.Slice(at + 2, 2));
            if (length < 2)
            {
                return null;
            }

            at += 2 + length;
        }

        return null;
    }

    private static ImageInfo? ReadWebP(ReadOnlySpan<byte> file)
    {
        if (file.Length < 30 || !file.StartsWith("RIFF"u8) || !file.Slice(8, 4).SequenceEqual("WEBP"u8))
        {
            return null;
        }

        var chunk = file.Slice(12, 4);
        int width, height;
        if (chunk.SequenceEqual("VP8X"u8))
        {
            width = 1 + (file[24] | file[25] << 8 | file[26] << 16);
            height = 1 + (file[27] | file[28] << 8 | file[29] << 16);
        }
        else if (chunk.SequenceEqual("VP8L"u8) && file[20] == 0x2F)
        {
            var bits = BinaryPrimitives.ReadUInt32LittleEndian(file.Slice(21, 4));
            width = 1 + (int)(bits & 0x3FFF);
            height = 1 + (int)(bits >> 14 & 0x3FFF);
        }
        else if (chunk.SequenceEqual("VP8 "u8) && file.Slice(23, 3).SequenceEqual((ReadOnlySpan<byte>)[0x9D, 0x01, 0x2A]))
        {
            width = BinaryPrimitives.ReadUInt16LittleEndian(file.Slice(26, 2)) & 0x3FFF;
            height = BinaryPrimitives.ReadUInt16LittleEndian(file.Slice(28, 2)) & 0x3FFF;
        }
        else
        {
            return null;
        }

        return new ImageInfo(".webp", "image/webp", width, height);
    }
}
