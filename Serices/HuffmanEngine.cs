using System;
using System.Collections.Generic;
using System.Text;
using HuffmanCoding.Models;
using HuffmanCoding.DataStructures;
using HuffmanCoding.Models.HuffmanCoding.Models;

namespace HuffmanCoding.Services
{
    public class HuffmanEngine
    {
        private HuffmanNode _root;

        private Dictionary<char, string> _codes =
            new Dictionary<char, string>();

        public bool IsBuilt => _root != null;

        public void BuildTree(Dictionary<char, int> freq)
        {
            MinPriorityQueue queue =
                new MinPriorityQueue();

            foreach (var item in freq)
            {
                queue.Insert(new HuffmanNode
                {
                    Character = item.Key,
                    Frequency = item.Value
                });
            }

            while (queue.Count > 1)
            {
                HuffmanNode left =
                    queue.ExtractMin();

                HuffmanNode right =
                    queue.ExtractMin();

                HuffmanNode parent =
                    new HuffmanNode
                    {
                        Frequency =
                            left.Frequency +
                            right.Frequency,
                        Left = left,
                        Right = right
                    };

                queue.Insert(parent);
            }

            _root = queue.ExtractMin();

            _codes.Clear();
            GenerateCodes(_root, "");
        }

        private void GenerateCodes(
            HuffmanNode node,
            string code)
        {
            if (node == null)
                return;

            if (node.IsLeaf)
            {
                _codes[node.Character.Value] =
                    code == "" ? "0" : code;
                return;
            }

            GenerateCodes(node.Left, code + "0");
            GenerateCodes(node.Right, code + "1");
        }

        public void PrintCodes()
        {
            Console.WriteLine("\nHuffman Codes:");

            foreach (var item in _codes)
            {
                Console.WriteLine(
                    $"{item.Key} : {item.Value}");
            }
        }

        public string Encode(string text)
        {
            StringBuilder result =
                new StringBuilder();

            foreach (char c in text)
            {
                result.Append(_codes[c]);
            }

            return result.ToString();
        }

        public string Decode(string bits)
        {
            StringBuilder result =
                new StringBuilder();

            HuffmanNode current = _root;

            foreach (char bit in bits)
            {
                current =
                    bit == '0'
                    ? current.Left
                    : current.Right;

                if (current.IsLeaf)
                {
                    result.Append(
                        current.Character.Value);

                    current = _root;
                }
            }

            return result.ToString();
        }

        public void PrintTree()
        {
            PrintNode(_root, "");
        }

        private void PrintNode(
            HuffmanNode node,
            string indent)
        {
            if (node == null)
                return;

            if (node.Character.HasValue)
                Console.WriteLine(
                    $"{indent}{node.Character} ({node.Frequency})");
            else
                Console.WriteLine(
                    $"{indent}* ({node.Frequency})");

            PrintNode(node.Left, indent + " 0-> ");
            PrintNode(node.Right, indent + " 1-> ");
        }

        public void PrintStats(string input)
        {
            string encoded =
                Encode(input);

            int originalBits =
                input.Length * 8;

            int compressedBits =
                encoded.Length;

            double saving =
                (1 - (double)compressedBits /
                originalBits) * 100;

            Console.WriteLine(
                $"\nOriginal: {originalBits} bits");

            Console.WriteLine(
                $"Compressed: {compressedBits} bits");

            Console.WriteLine(
                $"Saving: {saving:F2}%");
        }
    }
}