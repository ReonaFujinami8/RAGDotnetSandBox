
using OpenAI.Chat;
using OpenAI.Embeddings;
using System.Text.Json;

class Program
{
    private static string? _apiKey;
    private static ChatClient _chatClient;
    private static EmbeddingClient? _embeddingClient;

    public static void Main (string[] args) {
        var dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "openai_api_key.txt"));
        if (File.Exists(dir))
        {
            _apiKey = File.ReadAllText(dir);
        }

        _chatClient = new ChatClient("gpt-5.1", _apiKey);
        _embeddingClient = new("text-embedding-3-small", _apiKey);

        Console.WriteLine("test");
        //GenerateEmbeddingData("sample.txt");
        Retrieval("お釈迦様はどこにいたのかな？");
    }

    public static void GenerateEmbeddingData(string fileName) {
        var dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Documents", fileName));

        string content = string.Empty;
        string[] rawChunk = [];

        if (File.Exists(dir))
        {
            content = File.ReadAllText(dir);
        }

        rawChunk = content.Split(["\n\n", "\r\n\r\n"], StringSplitOptions.RemoveEmptyEntries); // 段落毎に分割
        List<ChunkData> vectorStore = [];

        foreach(string rawData in rawChunk) // 各チャンク毎にEmbeddingを実行
        {
            OpenAIEmbedding embedding = _embeddingClient?.GenerateEmbedding(rawData); // embeddingを作成
            vectorStore.Add(new ChunkData { Text = rawData, Vector =embedding.ToFloats().ToArray()});
        }

        //ベクトル化データをjson形式で保存(データ量が多い場合にはSQliteとかが良いかも)
        string json = JsonSerializer.Serialize(vectorStore, new JsonSerializerOptions { WriteIndented = true });
        dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Vector", "sample1.json"));
        File.WriteAllText(dir, json);
    }

    public static void Retrieval (string query) {
        var dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Vector", "sample1.json"));
        var json = File.ReadAllText(dir);
        List<ChunkData>? vectorStore = JsonSerializer.Deserialize<List<ChunkData>>(json); // ベクトルデータの取り出し

        OpenAIEmbedding queryEmbedding = _embeddingClient?.GenerateEmbedding(query);      // クエリのEmbedding化
        var queryVector = queryEmbedding.ToFloats().ToArray();                            // クエリのベクトル化

        var results = vectorStore?.Select(x => new { Text = x.Text, Score = CalcCosineSimilarity(queryVector, x.Vector) }).OrderByDescending(x => x.Score).Take(1).ToArray();

        Console.WriteLine("参考文章");
        foreach(var result in results)
        {
            Console.WriteLine(result.Text);
        }

        Console.WriteLine("");
        string context = string.Join("\n\n", results.Select(x => x.Text));

        string prompt = $@"
        以下の参考文章を元に質問に答えてください

        # 参考文章
        {context}

        # 質問
        {query}
        ";

        ChatCompletion completion = _chatClient.CompleteChat(prompt);

        Console.WriteLine(completion.Content[0].Text);
    }

    /// <summary>
    /// コサイン類似度の計算を行う
    /// </summary>
    /// <param name="a">1つ目の要素</param>
    /// <param name="b">2つ目の要素</param>
    /// <returns>コサイン類似度</returns>
    public static float CalcCosineSimilarity (float[] a, float[] b) {
        float dot = 0;
        float normA = 0;
        float normB = 0;

        for(int i=0; i<a.Length; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        return dot / ((float)MathF.Sqrt(normA) * (float)MathF.Sqrt(normB));
    }

    public class ChunkData {
        public required string Text { get; set; } 
        public required float[] Vector { get; set; }
    }
}
