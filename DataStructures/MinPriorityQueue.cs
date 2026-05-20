using HuffmanCoding.Models.HuffmanCoding.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HuffmanCoding.DataStructures
{
    public class MinPriorityQueue
    {
        private readonly List<HuffmanNode> _nodes =
            new List<HuffmanNode>();

        public int Count => _nodes.Count;

        public void Insert(HuffmanNode node)
        {
            _nodes.Add(node);

            _nodes.Sort((a, b) =>
            {
                int compare =
                    a.Frequency.CompareTo(b.Frequency);

                if (compare != 0)
                    return compare;

                if (a.Character.HasValue &&
                    b.Character.HasValue)
                {
                    return a.Character.Value
                        .CompareTo(b.Character.Value);
                }

                return 0;
            });
        }

        public HuffmanNode ExtractMin()
        {
            if (_nodes.Count == 0)
                throw new InvalidOperationException(
                    "Queue is empty");

            HuffmanNode min = _nodes[0];
            _nodes.RemoveAt(0);

            return min;
        }
    }
}
