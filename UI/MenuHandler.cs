using System;
using HuffmanCoding.Services;
using HuffmanCoding.Helpers;
using HuffmanCoding.Serices;

namespace HuffmanCoding.UI
{
    public class MenuHandler
    {
        private HuffmanEngine _engine =
            new HuffmanEngine();

        private string _lastInput;

        public void Start()
        {
            bool running = true;

            while (running)
            {
                ShowMenu();

                string choice =
                    Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        BuildTree();
                        break;

                    case "2":
                        _engine.PrintCodes();
                        break;

                    case "3":
                        EncodeText();
                        break;

                    case "4":
                        DecodeText();
                        break;

                    case "5":
                        _engine.PrintTree();
                        break;

                    case "6":
                        _engine.PrintStats(_lastInput);
                        break;

                    case "7":
                        running = false;
                        break;

                    default:
                        Console.WriteLine(
                            "Invalid option");
                        break;
                }
            }
        }

        private void ShowMenu()
        {
            Console.WriteLine("\n1. Build Tree");
            Console.WriteLine("2. Show Codes");
            Console.WriteLine("3. Encode");
            Console.WriteLine("4. Decode");
            Console.WriteLine("5. Show Tree");
            Console.WriteLine("6. Show Stats");
            Console.WriteLine("7. Exit");
            Console.Write("Choose: ");
        }

        private void BuildTree()
        {
            Console.Write(
                "Enter text: ");

            string input =
                Console.ReadLine();

            if (!InputValidator
                .IsValidInput(input))
            {
                Console.WriteLine(
                    "Invalid input");
                return;
            }

            _lastInput = input;

            var freq =
                FrequencyTableBuilder
                .Build(input);

            _engine =
                new HuffmanEngine();

            _engine.BuildTree(freq);

            Console.WriteLine(
                "Tree built successfully");
        }

        private void EncodeText()
        {
            Console.Write(
                "Enter text: ");

            string text =
                Console.ReadLine();

            Console.WriteLine(
                _engine.Encode(text));
        }

        private void DecodeText()
        {
            Console.Write(
                "Enter binary: ");

            string bits =
                Console.ReadLine();

            if (!InputValidator
                .IsBinary(bits))
            {
                Console.WriteLine(
                    "Only 0 and 1 allowed");
                return;
            }

            Console.WriteLine(
                _engine.Decode(bits));
        }
    }
}