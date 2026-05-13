
using OpenAI.Embeddings;

class Program
{

    public static void Main (string[] args) {
        Console.WriteLine("test");
        TextEmbedding("sample.txt");
    }

    public static void TextEmbedding(string fileName) {
        var dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "openai_api_key.txt"));
        string apiKey = string.Empty;
        if (File.Exists(dir))
        {
            apiKey = File.ReadAllText(dir);
        }


        EmbeddingClient client = new("text-embedding-3-small", apiKey);
        dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Documents", fileName));

        string content = string.Empty;
        string[] rawChunk = [];

        if (File.Exists(dir))
        {
            content = File.ReadAllText(dir);
        }

        rawChunk = content.Split("\n\n", StringSplitOptions.RemoveEmptyEntries); // 段落毎に分割
        List<ChunkData> vectorStore = [];

        foreach(string rawData in rawChunk)
        {
            OpenAIEmbedding embedding = client.GenerateEmbedding(rawData); // embeddingを作成
            vectorStore.Add(new ChunkData { Text = rawData, Vector =embedding.ToFloats().ToArray()});
        }
    }

    public class ChunkData {
        public required string Text { get; set; } 
        public required float[] Vector { get; set; }
    }
}
