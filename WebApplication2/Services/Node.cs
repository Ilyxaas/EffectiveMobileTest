using System.Text;
using WebApplication2.Exstensions;

namespace WebApplication2.Services;

public class Node
{
    private const char UrlSeparate = ',';
    
    public Dictionary<string, Node?> Childrens { get; } = new();
    public Node(string urls)
    {
        List<StringBuilder> temp = new();
        var urlsArray = urls.Split(UrlSeparate);

        foreach (var url in urlsArray)
            temp.Add(new StringBuilder(url));

        Dictionary<string, HashSet<StringBuilder>> next = new();
        foreach (var url in temp)
        {
            var index = url.FirstElement('/', 1);
            if (index != null)
            {
                string prefix;
                prefix = url.ToString()[..(int)index];
                url.Remove(0, (int)index);

                next.TryAdd(prefix, new HashSet<StringBuilder>());
                if (url.Length > 0)
                    next[prefix].Add(url);
            }
            else
            {
                Console.WriteLine(url + " Конечный");
                Childrens.TryAdd(url.ToString(), null);
            }
        }

        foreach (var str in next)
        {
            Childrens.TryAdd(str.Key, new Node(str.Value.ToList()));
        }
    }

    public Node(List<StringBuilder> urls)
    {
        Dictionary<string, HashSet<StringBuilder>> next = new();
        foreach (var url in urls)
        {
            var index = url.FirstElement('/', 1);
            if (index != null)
            {
                string prefix;
                prefix = url.ToString()[..(int)index];
                url.Remove(0, (int)index);
                next.TryAdd(prefix, new HashSet<StringBuilder>());
                next[prefix].Add(url);
            }
            else
            {
                Console.WriteLine(url + " Конечный");
                Childrens.TryAdd(url.ToString(), null);
            }
        }
        
        foreach (var str in next)
        {
            Childrens.TryAdd(str.Key, new Node(str.Value.ToList()));
        }
    }

    public bool Find(Queue<string> queue, Node root)
    {
        if (root.Childrens.ContainsKey("/"))
            return true;
        
        while (queue.Count > 0)
        {
            var element = queue.Dequeue();
            var successful = root.Childrens.TryGetValue(element, out var next);
            if (successful)
            {
                if (next is null)
                    return true;

                root = next;
                if (queue.Count == 0)
                {
                    if (next.Childrens.Count == 0)
                        return true;

                    return false;
                }

            }
        }

        return false;
    }
}