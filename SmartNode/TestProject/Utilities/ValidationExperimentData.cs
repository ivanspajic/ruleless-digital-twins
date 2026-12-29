using System.Collections;

namespace TestProject.Utilities {
    public class ValidationExperimentData : IEnumerable<object[]> {
        public static string BaseDirectory {
            get {
                return "C:\\dev\\ruleless-digital-twins"; // Change according to need.
            }
        }

        public IEnumerator<object[]> GetEnumerator() {
            yield return new object[] { "fakepool.tsv", 10111000 };
            yield return new object[] { "fakepool.tsv", 10001101 };
            yield return new object[] { "fakepool.tsv", 00110111 };
            yield return new object[] { "fakepool_reversed.tsv", 10111000 };
            yield return new object[] { "fakepool_reversed.tsv", 10001101 };
            yield return new object[] { "fakepool_reversed.tsv", 00110111 };
            yield return new object[] { "fakepool_sine.tsv", 10111000 };
            yield return new object[] { "fakepool_sine.tsv", 10001101 };
            yield return new object[] { "fakepool_sine.tsv", 00110111 };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
