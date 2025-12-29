using ICSharpCode.SharpZipLib.Zip.Compression.Streams;
using System.IO;
using System.Text;

namespace KaraokeLyricsControl.Services;

/// <summary>
/// KRC 文件解密服务
/// </summary>
public static class KrcDecryptor
{
    /// <summary>
    /// XOR 解密密钥（16字节循环）
    /// </summary>
    private static readonly byte[] DecryptKey = 
    {
        0x40, 0x47, 0x61, 0x77, 0x5e, 0x32, 0x74, 0x47,
        0x51, 0x36, 0x31, 0x2d, 0xce, 0xd2, 0x6e, 0x69
    };

    /// <summary>
    /// 解密 KRC 文件内容
    /// </summary>
    /// <param name="encryptedData">加密的 KRC 数据</param>
    /// <returns>解密后的歌词文本</returns>
    public static string Decrypt(byte[] encryptedData)
    {
        if (encryptedData.Length < 4)
            throw new ArgumentException("无效的 KRC 文件：数据太短");

        // 检查文件头 "krc1"
        var header = Encoding.ASCII.GetString(encryptedData, 0, 4);
        if (header != "krc1")
            throw new ArgumentException($"无效的 KRC 文件头：期望 'krc1'，实际 '{header}'");

        // 跳过 4 字节文件头，获取加密数据
        var dataLength = encryptedData.Length - 4;
        var xorDecrypted = new byte[dataLength];

        // XOR 解密
        for (int i = 0; i < dataLength; i++)
        {
            xorDecrypted[i] = (byte)(encryptedData[i + 4] ^ DecryptKey[i % DecryptKey.Length]);
        }

        // zlib 解压
        var decompressed = ZlibDecompress(xorDecrypted);

        // UTF-8 解码
        return Encoding.UTF8.GetString(decompressed);
    }

    /// <summary>
    /// 从文件路径解密
    /// </summary>
    public static string DecryptFile(string filePath)
    {
        var data = File.ReadAllBytes(filePath);
        return Decrypt(data);
    }

    /// <summary>
    /// zlib 解压
    /// </summary>
    private static byte[] ZlibDecompress(byte[] compressedData)
    {
        using var inputStream = new MemoryStream(compressedData);
        using var inflaterStream = new InflaterInputStream(inputStream);
        using var outputStream = new MemoryStream();

        inflaterStream.CopyTo(outputStream);
        return outputStream.ToArray();
    }
}
