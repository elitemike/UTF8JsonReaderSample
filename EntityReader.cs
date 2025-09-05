using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Entities;

namespace ReaderSample;

public class EntityReader
{
    public async IAsyncEnumerable<EntityBase?> Read(string filePath)
    {
        var stream = new FileStream(filePath, FileMode.Open);

        await foreach (var item in JsonSerializer.DeserializeAsyncEnumerable<Root>(stream))
        {
            yield return item?.GetEntity(); ;
        }
    }
}



