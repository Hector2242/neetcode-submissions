public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        //create a method that checks if the string is an anagram
            // Anagram is a word that be organized to make another word
            // We have to check if the string have the same letters and count
        Dictionary<string, List<string>> container = new Dictionary<string, List<string>>();

        for(int i = 0; i < strs.Length; i++){

            char[] s1Array = strs[i].ToCharArray();
            Array.Sort(s1Array);

            string key = new string(s1Array);
            
            if(!container.ContainsKey(key)){
                List<string> list = new List<string>();
                container.Add(key, list);
            }

            container[key].Add(strs[i]);
        }

        return new List<List<string>>(container.Values);
    }
}
