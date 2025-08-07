using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


namespace Bm25IndexSol
{
    public class Bm25Index
    {
        private readonly double _k1;
        private readonly double _b;
        private readonly Regex _tokenizer = new(@"[^\p{L}\p{Nd}]+", RegexOptions.Compiled | RegexOptions.CultureInvariant);

        private readonly List<string> _documents = new();
        private readonly List<int> _docLengths = new();
        private readonly Dictionary<string, List<(int DocId, int Tf)>> _posting = new();
        private readonly Dictionary<string, double> _idf = new();

        private double _avgDocLength;

        public Bm25Index(double k1 = 1.5, double b = 0.75)
        {
            if (k1 <= 0) throw new ArgumentOutOfRangeException(nameof(k1));
            if (b < 0 || b > 1) throw new ArgumentOutOfRangeException(nameof(b));
            _k1 = k1; _b = b;
        }

        public int AddDocument(string text)
        {
            var docId = _documents.Count;
            _documents.Add(text);

            var tf = new Dictionary<string, int>(StringComparer.Ordinal);
            foreach (var token in Tokenize(text))
                tf[token] = tf.TryGetValue(token, out var c) ? c + 1 : 1;

            _docLengths.Add(tf.Values.Sum());

            foreach (var (term, freq) in tf)
            {
                if (!_posting.TryGetValue(term, out var list))
                    _posting[term] = list = new();
                list.Add((docId, freq));
            }

            return docId;
        }

        public void Build()
        {
            var N = _documents.Count;
            _avgDocLength = _docLengths.Average();

            foreach (var (term, list) in _posting)
                _idf[term] = Math.Log((N - list.Count + 0.5) / (list.Count + 0.5) + 1); // +1 – чтобы IDF ≥0
        }

        public IEnumerable<(int DocId, double Score)> Search(string query, int top = 10)
        {
            var terms = Tokenize(query).Distinct();
            var scores = new Dictionary<int, double>();

            foreach (var term in terms)
            {
                if (!_posting.TryGetValue(term, out var postings)) continue;
                var idf = _idf[term];

                foreach (var (docId, tf) in postings)
                {
                    var norm = _k1 * (1 - _b + _b * _docLengths[docId] / _avgDocLength);
                    var scorePart = idf * (tf * (_k1 + 1)) / (tf + norm);

                    scores[docId] = scores.TryGetValue(docId, out var s) ? s + scorePart : scorePart;
                }
            }

            return scores.OrderByDescending(p => p.Value)
                         .Take(top)
                         .Select(p => (p.Key, p.Value));
        }

        private IEnumerable<string> Tokenize(string text) =>
            _tokenizer.Split(text.ToLowerInvariant())
                      .Where(t => t.Length > 0);
    }

}
