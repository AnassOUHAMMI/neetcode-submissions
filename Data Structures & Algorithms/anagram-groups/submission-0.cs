public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        // Un dictionnaire pour regrouper les mots par leur version triée
        Dictionary<string, List<string>> anagrammes = new Dictionary<string, List<string>>();

        foreach (string str in strs) {
            string cleTrie = string.Concat(str.OrderBy(c => c));

            if (!anagrammes.ContainsKey(cleTrie)) {
                anagrammes[cleTrie] = new List<string>();
            }

            anagrammes[cleTrie].Add(str);
        }

        return anagrammes.Values.Select(g => g.ToList()).ToList();
    }
}