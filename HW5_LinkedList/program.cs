using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        string[] FirstInput = Console.ReadLine().Split();
        char ResultType = FirstInput[0][0];
        long Iterations = long.Parse(FirstInput[1]);

        MyLinkedList LinkedList = new MyLinkedList();

        for (long i = 0; i < Iterations; i++)
        {
            string[] SplittedInput = Console.ReadLine().Split();

            if (!long.TryParse(SplittedInput[0], out long FoundValue))
                continue;

            char? Action = null;
            long Offset = 0;
            long InsertData = 0;

            if (SplittedInput.Length > 1)
            {
                if (SplittedInput[1].Length > 0)
                    Action = SplittedInput[1][0];

                if (Action == 'A' || Action == 'R')
                {
                    if (SplittedInput.Length > 2 && !long.TryParse(SplittedInput[2], out Offset))
                        continue;

                    if (Action == 'A')
                    {
                        if (SplittedInput.Length > 3 && !long.TryParse(SplittedInput[3], out InsertData))
                            continue;
                    }
                }
            }

            Node ProducedNode = new Node(FoundValue, Action, Offset, InsertData);
            LinkedList.AddNode(ProducedNode);
        }
        
        Node CurrentNode = LinkedList.FirstNode; 
        
        int TempCount = 0;
        while (CurrentNode != null)
        {
            if (!CurrentNode.Command.HasValue)
            {
                CurrentNode = CurrentNode.Next;
                continue;
            }
            
            
            char Cmd = CurrentNode.Command.Value;
            long Offset = CurrentNode.CommandOffset;
            
            Node TargetNode = LinkedList.GetRelative(CurrentNode, Offset);

            if (TargetNode == null)
            {
                CurrentNode = CurrentNode.Next;
                continue;
            }
            
            if (Cmd == 'A')
            {
                Node newNode = new Node(CurrentNode.CommandValue, null, 0, 0);
                LinkedList.InsertBefore(TargetNode, newNode);
            
                if (ResultType == 'P')
                    Console.WriteLine($"toegevoegd {CurrentNode.CommandValue}");
            }
            else if (Cmd == 'R')
            {
                if (ResultType == 'P')
                    Console.WriteLine($"verwijderd {TargetNode.Value}");
            
                LinkedList.Remove(TargetNode);
            }
            
            CurrentNode = CurrentNode.Next;
        }

        if (ResultType == 'C')
        {
            Console.WriteLine(LinkedList.Count);
        }
        else if (ResultType == 'S')
        {
            Node ConsNode = LinkedList.FirstNode;
            while (ConsNode != null)
            {
                Console.WriteLine(ConsNode.Value);
                ConsNode = ConsNode.Next;
            }
        }
        else if (ResultType == 'D')
        {
            Dictionary<long, long> Frequency = new Dictionary<long, long>();
            Node ConsNode = LinkedList.FirstNode;

            while (ConsNode != null)
            {
                if (Frequency.ContainsKey(ConsNode.Value))
                    Frequency[ConsNode.Value]++;
                else
                    Frequency[ConsNode.Value] = 1;

                ConsNode = ConsNode.Next;
            }

            foreach (var Element in Frequency.OrderBy(k => k.Key))
            {
                Console.WriteLine($"{Element.Key}: {Element.Value}");
            }
        }
    }
}

public class Node
{
    public long Value;
    public char? Command;
    public long CommandOffset;
    public long CommandValue;
    public Node Previous;
    public Node Next;

    public Node(long value, char? command, long commandOffset, long commandValue)
    {
        Value = value;
        Command = command;
        CommandOffset = commandOffset;
        CommandValue = commandValue;
        Previous = null;
        Next = null;
    }
}

public class MyLinkedList
{
    public Node FirstNode;
    public Node LastNode;
    public long Count = 0;

    public void AddNode(Node inputNode)
    {
        if (FirstNode == null)
        {
            FirstNode = LastNode = inputNode;
        }
        else
        {
            LastNode.Next = inputNode;
            inputNode.Previous = LastNode;
            LastNode = inputNode;
        }
        Count++;
    }

    public void InsertBefore(Node Target, Node NewNode)
    {
        if (Target == null || NewNode == null)
            return;

        NewNode.Next = Target;
        NewNode.Previous = Target.Previous;
        
        if (Target.Previous != null)
            Target.Previous.Next = NewNode;
        else
            FirstNode = NewNode;

        Target.Previous = NewNode;
        Count++;
    }

    public void Remove(Node NodeToRemove)
    {
        if (NodeToRemove == null)
            return;

        if (NodeToRemove.Previous != null)
            NodeToRemove.Previous.Next = NodeToRemove.Next;
        else
        {
            FirstNode = NodeToRemove.Next;
            NodeToRemove.Next.Previous = null;
        }

        if (NodeToRemove.Next != null)
            NodeToRemove.Next.Previous = NodeToRemove.Previous;
        else
        {
            LastNode = NodeToRemove.Previous;
            NodeToRemove.Next.Previous = null;
        }

        Count--;
    }

    public Node GetRelative(Node Start, long Offset)
    {
        int Steps = (int)Math.Abs(Offset);
        Node Current = Start;
        for (int i = 0; i < Steps && Current != null; i++)
        {
            Current = Offset > 0 ? Current.Next : Current.Previous;
        }
        return Current;
    }
}
