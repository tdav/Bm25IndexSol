namespace Bm25IndexSol
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            var bm25 = new Bm25Index();          // k1 = 1.5, b = 0.75
            bm25.AddDocument("The quick brown fox jumps over the lazy dog");
            bm25.AddDocument("BM25 is a ranking function used by search engines to rank matching documents.");
            bm25.AddDocument("Okapi BM25 improves on TF-IDF by adding term saturation and length normalisation.");
            bm25.Build();

            foreach (var (docId, score) in bm25.Search("bm25 ranking"))
                Console.WriteLine($"{docId}: {score:F4}");

        }
    }
}
