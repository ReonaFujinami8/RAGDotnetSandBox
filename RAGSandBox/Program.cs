
using OpenAI.Embeddings;

class Program
{

    public static void Main (string[] args) {
        Console.WriteLine("test");
        TextEmbedding("sample.txt");
    }

    public static void TextEmbedding(string fileName) {
        OpenAIEmbedding client = new("text-embedding-3-small", Environment.GetEnvironmentVariable("OPENAI_API_KEY"));
        var dir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "Documents", fileName));

        string content;

        if (File.Exists(dir))
        {
            content = File.ReadAllText(dir);
            //Console.WriteLine(content);
        }

        OpenAIEmbedding embedding = client
    }
}
