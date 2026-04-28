using System;

public class Node
{
    private int info;
    private Node link;

    public int Info
    {
        get { return info; }
        set { info = value; }
    }

    public Node Link
    {
        get { return link; }
        set { link = value; }
    }

    public Node() { }

    public Node(int info)
    {
        Info = info;
    }

    public Node(int info, Node link)
    {
        Info = info;
        Link = link;
    }
}

public class SingleLinkedList
{
    private Node first;

    public SingleLinkedList()
    {
        first = null;
    }

    public void InsertBeforeFirst(int data)
    {
        Node p = new Node();
        p.Info = data;
        p.Link = first;
        first = p;
    }

    public void InsertLast(int data)
    {
        if (first == null)
        {
            InsertBeforeFirst(data);
        }
        else
        {
            Node p = first;

            while (p.Link != null)
            {
                p = p.Link;
            }

            InsertAfter(p, data);
        }
    }

    public void InsertAt(int index, int data)
    {
        if (index <= 1)
        {
            InsertBeforeFirst(data);
        }
        else if (first == null)
        {
            Console.WriteLine("Такой позиции нет");
        }
        else
        {
            Node p = first;
            int i = 1;

            while (i < index - 1 && p.Link != null)
            {
                p = p.Link;
                i++;
            }

            if (i == index - 1)
            {
                InsertAfter(p, data);
            }
            else
            {
                Console.WriteLine("Такой позиции нет");
            }
        }
    }

    public void Create2(int[] arrToInit)
    {
        Node firstNode;
        Node last;

        if (arrToInit.Length == 0)
        {
            first = null;
        }
        else
        {
            first = new Node(arrToInit[0]);
            last = first;

            int i = 1;

            while (i < arrToInit.Length)
            {
                firstNode = new Node(arrToInit[i], null);
                last.Link = firstNode;
                last = firstNode;
                i++;
            }
        }
    }

    public void RemoveFirst1()
    {
        if (first != null)
        {
            first = first.Link;
        }
    }

    public void RemoveLast()
    {
        if (first == null)
        {
        }
        else if (first.Link == null)
        {
            first = null;
        }
        else
        {
            Node p = first;

            while (p.Link.Link != null)
            {
                p = p.Link;
            }

            p.Link = null;
        }
    }

    public void RemoveAt(int index)
    {
        if (index < 1 || first == null)
        {
            Console.WriteLine("Такой позиции нет");
        }
        else if (index == 1)
        {
            RemoveFirst1();
        }
        else
        {
            Node p = first;
            int i = 1;

            while (i < index - 1 && p.Link != null)
            {
                p = p.Link;
                i++;
            }

            if (i == index - 1 && p.Link != null)
            {
                DeleteAfter1(p);
            }
            else
            {
                Console.WriteLine("Такой позиции нет");
            }
        }
    }

    public void Clear()
    {
        first = null;
    }

    public int CountNodes()
    {
        int count = CountNodes(first);
        return count;
    }

    private int CountNodes(Node p)
    {
        int count;

        if (p == null)
        {
            count = 0;
        }
        else
        {
            count = 1 + CountNodes(p.Link);
        }

        return count;
    }

    public void InsertAfter(Node p, int num)
    {
        if (p != null)
        {
            Node q = new Node(num);
            q.Link = p.Link;
            p.Link = q;
        }
    }

    public void DeleteAfter1(Node p)
    {
        if (p != null && p.Link != null)
        {
            Node q = p.Link;
            p.Link = q.Link;
        }
    }

    public void DeleteIncluded(SingleLinkedList L)
    {
        Node n2 = L.first;

        while (n2 != null)
        {
            Node n1 = first;

            while (n1 != null && n1.Info == n2.Info)
            {
                first = first.Link;
                n1 = first;
            }

            while (n1 != null && n1.Link != null)
            {
                if (n1.Link.Info != n2.Info)
                {
                    n1 = n1.Link;
                }
                else
                {
                    n1.Link = n1.Link.Link;
                }
            }

            n2 = n2.Link;
        }
    }
}

class Program
{
    public static void Main(string[] args)
    {
        SingleLinkedList s1 = new SingleLinkedList();
        s1.Create2(new int [] {1, 2, 3, 4, 5});
        Console.WriteLine(s1.CountNodes());
    }
}
